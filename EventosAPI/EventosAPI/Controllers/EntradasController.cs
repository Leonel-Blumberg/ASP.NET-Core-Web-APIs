using AutoMapper;
using EventosAPI.Datos;
using EventosAPI.DTOs.Entrada;
using EventosAPI.Entidades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace EventosAPI.Controllers
{
    [ApiController]
    [Route("api/entradas")]
    [Authorize(Policy = "esadmin")]
    public class EntradasController(ApplicationDbContext contexto, IMapper mapper, IDataProtectionProvider protectionProvider, ILogger<EntradasController> logger) : ControllerBase
    {
        private readonly IDataProtector protectorEntradas = protectionProvider.CreateProtector("Entradas");

        [HttpPost("validar")]
        public async Task<ActionResult<EntradaDTO>> Validar([FromBody] EntradaValidacionDTO entradaValidacionDTO)
        {
            string entrada;

            try
            {
                entrada = protectorEntradas.Unprotect(entradaValidacionDTO.CodigoEntrada);
            }
            catch (CryptographicException)
            {
                ModelState.AddModelError(nameof(entradaValidacionDTO.CodigoEntrada), "El código de entrada no es válido.");
                return ValidationProblem();
            }

            string[] ids = entrada.Split(",");
            int eventoId = int.Parse(ids[0]);
            string usuarioId = ids[1];

            Inscripcion? inscripcion = await contexto.Inscripciones.Include(x => x.Evento).Include(x => x.Usuario).FirstOrDefaultAsync(x => x.EventoId == eventoId && x.UsuarioId == usuarioId);

            if (inscripcion is null)
            {
                logger.LogWarning("No se encontró la inscripción al evento {eventoId} al intentar validar una entrada.", eventoId);
                return NotFound();
            }

            return mapper.Map<EntradaDTO>(inscripcion);
        }
    }
}
