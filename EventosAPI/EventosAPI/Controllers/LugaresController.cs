using AutoMapper;
using EventosAPI.Datos;
using EventosAPI.DTOs.Lugar;
using EventosAPI.Entidades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace EventosAPI.Controllers
{
    [ApiController]
    [Route("api/lugares")]
    [Authorize(Policy = "esadmin")]
    public class LugaresController(ApplicationDbContext contexto, IMapper mapper, ILogger<LugaresController> logger) : ControllerBase
    {
        [HttpGet]
        [AllowAnonymous]
        public async Task<IEnumerable<LugarDTO>> Get()
        {
            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Obteniendo el listado de lugares.");

            List<Lugar> lugares = await contexto.Lugares.ToListAsync();
            return mapper.Map<List<LugarDTO>>(lugares);
        }

        [HttpGet("{id:int}", Name = "ObtenerLugarPorId")]
        [AllowAnonymous]
        public async Task<ActionResult<LugarConEventosDTO>> Get([FromRoute] int id)
        {
            Lugar? lugar = await contexto.Lugares.Include(x => x.Eventos).FirstOrDefaultAsync(x => x.Id == id);

            if (lugar is null)
            {
                if (logger.IsEnabled(LogLevel.Information))
                    logger.LogInformation("No se encontró el lugar de id {id} al intentar buscarlo.", id);

                return NotFound();
            }

            return mapper.Map<LugarConEventosDTO>(lugar);
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] LugarCreacionDTO lugarCreacionDTO)
        {
            Lugar lugar = mapper.Map<Lugar>(lugarCreacionDTO);

            try
            {
                contexto.Add(lugar);
                await contexto.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al guardar el lugar {nombre}.", lugar.Nombre);
                return StatusCode(500, "No se pudo guardar el lugar.");
            }

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Se creó el lugar {id}.", lugar.Id);

            LugarDTO lugarDTO = mapper.Map<LugarDTO>(lugar);
            return CreatedAtRoute("ObtenerLugarPorId", new { id = lugar.Id }, lugarDTO);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete([FromRoute] int id)
        {
            int registrosBorrados;

            try
            {
                registrosBorrados = await contexto.Lugares.Where(x => x.Id == id).ExecuteDeleteAsync();
            }
            catch (DbException ex)
            {
                logger.LogError(ex, "Error al borrar el lugar {id}.", id);
                ModelState.AddModelError(nameof(id), "No se puede borrar un lugar que tiene eventos.");
                return ValidationProblem();
            }

            if (registrosBorrados == 0)
            {
                logger.LogWarning("No se encontró el lugar de id {id} al intentar borrarlo.", id);
                return NotFound();
            }

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Se borró el lugar {id}.", id);

            return NoContent();
        }
    }
}
