using System;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using BankAccount.Api.Dtos;
using BankAccount.Api.Middleware;
using BankAccount.Api.Services;
using BankAccount.Application.Services.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace BankAccount.UnitTests;

public class ApiExceptionHandlerTests
{
    private static readonly JsonSerializerOptions WebOptions = new(JsonSerializerDefaults.Web);

    [Theory]
    [InlineData("{}")]
    [InlineData("""{"id":-1,"password":"short","amount":10.005}""")]
    public async Task InvalidRequestReturnsAllFieldErrorsAsync(string json)
    {
        var repository = new FakeBankAccountRepository(0);
        var service = new BankApiService(
            new AccountService(repository, new PasswordHasher()),
            new LoginService(new FakeLoginRepository()),
            new TransactionService(repository));
        var request = JsonSerializer.Deserialize<MoneyOperationRequest>(json, WebOptions);
        RequestValidationException exception = await Assert.ThrowsAsync<RequestValidationException>(
            () => service.WithdrawAsync(request!, CancellationToken.None));

        var handler = new ApiExceptionHandler(NullLogger<ApiExceptionHandler>.Instance);
        var context = new DefaultHttpContext();
        using var body = new MemoryStream();
        context.Response.Body = body;

        Assert.True(await handler.TryHandleAsync(context, exception, CancellationToken.None));
        Assert.Equal(StatusCodes.Status400BadRequest, context.Response.StatusCode);
        Assert.Equal("application/problem+json", context.Response.ContentType);
        using JsonDocument document = JsonDocument.Parse(body.ToArray());
        JsonElement errors = document.RootElement.GetProperty("errors");
        Assert.NotEmpty(errors.GetProperty("amount").EnumerateArray());
        Assert.NotEmpty(errors.GetProperty("id").EnumerateArray());
        Assert.NotEmpty(errors.GetProperty("password").EnumerateArray());
    }

    [Fact]
    public async Task UnexpectedInvalidOperationIsLeftToDefaultExceptionHandlerAsync()
    {
        var handler = new ApiExceptionHandler(NullLogger<ApiExceptionHandler>.Instance);
        var context = new DefaultHttpContext();

        bool handled = await handler.TryHandleAsync(context, new InvalidOperationException(), CancellationToken.None);

        Assert.False(handled);
        Assert.False(context.Response.HasStarted);
        Assert.NotEqual(StatusCodes.Status409Conflict, context.Response.StatusCode);
    }
}
