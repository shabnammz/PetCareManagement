using Microsoft.AspNetCore.Diagnostics;
using PetCareManagement.Domain.Exceptions;

namespace PetCareManagement.API.Middlewares
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            _logger.LogError(exception, "Exception: {Message}", exception.Message);

            Console.WriteLine("=== GLOBAL EXCEPTION ===");
            Console.WriteLine($"Type: {exception.GetType().FullName}");
            Console.WriteLine($"Message: {exception.Message}");
            Console.WriteLine($"Inner: {exception.InnerException?.Message}");
            Console.WriteLine($"Inner2: {exception.InnerException?.InnerException?.Message}");
            Console.WriteLine($"Stack: {exception.StackTrace}");

            var (statusCode, message) = exception switch
            {
                NotFoundException ex => (StatusCodes.Status404NotFound, ex.Message),
                AlreadyExistsException ex => (StatusCodes.Status409Conflict, ex.Message),
                ConflictException ex => (StatusCodes.Status409Conflict, ex.Message),
                BadRequestException ex => (StatusCodes.Status400BadRequest, ex.Message),
                ForbiddenException ex => (StatusCodes.Status403Forbidden, ex.Message),
                Domain.Exceptions.InvalidOperationException ex => (StatusCodes.Status400BadRequest, ex.Message),
                _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
            };

            httpContext.Response.StatusCode = statusCode;
            await httpContext.Response.WriteAsJsonAsync(
                new { error = message }, cancellationToken);
            return true;
        }
    }
}
