using AutoMapper;
using EventosAPI.Datos;
using EventosAPI.DTOs.Consulta;
using EventosAPI.Entidades;
using EventosAPI.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventosAPI.Controllers
{
    [ApiController]
    [Route("api/eventos/{eventoId:int}/consultas")]
    [Authorize]
    public class ConsultasController(ApplicationDbContext contexto, IMapper mapper, IRepositorioConsultas repositorio, IServicioUsuario servicioUsuario, ILogger<ConsultasController> logger) : ControllerBase
    {
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<ConsultaDTO>>> Get([FromRoute] int eventoId)
        {
            bool existeEvento = await contexto.Eventos.AnyAsync(x => x.Id == eventoId);

            if (!existeEvento)
            {
                if (logger.IsEnabled(LogLevel.Information))
                    logger.LogInformation("No se encontró el evento de id {eventoId} al intentar buscar sus consultas.", eventoId);

                return NotFound();
            }

            IReadOnlyCollection<Consulta> consultas = repositorio.ObtenerConsultasPorEvento(eventoId);
            return mapper.Map<List<ConsultaDTO>>(consultas);
        }

        [HttpGet("{id:guid}", Name = "ObtenerConsultaPorId")]
        [AllowAnonymous]
        public async Task<ActionResult<ConsultaDTO>> Get([FromRoute] int eventoId, [FromRoute] Guid id)
        {
            bool existeEvento = await contexto.Eventos.AnyAsync(x => x.Id == eventoId);

            if (!existeEvento)
            {
                if (logger.IsEnabled(LogLevel.Information))
                    logger.LogInformation("No se encontró el evento de id {eventoId} al intentar buscar una consulta.", eventoId);

                return NotFound();
            }

            Consulta? consulta = repositorio.ObtenerConsultaPorId(id);

            if (consulta is null || consulta.EventoId != eventoId)
            {
                if (logger.IsEnabled(LogLevel.Information))
                    logger.LogInformation("No se encontró la consulta de id {id} al intentar buscarla.", id);

                return NotFound();
            }

            return mapper.Map<ConsultaDTO>(consulta);
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromRoute] int eventoId, [FromBody] ConsultaCreacionDTO consultaCreacionDTO)
        {
            bool existeEvento = await contexto.Eventos.AnyAsync(x => x.Id == eventoId);

            if (!existeEvento)
            {
                logger.LogWarning("No se encontró el evento de id {eventoId} al intentar crear una consulta.", eventoId);
                return NotFound();
            }

            Usuario? usuario = await servicioUsuario.ObtenerUsuario();

            if (usuario is null)
                return NotFound();

            Consulta consulta = new()
            {
                EventoId = eventoId,
                UsuarioId = usuario.Id,
                Texto = consultaCreacionDTO.Texto,
                FechaPublicacion = DateTime.UtcNow
            };

            Consulta consultaCreada;

            try
            {
                consultaCreada = repositorio.Agregar(consulta);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al guardar la consulta {texto}.", consulta.Texto);
                return StatusCode(500, "No se pudo guardar la consulta.");
            }

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Se creó la consulta {id}.", consultaCreada.Id);

            ConsultaDTO consultaDTO = mapper.Map<ConsultaDTO>(consultaCreada);
            return CreatedAtRoute("ObtenerConsultaPorId", new { eventoId, id = consultaCreada.Id }, consultaDTO);
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult> Delete([FromRoute] int eventoId, [FromRoute] Guid id)
        {
            bool existeEvento = await contexto.Eventos.AnyAsync(x => x.Id == eventoId);

            if (!existeEvento)
            {
                logger.LogWarning("No se encontró el evento de id {eventoId} al intentar borrar una consulta.", eventoId);
                return NotFound();
            }

            Consulta? consulta = repositorio.ObtenerConsultaPorId(id);

            if (consulta is null || consulta.EventoId != eventoId)
            {
                logger.LogWarning("No se encontró la consulta de id {id} al intentar borrarla.", id);
                return NotFound();
            }

            Usuario? usuario = await servicioUsuario.ObtenerUsuario();

            if (usuario is null)
                return NotFound();

            if (consulta.UsuarioId != usuario.Id)
                return Forbid();

            repositorio.Eliminar(id);

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Se borró la consulta {id}.", id);

            return NoContent();
        }
    }
}
