using BlueContacts.Application.Common;
using BlueContacts.Domain.Contacts;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace BlueContacts.Api.Errors;

public sealed partial class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, title) = exception switch
        {
            ValidationException => (StatusCodes.Status400BadRequest, "Validation failed."),
            DomainValidationException => (StatusCodes.Status400BadRequest, "Validation failed."),
            IdentityValidationException => (StatusCodes.Status400BadRequest, "Validation failed."),
            ConflictException => (StatusCodes.Status409Conflict, "Conflict."),
            InvalidCredentialsException => (StatusCodes.Status401Unauthorized, "Invalid credentials."),
            ServiceUnavailableException => (StatusCodes.Status503ServiceUnavailable, "Service unavailable."),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
        };

        if (status == StatusCodes.Status500InternalServerError)
        {
            LogUnhandled(logger, exception, httpContext.Request.Path);
        }

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = exception is ValidationException validationException
                ? string.Join(" ", validationException.Errors.Select(error => error.ErrorMessage))
                : status is StatusCodes.Status409Conflict or StatusCodes.Status503ServiceUnavailable ? exception.Message : null,
            Instance = httpContext.Request.Path
        };
        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }

    [LoggerMessage(LogLevel.Error, "Unhandled request failure for {Path}")]
    private static partial void LogUnhandled(ILogger logger, Exception exception, string path);
}
