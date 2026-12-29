using AutoMapper;
using EventosAPI.Datos;
using EventosAPI.DTOs.Evento;
using EventosAPI.DTOs.Seguridad;
using EventosAPI.Entidades;
using EventosAPI.Interfaces;
using EventosAPI.Opciones;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;

namespace EventosAPI.Controllers
{
    [ApiController]
    [Route("api/eventos")]
    [Authorize]
    public class EventosController(ApplicationDbContext contexto, IMapper mapper, IServicioHash servicioHash, IDataProtectionProvider protectionProvider, IOptions<EventosOpciones> opciones, ILogger<EventosController> logger) : ControllerBase
    {
        private readonly ITimeLimitedDataProtector protectorInvitaciones = protectionProvider.CreateProtector("Invitaciones").ToTimeLimitedDataProtector();

        [HttpGet]
        [AllowAnonymous]
        public async Task<IEnumerable<EventoDTO>> Get([FromQuery] int? lugarId, [FromQuery] DateTime? desde)
        {
            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Obteniendo el listado de eventos.");

            IQueryable<Evento> consulta = contexto.Eventos;

            if (lugarId is not null)
                consulta = consulta.Where(x => x.LugarId == lugarId.Value);

            if (desde is not null)
                consulta = consulta.Where(x => x.FechaInicio >= desde.Value);

            List<Evento> eventos = await consulta.ToListAsync();
            return mapper.Map<List<EventoDTO>>(eventos);
        }

        [HttpGet("{id:int}", Name = "ObtenerEventoPorId")]
        [AllowAnonymous]
        public async Task<ActionResult<EventoDTO>> Get([FromRoute] int id, [FromHeader(Name = "incluir-lugar")] bool? incluirLugar)
        {
            IQueryable<Evento> consulta = contexto.Eventos;

            if (incluirLugar == true)
                consulta = consulta.Include(x => x.Lugar);

            Evento? evento = await consulta.FirstOrDefaultAsync(x => x.Id == id);

            if (evento is null)
            {
                if (logger.IsEnabled(LogLevel.Information))
                    logger.LogInformation("No se encontró el evento de id {id} al intentar buscarlo.", id);

                return NotFound();
            }

            if (incluirLugar == true)
                return mapper.Map<EventoConLugarDTO>(evento);

            return mapper.Map<EventoDTO>(evento);
        }

        [HttpGet("{titulo}")]
        [AllowAnonymous]
        public async Task<IEnumerable<EventoDTO>> Get([FromRoute] string titulo)
        {
            List<Evento> eventos = await contexto.Eventos.Where(x => x.Titulo.Contains(titulo)).ToListAsync();
            return mapper.Map<List<EventoDTO>>(eventos);
        }

        [HttpGet("{id:int}/invitacion")]
        public async Task<ActionResult> GetInvitacion([FromRoute] int id)
        {
            bool existeEvento = await contexto.Eventos.AnyAsync(x => x.Id == id);

            if (!existeEvento)
            {
                if (logger.IsEnabled(LogLevel.Information))
                    logger.LogInformation("No se encontró el evento de id {id} al intentar generar una invitación.", id);

                return NotFound();
            }

            string token = protectorInvitaciones.Protect(id.ToString(), TimeSpan.FromMinutes(opciones.Value.MinutosInvitacion));

            // El token va en la query string y no en la ruta porque la ruta se ve en los logs
            string? url = Url.RouteUrl("ObtenerEventoPorInvitacion", new { token }, Request.Scheme);

            return Ok(new { url });
        }

        [HttpGet("invitacion", Name = "ObtenerEventoPorInvitacion")]
        [AllowAnonymous]
        public async Task<ActionResult<EventoConLugarDTO>> GetPorInvitacion([FromQuery] string token)
        {
            int id;

            try
            {
                id = int.Parse(protectorInvitaciones.Unprotect(token));
            }
            catch (CryptographicException)
            {
                ModelState.AddModelError(nameof(token), "La invitacion está vencida o no es válida.");
                return ValidationProblem();
            }

            Evento? evento = await contexto.Eventos.Include(x => x.Lugar).FirstOrDefaultAsync(x => x.Id == id);

            if (evento is null)
            {
                if (logger.IsEnabled(LogLevel.Information))
                    logger.LogInformation("No se encontró el evento de id {id} al intentar abrir una invitación.", id);

                return NotFound();
            }

            return mapper.Map<EventoConLugarDTO>(evento);
        }

