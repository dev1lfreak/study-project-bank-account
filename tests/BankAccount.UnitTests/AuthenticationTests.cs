using System.Linq;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using BankAccount.Api.Authentication;
using BankAccount.Api.Endpoints;
using BankAccount.Application.Services.Abstractions;
using BankAccount.Application.Services.Application;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BankAccount.UnitTests;

public class AuthenticationTests
{
    [Fact]
    public async Task OnlyRegistrationAndLoginArePublicAsync()
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder();
        builder.Services.AddAccountAuthentication();
        builder.Services.AddScoped<AccountService>();
        builder.Services.AddScoped<ILoginService, LoginService>();
        builder.Services.AddScoped<ITransactionService, TransactionService>();
        await using WebApplication app = builder.Build();
        app.MapAccountEndpoints();

        Endpoint[] endpoints = ((IEndpointRouteBuilder)app).DataSources.SelectMany(source => source.Endpoints).ToArray();
        Assert.Equal(6, endpoints.Length);
        foreach (Endpoint endpoint in endpoints)
        {
            string? name = endpoint.Metadata.GetMetadata<IEndpointNameMetadata>()?.EndpointName;
            bool requiresAuthorization = endpoint.Metadata.GetMetadata<IAuthorizeData>() is not null;
            Assert.Equal(name is not ("CreateAccount" or "Login"), requiresAuthorization);
        }
    }

    [Fact]
    public async Task BearerTokenPreservesAccountIdentityAcrossRequestsAsync()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDataProtection().UseEphemeralDataProtectionProvider();
        services.AddAccountAuthentication();
        await using ServiceProvider provider = services.BuildServiceProvider();
        await using AsyncServiceScope loginScope = provider.CreateAsyncScope();
        var login = new DefaultHttpContext { RequestServices = loginScope.ServiceProvider };
        using var body = new MemoryStream();
        login.Response.Body = body;
        await login.SignInAsync(AccountAuthentication.CreatePrincipal(42));

        using JsonDocument response = JsonDocument.Parse(body.ToArray());
        string? token = response.RootElement.GetProperty("accessToken").GetString();
        Assert.False(string.IsNullOrEmpty(token));
        await using AsyncServiceScope accountScope = provider.CreateAsyncScope();
        var account = new DefaultHttpContext { RequestServices = accountScope.ServiceProvider };
        account.Request.Headers.Authorization = $"Bearer {token}";

        AuthenticateResult result = await account.AuthenticateAsync();

        Assert.True(result.Succeeded);
        Assert.Equal(42, result.Principal.GetAccountId());
    }
}
