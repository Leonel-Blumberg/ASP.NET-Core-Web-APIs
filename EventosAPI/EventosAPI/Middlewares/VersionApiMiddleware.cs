namespace EventosAPI.Middlewares
{
    public class VersionApiMiddleware(RequestDelegate next, IConfiguration configuracion)
    {
        public async Task InvokeAsync(HttpContext contexto)
        {
            contexto.Response.Headers["version-api"] = configuracion["VersionApi"];

            await next.Invoke(contexto);
        }
    }

    public static class VersionApiMiddlewareExtensions
    {
        public static IApplicationBuilder UseVersionApi(this IApplicationBuilder builder) => builder.UseMiddleware<VersionApiMiddleware>();
    }
}
