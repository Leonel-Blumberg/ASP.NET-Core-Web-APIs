using System.Diagnostics;

namespace EventosAPI.Middlewares
{
    public class TiempoDeRespuestaMiddleware(RequestDelegate next, ILogger<TiempoDeRespuestaMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext contexto)
        {
            Stopwatch reloj = Stopwatch.StartNew();
            int statusCode = StatusCodes.Status500InternalServerError; // Queda este si algo tira una excepción

            try
            {
                await next.Invoke(contexto);
                statusCode = contexto.Response.StatusCode;
            }
            finally
            {
                reloj.Stop();

                if (logger.IsEnabled(LogLevel.Information))
                    logger.LogInformation("Petición {Metodo} {Ruta} respondió {StatusCode} en {Ms}ms.", contexto.Request.Method, contexto.Request.Path, statusCode, reloj.ElapsedMilliseconds);
            }

            if (statusCode == StatusCodes.Status403Forbidden)
                logger.LogWarning("Petición a ruta {Ruta} rechazada: el usuario no tiene permiso.", contexto.Request.Path);
        }
    }

    public static class TiempoDeRespuestaMiddlewareExtensions
    {
        public static IApplicationBuilder UseTiempoDeRespuesta(this IApplicationBuilder builder) => builder.UseMiddleware<TiempoDeRespuestaMiddleware>();
    }
}
