using System;
using System.Threading;
using System.Threading.Tasks;
using Api.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Lab5.Tests;

public class ApiExceptionHandlerTests
{
    [Fact]
    public async Task UnexpectedInvalidOperationIsLeftToDefaultExceptionHandler()
    {
        var handler = new ApiExceptionHandler(NullLogger<ApiExceptionHandler>.Instance);
        var context = new DefaultHttpContext();

        bool handled = await handler.TryHandleAsync(context, new InvalidOperationException(), CancellationToken.None);

        Assert.False(handled);
        Assert.False(context.Response.HasStarted);
        Assert.NotEqual(StatusCodes.Status409Conflict, context.Response.StatusCode);
    }
}
