using System.Net;

namespace UnitConversionApi.API.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(
            RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(
            HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                context.Response.StatusCode =
                    (int)HttpStatusCode.BadRequest;

                await context.Response.WriteAsJsonAsync(
                    new
                    {
                        Error = ex.Message
                    });
            }
        }
    }
}
