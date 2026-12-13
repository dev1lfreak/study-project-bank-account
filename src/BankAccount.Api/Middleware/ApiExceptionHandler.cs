using BankAccount.Api.Services;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace BankAccount.Api.Middleware;

public sealed class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger)
    : IExceptionHandler
{
    private static readonly Action<ILogger, string, Exception?> LogHandledException =
        LoggerMessage.Define<string>(
            LogLevel.Warning,
            new EventId(1, nameof(ApiExceptionHandler)),
            "Handled API exception: {Title}");

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not RequestValidationException validation)
        {
            return false;
        }

        const int statusCode = StatusCodes.Status400BadRequest;
        const string title = "Invalid request";
        LogHandledException(logger, title, exception);
        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(
            new ValidationProblemDetails(validation.Errors)
            {
                Status = statusCode,
                Title = title,
                Instance = httpContext.Request.Path,
            },
            options: null,
            contentType: "application/problem+json",
            cancellationToken: cancellationToken);

        return true;
    }
}
