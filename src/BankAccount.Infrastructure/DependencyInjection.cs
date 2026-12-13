using BankAccount.Application.Repositories;
using BankAccount.Infrastructure.Persistence;
using BankAccount.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BankAccount.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("BankDatabase")
            ?? throw new InvalidOperationException("BankDatabase connection string is not configured.");

        services.AddDbContext<BankDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IBankAccountRepository, BankAccountRepository>();
        services.AddScoped<ILoginRepository, LoginRepository>();
        return services;
    }

    public static async Task MigrateDatabaseAsync(this IServiceProvider services)
    {
        await using AsyncServiceScope scope = services.CreateAsyncScope();
        BankDbContext context = scope.ServiceProvider.GetRequiredService<BankDbContext>();
        await context.Database.MigrateAsync();
    }
}
