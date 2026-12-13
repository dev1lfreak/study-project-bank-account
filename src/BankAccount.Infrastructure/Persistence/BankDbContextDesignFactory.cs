using Microsoft.EntityFrameworkCore.Design;

namespace BankAccount.Infrastructure.Persistence;

public sealed class BankDbContextDesignFactory : IDesignTimeDbContextFactory<BankDbContext>
{
    public BankDbContext CreateDbContext(string[] args)
    {
        string connectionString = BankDatabaseConfiguration.Resolve(
            Environment.GetEnvironmentVariable("ConnectionStrings__BankDatabase"));

        return BankDbContextFactory.Create(connectionString);
    }
}
