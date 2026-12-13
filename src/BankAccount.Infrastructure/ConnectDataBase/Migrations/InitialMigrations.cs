using Microsoft.EntityFrameworkCore;

namespace BankAccount.Infrastructure.ConnectDataBase.Migrations;

public class InitialMigrations
{
    private readonly string _connectionString;

    public InitialMigrations(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void Initialize()
    {
        using BankDbContext context = BankDbContextFactory.Create(_connectionString);
        context.Database.Migrate();
    }
}