using AutoMapper;
using EventosAPI.Datos;
using EventosAPI.DTOs.Lugar;
using EventosAPI.Entidades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventosAPI.Controllers
{
    [ApiController]
    [Route("api/lugares-coleccion")]
    [Authorize(Policy = "esadmin")]
    public class LugaresColeccionController(ApplicationDbContext contexto, IMapper mapper, ILogger<LugaresColeccionController> logger) : ControllerBase
    {
        [HttpGet("{ids}", Name = "ObtenerLugaresPorIds")]
        [AllowAnonymous]
        public async Task<ActionResult<List<LugarConEventosDTO>>> Get([FromRoute] string ids)
        {
            List<int> listaIds = [];

            foreach (string id in ids.Split(","))
            {
                if (int.TryParse(id, out int idInt) && !listaIds.Contains(idInt))
                    listaIds.Add(idInt);
            }

            if (listaIds.Count == 0)
            {
                ModelState.AddModelError(nameof(ids), "Ninguna id es válida.");
                return ValidationProblem();
            }

            List<Lugar> lugares = await contexto.Lugares.Include(x => x.Eventos).Where(x => listaIds.Contains(x.Id)).ToListAsync();

            if (lugares.Count != listaIds.Count)
            {
                if (logger.IsEnabled(LogLevel.Information))
                    logger.LogInformation("No se encontraron todos los lugares de ids {ids} al intentar buscarlos.", ids);

                return NotFound();
            }

            return mapper.Map<List<LugarConEventosDTO>>(lugares);
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] List<LugarCreacionDTO> lugaresCreacionDTO)
        {
            if (lugaresCreacionDTO.Count == 0)
            {
                ModelState.AddModelError(nameof(lugaresCreacionDTO), "Debe haber al menos un lugar.");
                return ValidationProblem();
            }

            List<Lugar> lugares = mapper.Map<List<Lugar>>(lugaresCreacionDTO);

            try
            {
                contexto.AddRange(lugares);
                await contexto.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al guardar {cantidad} lugares.", lugares.Count);
                return StatusCode(500, "No se pudieron guardar los lugares.");
            }

            string ids = string.Join(",", lugares.Select(x => x.Id));

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Se crearon los lugares {ids}.", ids);

            List<LugarDTO> lugaresDTO = mapper.Map<List<LugarDTO>>(lugares);
            return CreatedAtRoute("ObtenerLugaresPorIds", new { ids }, lugaresDTO);
        }
    }
}
