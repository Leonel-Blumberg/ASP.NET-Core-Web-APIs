using AutoMapper;
using EventosAPI.Datos;
using EventosAPI.DTOs.Inscripcion;
using EventosAPI.DTOs.Seguridad;
using EventosAPI.Entidades;
using EventosAPI.Interfaces;
using EventosAPI.Opciones;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace EventosAPI.Controllers
{
    [ApiController]
    [Route("api/eventos/{eventoId:int}/inscripciones")]
    [Authorize]
    public class InscripcionesController(ApplicationDbContext contexto, IMapper mapper, IServicioUsuario servicioUsuario, IServicioHash servicioHash, IDataProtectionProvider protectionProvider, IOptionsSnapshot<EventosOpciones> opciones, ILogger<InscripcionesController> logger) : ControllerBase
    {
        private readonly IDataProtector protectorEntradas = protectionProvider.CreateProtector("Entradas");

        [HttpGet(Name = "ObtenerInscriptos")]
        [Authorize(Policy = "esadmin")]
        public async Task<ActionResult<List<InscriptoDTO>>> Get([FromRoute] int eventoId)
        {
            bool existeEvento = await contexto.Eventos.AnyAsync(x => x.Id == eventoId);

            if (!existeEvento)
            {
                if (logger.IsEnabled(LogLevel.Information))
                    logger.LogInformation("No se encontró el evento de id {eventoId} al intentar buscar sus inscriptos.", eventoId);

                return NotFound();
            }

            List<Inscripcion> inscripciones = await contexto.Inscripciones.Include(x => x.Usuario).Where(x => x.EventoId == eventoId).ToListAsync();
            return mapper.Map<List<InscriptoDTO>>(inscripciones);
        }

        [HttpGet("mia", Name = "ObtenerMiInscripcion")]
        public async Task<ActionResult<InscripcionConEntradaDTO>> GetMia([FromRoute] int eventoId)
        {
            Usuario? usuario = await servicioUsuario.ObtenerUsuario();

            if (usuario is null)
                return NotFound();

            Inscripcion? inscripcion = await contexto.Inscripciones.Include(x => x.Evento).FirstOrDefaultAsync(x => x.EventoId == eventoId && x.UsuarioId == usuario.Id);

            if (inscripcion is null)
            {
                if (logger.IsEnabled(LogLevel.Information))
                    logger.LogInformation("No se encontró la inscripción al evento {eventoId} al intentar buscarla.", eventoId);

                return NotFound();
            }

            InscripcionConEntradaDTO inscripcionDTO = mapper.Map<InscripcionConEntradaDTO>(inscripcion);
            inscripcionDTO.CodigoEntrada = protectorEntradas.Protect($"{eventoId},{usuario.Id}");
            return inscripcionDTO;
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromRoute] int eventoId, [FromBody] InscripcionCreacionDTO inscripcionCreacionDTO)
        {
            Evento? evento = await contexto.Eventos.FirstOrDefaultAsync(x => x.Id == eventoId);

            if (evento is null)
            {
                logger.LogWarning("No se encontró el evento de id {eventoId} al intentar inscribirse.", eventoId);
                return NotFound();
            }

            Usuario? usuario = await servicioUsuario.ObtenerUsuario();

            if (usuario is null)
                return NotFound();

            DateTime ahora = DateTime.Now;

            if (evento.FechaInicio <= ahora)
            {
                ModelState.AddModelError(nameof(eventoId), "El evento ya empezó.");
                return ValidationProblem();
            }

            int inscriptos = await contexto.Inscripciones.CountAsync(x => x.EventoId == eventoId);

            if (inscriptos >= evento.Cupo)
            {
                ModelState.AddModelError(nameof(eventoId), "El evento no tiene mas lugares.");
                return ValidationProblem();
            }

            bool estaInscripto = await contexto.Inscripciones.AnyAsync(x => x.EventoId == eventoId && x.UsuarioId == usuario.Id);

            if (estaInscripto)
            {
                ModelState.AddModelError(nameof(eventoId), "El usuario ya está inscripto en el evento.");
                return ValidationProblem();
            }

            if (CalcularEdad(usuario.FechaNacimiento, evento.FechaInicio) < evento.EdadMinima)
            {
                ModelState.AddModelError(nameof(eventoId), $"El usuario debe tener {evento.EdadMinima} años o mas el día del evento.");
                return ValidationProblem();
            }

            int inscripcionesPendientes = await contexto.Inscripciones.CountAsync(x => x.UsuarioId == usuario.Id && x.Evento!.FechaInicio > ahora);

            if (inscripcionesPendientes >= opciones.Value.MaximoInscripciones)
            {
                ModelState.AddModelError(nameof(eventoId), $"El usuario ya tiene el máximo de inscripciones a eventos que no empezaron, que es {opciones.Value.MaximoInscripciones}.");
                return ValidationProblem();
            }

            if (evento.CodigoAccesoHash is not null)
            {
                string codigoAcceso = inscripcionCreacionDTO.CodigoAcceso ?? string.Empty;
                ResultadoHashDTO resultadoHash = servicioHash.Hash(codigoAcceso, evento.CodigoAccesoSal!);

                if (resultadoHash.Hash != evento.CodigoAccesoHash)
                {
                    ModelState.AddModelError(nameof(inscripcionCreacionDTO.CodigoAcceso), "El evento es privado y el código de acceso falta o es incorrecto.");
                    return ValidationProblem();
                }
            }

            Inscripcion inscripcion = new()
            {
                EventoId = eventoId,
                UsuarioId = usuario.Id,
                FechaInscripcion = DateTime.UtcNow
            };

            try
            {
                contexto.Add(inscripcion);
                await contexto.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al guardar la inscripción al evento {eventoId}.", eventoId);
                return StatusCode(500, "No se pudo guardar la inscripción.");
            }

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Se creó la inscripción al evento {eventoId}.", eventoId);

            InscripcionDTO inscripcionDTO = mapper.Map<InscripcionDTO>(inscripcion);
            return CreatedAtRoute("ObtenerMiInscripcion", new { eventoId }, inscripcionDTO);
        }

        [HttpPost("lote")]
        [Authorize(Policy = "esadmin")]
        public async Task<ActionResult> PostLote([FromRoute] int eventoId, [FromBody] List<string> emails)
        {
            Evento? evento = await contexto.Eventos.FirstOrDefaultAsync(x => x.Id == eventoId);

            if (evento is null)
            {
                logger.LogWarning("No se encontró el evento de id {eventoId} al intentar inscribir un lote.", eventoId);
                return NotFound();
            }

            if (evento.FechaInicio <= DateTime.Now)
            {
                ModelState.AddModelError(nameof(eventoId), "El evento ya empezó.");
                return ValidationProblem();
            }

            if (emails.Count == 0)
            {
                ModelState.AddModelError(nameof(emails), "Debe haber al menos un email.");
                return ValidationProblem();
            }

            if (emails.Distinct(StringComparer.OrdinalIgnoreCase).Count() != emails.Count)
            {
                ModelState.AddModelError(nameof(emails), "No se pueden repetir los emails.");
                return ValidationProblem();
            }

            List<Usuario> usuarios = await contexto.Users.Where(x => emails.Contains(x.Email!)).ToListAsync();
            List<string> emailsInexistentes = [.. emails.Except(usuarios.Select(x => x.Email!), StringComparer.OrdinalIgnoreCase)];

            if (emailsInexistentes.Count > 0)
            {
                ModelState.AddModelError(nameof(emails), $"Los siguientes emails no existen: {string.Join(", ", emailsInexistentes)}.");
                return ValidationProblem();
            }

            List<string> emailsInscriptos = await contexto.Inscripciones.Where(x => x.EventoId == eventoId && emails.Contains(x.Usuario!.Email!)).Select(x => x.Usuario!.Email!).ToListAsync();

            if (emailsInscriptos.Count > 0)
            {
                ModelState.AddModelError(nameof(emails), $"Los siguientes emails ya están inscriptos: {string.Join(", ", emailsInscriptos)}.");
                return ValidationProblem();
            }

            List<string> emailsMenores = [.. usuarios.Where(x => CalcularEdad(x.FechaNacimiento, evento.FechaInicio) < evento.EdadMinima).Select(x => x.Email!)];

            if (emailsMenores.Count > 0)
            {
                ModelState.AddModelError(nameof(emails), $"Los siguientes emails no llegan a los {evento.EdadMinima} años el día del evento: {string.Join(", ", emailsMenores)}.");
                return ValidationProblem();
            }

            int inscriptos = await contexto.Inscripciones.CountAsync(x => x.EventoId == eventoId);

            if (inscriptos + usuarios.Count > evento.Cupo)
            {
                ModelState.AddModelError(nameof(emails), $"El lote supera el cupo del evento. Cupo: {evento.Cupo}, inscriptos: {inscriptos}.");
                return ValidationProblem();
            }

            List<Inscripcion> inscripciones = [.. usuarios.Select(x => new Inscripcion { EventoId = eventoId, UsuarioId = x.Id, FechaInscripcion = DateTime.UtcNow })];

            try
            {
                contexto.AddRange(inscripciones);
                await contexto.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al guardar el lote de inscripciones al evento {eventoId}.", eventoId);
                return StatusCode(500, "No se pudo guardar el lote de inscripciones.");
            }

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Se crearon {cantidad} inscripciones al evento {eventoId}.", inscripciones.Count, eventoId);

            List<InscriptoDTO> inscriptosDTO = mapper.Map<List<InscriptoDTO>>(inscripciones);
            return CreatedAtRoute("ObtenerInscriptos", new { eventoId }, inscriptosDTO);
        }

        [HttpDelete("mia")]
        public async Task<ActionResult> DeleteMia([FromRoute] int eventoId)
        {
            Usuario? usuario = await servicioUsuario.ObtenerUsuario();

            if (usuario is null)
                return NotFound();

            int registrosBorrados = await contexto.Inscripciones.Where(x => x.EventoId == eventoId && x.UsuarioId == usuario.Id).ExecuteDeleteAsync();

            if (registrosBorrados == 0)
            {
                logger.LogWarning("No se encontró la inscripción al evento {eventoId} al intentar borrarla.", eventoId);
                return NotFound();
            }

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Se borró la inscripción al evento {eventoId}.", eventoId);

            return NoContent();
        }

        private static int CalcularEdad(DateOnly fechaNacimiento, DateTime fechaEvento)
        {
            DateOnly diaEvento = DateOnly.FromDateTime(fechaEvento);
            int edad = diaEvento.Year - fechaNacimiento.Year;

            // Si para el día del evento todavía no cumplió, le resto uno
            if (fechaNacimiento.AddYears(edad) > diaEvento)
                edad--;

            return edad;
        }
    }
}
