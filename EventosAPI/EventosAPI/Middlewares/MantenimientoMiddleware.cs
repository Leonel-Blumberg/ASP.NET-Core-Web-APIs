using EventosAPI.Opciones;
using Microsoft.Extensions.Options;

namespace EventosAPI.Middlewares
{
    public class MantenimientoMiddleware(RequestDelegate next, IOptionsMonitor<EventosOpciones> opciones, ILogger<MantenimientoMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext contexto)
        {
            if (opciones.CurrentValue.Mantenimiento && contexto.Request.Path.StartsWithSegments("/api"))
            {
                logger.LogWarning("Petición a ruta {Ruta} bloqueada: modo mantenimiento activo.", contexto.Request.Path);

                contexto.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                await contexto.Response.WriteAsync("API en mantenimiento.");

                return;
            }

            await next.Invoke(contexto);
        }
    }

    public static class MantenimientoMiddlewareExtensions
    {
        public static IApplicationBuilder UseMantenimiento(this IApplicationBuilder builder) => builder.UseMiddleware<MantenimientoMiddleware>();
    }
}
