using Microsoft.EntityFrameworkCore;

namespace BankAccount.Infrastructure.ConnectDataBase;

public static class BankDbContextFactory
{
    public static BankDbContext Create(string connectionString)
    {
        DbContextOptions<BankDbContext> options = new DbContextOptionsBuilder<BankDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new BankDbContext(options);
    }
}
