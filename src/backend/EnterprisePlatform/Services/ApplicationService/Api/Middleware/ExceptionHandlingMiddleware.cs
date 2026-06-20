using EP.ApplicationService.Domain.Exceptions;
using EP.BuildingBlocks.Infrastructure.EventStore;
using System.Text.Json;
using FluentValidation;
namespace EP.ApplicationService.Api.Middleware
{
    public sealed class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
            catch (ValidationException ex)
            {
                await HandleValidationException(context, ex);
            }
            catch (DomainException ex)
            {
                await HandleDomainException(context, ex);
            }
            catch (ConcurrencyException ex)
            {
                await HandleConcurrencyException(context, ex);
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("not found"))
            {
                await HandleNotFoundException(context, ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception");
                await HandleUnhandledException(context);
            }
        }

        private static async Task HandleValidationException(HttpContext context, ValidationException ex)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            context.Response.ContentType = "application/problem+json";

            var problem = new
            {
                title = "Validation Error",
                status = 400,
                errors = ex.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage })
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
        }

        private static async Task HandleDomainException(HttpContext context, DomainException ex)
        {
            context.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
            context.Response.ContentType = "application/problem+json";

            var problem = new
            {
                title = "Business Rule Violation",
                status = 422,
                detail = ex.Message
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
        }

        private static async Task HandleConcurrencyException(HttpContext context, ConcurrencyException ex)
        {
            context.Response.StatusCode = StatusCodes.Status409Conflict;
            context.Response.ContentType = "application/problem+json";

            var problem = new
            { 
                title = "Concurrency Conflict",
                status = 409,
                detail = ex.Message
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
        }

        private static async Task HandleNotFoundException(HttpContext context, Exception ex)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            context.Response.ContentType = "application/problem+json";

            var problem = new
            { 
                title = "Not Found",
                status = 404,
                detail = ex.Message
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
        }

        private static async Task HandleUnhandledException(HttpContext context)
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/problem+json";

            var problem = new
            {   
                title = "Internal Server Error",
                status = 500,
                detail = "An unexpected error occurred."
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
        }
    }
}
