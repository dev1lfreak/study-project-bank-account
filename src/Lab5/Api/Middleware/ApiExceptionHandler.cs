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
        var (statusCode, title) = exception switch
        {
            ValidationException => (StatusCodes.Status400BadRequest, "Invalid request"),
            InvalidOperationException => (StatusCodes.Status409Conflict, "Conflict"),
            _ => (0, string.Empty),
        };

        if (statusCode == 0)
        {
            return false;
        }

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