        [HttpPost]
        [Authorize(Policy = "esadmin")]
        public async Task<ActionResult> Post([FromBody] EventoCreacionDTO eventoCreacionDTO)
        {
            Lugar? lugar = await contexto.Lugares.FirstOrDefaultAsync(x => x.Id == eventoCreacionDTO.LugarId);

            if (lugar is null)
            {
                ModelState.AddModelError(nameof(eventoCreacionDTO.LugarId), $"El lugar de id {eventoCreacionDTO.LugarId} no existe.");
                return ValidationProblem();
            }

            if (eventoCreacionDTO.Cupo > lugar.Capacidad)
            {
                ModelState.AddModelError(nameof(eventoCreacionDTO.Cupo), $"El cupo no puede ser mayor que la capacidad del lugar, que es {lugar.Capacidad}.");
                return ValidationProblem();
            }

            Evento evento = mapper.Map<Evento>(eventoCreacionDTO);

            if (eventoCreacionDTO.CodigoAcceso is not null)
            {
                ResultadoHashDTO resultadoHash = servicioHash.Hash(eventoCreacionDTO.CodigoAcceso);

                evento.CodigoAccesoHash = resultadoHash.Hash;
                evento.CodigoAccesoSal = resultadoHash.Sal;
            }

            try
            {
                contexto.Add(evento);
                await contexto.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al guardar el evento {titulo}.", evento.Titulo);
                return StatusCode(500, "No se pudo guardar el evento.");
            }

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Se creó el evento {id}.", evento.Id);

            EventoDTO eventoDTO = mapper.Map<EventoDTO>(evento);
            return CreatedAtRoute("ObtenerEventoPorId", new { id = evento.Id }, eventoDTO);
        }

        [HttpPut("{id:int}")]
        [Authorize(Policy = "esadmin")]
        public async Task<ActionResult> Put([FromRoute] int id, [FromBody] EventoCreacionDTO eventoCreacionDTO)
        {
            Evento? evento = await contexto.Eventos.FirstOrDefaultAsync(x => x.Id == id);

            if (evento is null)
            {
                logger.LogWarning("No se encontró el evento de id {id} al intentar actualizarlo.", id);
                return NotFound();
            }

            Lugar? lugar = await contexto.Lugares.FirstOrDefaultAsync(x => x.Id == eventoCreacionDTO.LugarId);

            if (lugar is null)
            {
                ModelState.AddModelError(nameof(eventoCreacionDTO.LugarId), $"El lugar de id {eventoCreacionDTO.LugarId} no existe.");
                return ValidationProblem();
            }

            if (eventoCreacionDTO.Cupo > lugar.Capacidad)
            {
                ModelState.AddModelError(nameof(eventoCreacionDTO.Cupo), $"El cupo no puede ser mayor que la capacidad del lugar, que es {lugar.Capacidad}.");
                return ValidationProblem();
            }

            mapper.Map(eventoCreacionDTO, evento);

            if (eventoCreacionDTO.CodigoAcceso is not null)
            {
                ResultadoHashDTO resultadoHash = servicioHash.Hash(eventoCreacionDTO.CodigoAcceso);

                evento.CodigoAccesoHash = resultadoHash.Hash;
                evento.CodigoAccesoSal = resultadoHash.Sal;
            }

            await contexto.SaveChangesAsync();

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Se actualizó el evento {id}.", id);

            return NoContent();
        }

        [HttpPatch("{id:int}")]
        [Authorize(Policy = "esadmin")]
        public async Task<ActionResult> Patch([FromRoute] int id, [FromBody] JsonPatchDocument<EventoPatchDTO> patchDoc)
        {
            if (patchDoc is null)
                return BadRequest();

            Evento? evento = await contexto.Eventos.FirstOrDefaultAsync(x => x.Id == id);

            if (evento is null)
            {
                logger.LogWarning("No se encontró el evento de id {id} al intentar modificarlo.", id);
                return NotFound();
            }

            EventoPatchDTO eventoPatchDTO = mapper.Map<EventoPatchDTO>(evento);

            patchDoc.ApplyTo(eventoPatchDTO, ModelState);

            if (!TryValidateModel(eventoPatchDTO))
                return ValidationProblem();

            Lugar? lugar = await contexto.Lugares.FirstOrDefaultAsync(x => x.Id == eventoPatchDTO.LugarId);

            if (lugar is null)
            {
                ModelState.AddModelError(nameof(eventoPatchDTO.LugarId), $"El lugar de id {eventoPatchDTO.LugarId} no existe.");
                return ValidationProblem();
            }

            if (eventoPatchDTO.Cupo > lugar.Capacidad)
            {
                ModelState.AddModelError(nameof(eventoPatchDTO.Cupo), $"El cupo no puede ser mayor que la capacidad del lugar, que es {lugar.Capacidad}.");
                return ValidationProblem();
            }

            mapper.Map(eventoPatchDTO, evento);
            await contexto.SaveChangesAsync();

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Se modificó el evento {id}.", id);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Policy = "esadmin")]
        public async Task<ActionResult> Delete([FromRoute] int id)
        {
            int registrosBorrados = await contexto.Eventos.Where(x => x.Id == id).ExecuteDeleteAsync();

            if (registrosBorrados == 0)
            {
                logger.LogWarning("No se encontró el evento de id {id} al intentar borrarlo.", id);
                return NotFound();
            }

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Se borró el evento {id}.", id);

            return NoContent();
        }
    }
}
