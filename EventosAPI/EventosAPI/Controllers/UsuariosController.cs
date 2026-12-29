using AutoMapper;
using EventosAPI.Datos;
using EventosAPI.DTOs.Usuario;
using EventosAPI.Entidades;
using EventosAPI.Interfaces;
using EventosAPI.Opciones;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EventosAPI.Controllers
{
    [ApiController]
    [Route("api/usuarios")]
    [Authorize]
    public class UsuariosController(ApplicationDbContext contexto, IMapper mapper, UserManager<Usuario> userManager, SignInManager<Usuario> signInManager, IServicioUsuario servicioUsuario, IConfiguration configuracion, IOptions<EventosOpciones> opciones, ILogger<UsuariosController> logger) : ControllerBase
    {
        [HttpGet]
        [Authorize(Policy = "esadmin")]
        public async Task<IEnumerable<UsuarioDTO>> Get()
        {
            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Obteniendo el listado de usuarios.");

            List<Usuario> usuarios = await contexto.Users.ToListAsync();
            return mapper.Map<List<UsuarioDTO>>(usuarios);
        }

        [HttpGet("yo", Name = "ObtenerMisDatos")]
        public async Task<ActionResult<UsuarioDTO>> GetYo()
        {
            Usuario? usuario = await servicioUsuario.ObtenerUsuario();

            if (usuario is null)
                return NotFound();

            return mapper.Map<UsuarioDTO>(usuario);
        }

        [HttpPost("registro")]
        [AllowAnonymous]
        public async Task<ActionResult> Registrar([FromBody] RegistroUsuarioDTO registroUsuarioDTO)
        {
            Usuario usuario = mapper.Map<Usuario>(registroUsuarioDTO);
            IdentityResult resultado = await userManager.CreateAsync(usuario, registroUsuarioDTO.Password);

            if (!resultado.Succeeded)
            {
                foreach (IdentityError error in resultado.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                return ValidationProblem();
            }

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Se creó el usuario {email}.", usuario.Email);

            RespuestaAutenticacionDTO respuestaAutenticacion = await ConstruirToken(usuario);
            return CreatedAtRoute("ObtenerMisDatos", respuestaAutenticacion);
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<RespuestaAutenticacionDTO>> Login([FromBody] CredencialesUsuarioDTO credencialesUsuarioDTO)
        {
            Usuario? usuario = await userManager.FindByEmailAsync(credencialesUsuarioDTO.Email);

            if (usuario is null)
            {
                logger.LogWarning("Login incorrecto con el email {email}.", credencialesUsuarioDTO.Email);
                ModelState.AddModelError(string.Empty, "Login incorrecto.");
                return ValidationProblem();
            }

            Microsoft.AspNetCore.Identity.SignInResult resultado = await signInManager.CheckPasswordSignInAsync(usuario, credencialesUsuarioDTO.Password, lockoutOnFailure: false);

            if (!resultado.Succeeded)
            {
                logger.LogWarning("Login incorrecto con el email {email}.", credencialesUsuarioDTO.Email);
                ModelState.AddModelError(string.Empty, "Login incorrecto.");
                return ValidationProblem();
            }

            return await ConstruirToken(usuario);
        }

        [HttpGet("renovar-token")]
        public async Task<ActionResult<RespuestaAutenticacionDTO>> RenovarToken()
        {
            Usuario? usuario = await servicioUsuario.ObtenerUsuario();

            if (usuario is null)
                return NotFound();

            return await ConstruirToken(usuario);
        }

        [HttpPatch("yo")]
        public async Task<ActionResult> PatchYo([FromBody] JsonPatchDocument<UsuarioPatchDTO> patchDoc)
        {
            if (patchDoc is null)
                return BadRequest();

            Usuario? usuario = await servicioUsuario.ObtenerUsuario();

            if (usuario is null)
                return NotFound();

            UsuarioPatchDTO usuarioPatchDTO = mapper.Map<UsuarioPatchDTO>(usuario);

            patchDoc.ApplyTo(usuarioPatchDTO, ModelState);

            if (!TryValidateModel(usuarioPatchDTO))
                return ValidationProblem();

            mapper.Map(usuarioPatchDTO, usuario);
            IdentityResult resultado = await userManager.UpdateAsync(usuario);

            if (!resultado.Succeeded)
            {
                foreach (IdentityError error in resultado.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                return ValidationProblem();
            }

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Se modificó el usuario {email}.", usuario.Email);

            return NoContent();
        }

        [HttpPost("hacer-admin")]
        [Authorize(Policy = "esadmin")]
        public async Task<ActionResult> HacerAdmin([FromBody] EditarClaimDTO editarClaimDTO)
        {
            Usuario? usuario = await userManager.FindByEmailAsync(editarClaimDTO.Email);

            if (usuario is null)
            {
                logger.LogWarning("No se encontró el usuario {email} al intentar hacerlo admin.", editarClaimDTO.Email);
                return NotFound();
            }

            IList<Claim> claims = await userManager.GetClaimsAsync(usuario);

            if (claims.Any(x => x.Type == "esadmin"))
            {
                ModelState.AddModelError(nameof(editarClaimDTO.Email), $"El usuario {editarClaimDTO.Email} ya es admin.");
                return ValidationProblem();
            }

            await userManager.AddClaimAsync(usuario, new Claim("esadmin", "true"));

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Se hizo admin al usuario {email}.", editarClaimDTO.Email);

            return NoContent();
        }

        [HttpPost("remover-admin")]
        [Authorize(Policy = "esadmin")]
        public async Task<ActionResult> RemoverAdmin([FromBody] EditarClaimDTO editarClaimDTO)
        {
            Usuario? usuario = await userManager.FindByEmailAsync(editarClaimDTO.Email);

            if (usuario is null)
            {
                logger.LogWarning("No se encontró el usuario {email} al intentar quitarle el admin.", editarClaimDTO.Email);
                return NotFound();
            }

            IList<Claim> claims = await userManager.GetClaimsAsync(usuario);
            Claim? claimAdmin = claims.FirstOrDefault(x => x.Type == "esadmin");

            if (claimAdmin is null)
            {
                ModelState.AddModelError(nameof(editarClaimDTO.Email), $"El usuario {editarClaimDTO.Email} no es admin.");
                return ValidationProblem();
            }

            await userManager.RemoveClaimAsync(usuario, claimAdmin);

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Se le quitó el admin al usuario {email}.", editarClaimDTO.Email);

            return NoContent();
        }

        private async Task<RespuestaAutenticacionDTO> ConstruirToken(Usuario usuario)
        {
            List<Claim> claims = [new Claim("email", usuario.Email!)];
            claims.AddRange(await userManager.GetClaimsAsync(usuario));

            SymmetricSecurityKey llave = new(Encoding.UTF8.GetBytes(configuracion["LlaveJWT"]!));
            SigningCredentials credenciales = new(llave, SecurityAlgorithms.HmacSha256);
            DateTime expiracion = DateTime.UtcNow.AddHours(opciones.Value.HorasToken);

            JwtSecurityToken token = new(claims: claims, expires: expiracion, signingCredentials: credenciales);

            return new RespuestaAutenticacionDTO
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Expiracion = expiracion
            };
        }
    }
}
