using EventosAPI.Entidades;
using EventosAPI.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace EventosAPI.Servicios
{
    public class ServicioUsuario(UserManager<Usuario> userManager, IHttpContextAccessor contextAccessor) : IServicioUsuario
    {
        public async Task<Usuario?> ObtenerUsuario()
        {
            string? email = contextAccessor.HttpContext?.User.FindFirst("email")?.Value;

            if (email is null)
                return null;

            return await userManager.FindByEmailAsync(email);
        }
    }
}
