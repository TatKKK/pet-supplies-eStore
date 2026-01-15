using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using pet_supplies_eStore.Application.Exceptions;

namespace pet_supplies_eStore.API.Middleware
{
    public sealed class GlobalHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalHandler> _logger;
        private readonly ProblemDetailsFactory _pdf;

        public GlobalHandler(ILogger<GlobalHandler> logger, ProblemDetailsFactory pdf)
        {
            _logger = logger;
            _pdf = pdf;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            _logger.LogError(exception, "Unhandled exception {TraceId}",
                httpContext.TraceIdentifier);

            var (status, title) = exception switch
            {
                MyValidationException => (StatusCodes.Status400BadRequest, "Validation failed"),
                KeyNotFoundException => (StatusCodes.Status404NotFound, "Resource not found"),
                NotFoundException => (StatusCodes.Status404NotFound, "Resource not found"),
                ConcurrencyException => (StatusCodes.Status409Conflict, "Concurrency conflict"),
                DbUpdateException => (StatusCodes.Status409Conflict, "Database update error"),
                UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Unauthorized"),
                ForbiddenException => (StatusCodes.Status403Forbidden, "Forbidden"),
                _ => (StatusCodes.Status500InternalServerError, "Unexpected error")
            };

            var env = httpContext.RequestServices.GetRequiredService<IHostEnvironment>();
            var showDetails = env.IsDevelopment() || status < 500;

            string detail;

            if (showDetails)
            {
                detail = exception.Message;
            }
            else if (status >= 500)
            {
                detail = "An unexpected error occurred. Please try again later.";
            }
            else
            {
                detail = exception.Message;
            }

            var problem = _pdf.CreateProblemDetails(
                httpContext,
                statusCode: status,
                title: title,
                detail: detail);

            problem.Extensions["traceId"] = httpContext.TraceIdentifier;

            if (exception is MyValidationException ve && ve.Errors is not null)
            {
                problem.Extensions["errors"] = ve.Errors;
            }

            httpContext.Response.StatusCode = status;
            httpContext.Response.ContentType = "application/problem+json";
            await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
            return true;
        }
    }
}
