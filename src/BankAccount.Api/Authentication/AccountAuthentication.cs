using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.BearerToken;

namespace BankAccount.Api.Authentication;

public static class AccountAuthentication
{
    public static IServiceCollection AddAccountAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(BearerTokenDefaults.AuthenticationScheme)
            .AddBearerToken(options => options.BearerTokenExpiration = TimeSpan.FromMinutes(30));
        services.AddAuthorization();
        return services;
    }

    public static ClaimsPrincipal CreatePrincipal(long accountId)
    {
        var claim = new Claim(ClaimTypes.NameIdentifier, accountId.ToString(CultureInfo.InvariantCulture));
        return new ClaimsPrincipal(new ClaimsIdentity([claim], BearerTokenDefaults.AuthenticationScheme));
    }

    public static long GetAccountId(this ClaimsPrincipal user) =>
        long.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!, CultureInfo.InvariantCulture);
}
