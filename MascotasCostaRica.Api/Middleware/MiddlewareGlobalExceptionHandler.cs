using System.Net;

namespace MascotasCostaRica.Api.Middleware
{
    public class MiddlewareGlobalExceptionHandler
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<MiddlewareGlobalExceptionHandler> _logger;

        public MiddlewareGlobalExceptionHandler(RequestDelegate next, ILogger<MiddlewareGlobalExceptionHandler> logger)
        {
            _next = next;
            _logger = logger;
        }


        //Como se configura el middleware

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context); // cualquier error que pase aca, va ir a al catch
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error no controlado en {Ruta}", context.Request.Path);
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            ExceptionResponse response = exception switch
            {
                //Aqui se pueden agregar mas tipos de excepciones
                KeyNotFoundException => new ExceptionResponse(HttpStatusCode.NotFound, "No se ha encontrado el recurso"),
                UnauthorizedAccessException => new ExceptionResponse(HttpStatusCode.Unauthorized, "No tiene permisos para acceder a este recurso"),
                NotImplementedException => new ExceptionResponse(HttpStatusCode.NotImplemented, "La funcionalidad no está implementada"),
                _ => new ExceptionResponse(HttpStatusCode.InternalServerError, "Ocurrió un error inesperado.")

            };

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)response.StatusCode;
            await context.Response.WriteAsJsonAsync(response);


        }
    }
}
