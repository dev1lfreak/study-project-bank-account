using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Api.Middleware;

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
        if (exception is not ValidationException)
        {
            return false;
        }

        const int statusCode = StatusCodes.Status400BadRequest;
        const string title = "Invalid request";
        LogHandledException(logger, title, exception);
        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(
            new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = title,
                Instance = httpContext.Request.Path,
            },
            cancellationToken);

        return true;
    }
}
