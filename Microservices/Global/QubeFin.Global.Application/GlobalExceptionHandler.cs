using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace QubeFin.Global.Application
{
    // Same as the other services: a FluentValidation failure becomes 400 with { errors: [messages] }
    // (the web app shows errors[0]); anything else becomes 500 with the message as the title.
    public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var problemDetails = new ProblemDetails
            {
                Instance = httpContext.Request.Path
            };

            if (exception is ValidationException fluentException)
            {
                problemDetails.Title = "one or more validation errors occurred.";
                problemDetails.Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1";
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                List<string> validationErrors = [];
                foreach (var error in fluentException.Errors)
                {
                    validationErrors.Add(error.ErrorMessage);
                }
                problemDetails.Extensions.Add("errors", validationErrors);
                logger.LogWarning("Validation failed on {Path}: {Errors}", httpContext.Request.Path, string.Join("; ", validationErrors));
                logger.LogWarning("Validation failed on {Path}: {Errors}", httpContext.Request.Path, string.Join(" | ", validationErrors));
            }
            else if (exception is BadHttpRequestException badRequest)
            {
                // The body or query could not be read (e.g. a malformed date or GUID): the caller's mistake, so 400 with the reason.
                problemDetails.Title = "one or more validation errors occurred.";
                problemDetails.Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1";
                httpContext.Response.StatusCode = badRequest.StatusCode;
                var reason = exception.InnerException is System.Text.Json.JsonException json
                    ? $"Invalid value at {json.Path?.TrimStart('$', '.')}. Check the allowed values for that field."
                    : exception.Message;
                problemDetails.Extensions.Add("errors", new List<string> { reason });
                logger.LogWarning("Bad request on {Path}: {Reason}", httpContext.Request.Path, reason);
            }
            else
            {
                httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
                problemDetails.Title = exception.Message;
                httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
                logger.LogError(exception, "Unhandled exception on {Path}", httpContext.Request.Path);
            }

            problemDetails.Status = httpContext.Response.StatusCode;
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken).ConfigureAwait(false);
            return true;
        }
    }
}
