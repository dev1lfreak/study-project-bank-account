using Microsoft.EntityFrameworkCore.Design;

namespace BankAccount.Infrastructure.ConnectDataBase;

public sealed class BankDbContextDesignFactory : IDesignTimeDbContextFactory<BankDbContext>
{
    public BankDbContext CreateDbContext(string[] args)
    {
        string connectionString = Environment.GetEnvironmentVariable("BANK_DATABASE")
            ?? "Host=localhost;Port=6432;Username=postgres;Password=postgres;Database=postgres";

        return BankDbContextFactory.Create(connectionString);
    }
}
