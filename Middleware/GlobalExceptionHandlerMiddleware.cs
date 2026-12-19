using System.Net;
using System.Text.Json;
using citipassBD.DTOs.Common;

namespace citipassBD.Middleware
{
    public class GlobalExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

        public GlobalExceptionHandlerMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionHandlerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "An unexpected error occurred.");

                await HandleExceptionAsync(context, exception);
            }
        }

        private static async Task HandleExceptionAsync(
            HttpContext context,
            Exception exception)
        {
            var statusCode = exception switch
            {
                UnauthorizedAccessException =>
                    (int)HttpStatusCode.Unauthorized,

                ArgumentException =>
                    (int)HttpStatusCode.BadRequest,

                KeyNotFoundException =>
                    (int)HttpStatusCode.NotFound,

                _ => (int)HttpStatusCode.InternalServerError
            };

            var response = new ApiErrorResponseDto
            {
                StatusCode = statusCode,
                Message = statusCode == 500
                    ? "An internal server error occurred."
                    : exception.Message,
                Details = context.RequestServices
                    .GetRequiredService<IWebHostEnvironment>()
                    .IsDevelopment()
                        ? exception.StackTrace
                        : null,
                Timestamp = DateTime.UtcNow
            };

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response));
        }
    }
}