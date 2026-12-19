
using citipassBD.DTOs.Common;

namespace citipassBD.Middleware
{
    public class GlobalExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;
        private readonly IWebHostEnvironment _environment;

        public GlobalExceptionHandlerMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionHandlerMiddleware> logger,
            IWebHostEnvironment environment)
        {
            _next = next;
            _logger = logger;
            _environment = environment;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Requested resource was not found.");

                if (context.Response.HasStarted)
                    throw;

                context.Response.Clear();
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                context.Response.ContentType = "application/json";

                var response = new ApiErrorResponseDto
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Message = "Requested resource was not found.",
                    Details = _environment.IsDevelopment()
                        ? ex.Message
                        : null,
                    Timestamp = DateTime.UtcNow
                };

                await context.Response.WriteAsJsonAsync(
                    response,
                    cancellationToken: context.RequestAborted);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred.");

                if (context.Response.HasStarted)
                    throw;

                context.Response.Clear();
                context.Response.StatusCode =
                    StatusCodes.Status500InternalServerError;
                context.Response.ContentType = "application/json";

                var response = new ApiErrorResponseDto
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = "An unexpected server error occurred.",
                    Details = _environment.IsDevelopment()
                        ? ex.Message
                        : null,
                    Timestamp = DateTime.UtcNow
                };

                await context.Response.WriteAsJsonAsync(
                    response,
                    cancellationToken: context.RequestAborted);
            }
        }
    }
}
