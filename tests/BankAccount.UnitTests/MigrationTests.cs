using BankAccount.Infrastructure.ConnectDataBase;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Xunit;

namespace BankAccount.UnitTests;

public class MigrationTests
{
    [Fact]
    public void UpgradeChecksBackfillBeforeDroppingLegacyColumn()
    {
        using BankDbContext context = BankDbContextFactory.Create("Host=localhost");
        string sql = context.GetService<IMigrator>().GenerateScript();

        Assert.Matches(@"(?s)RAISE EXCEPTION 'PasswordHash requires.*SET NOT NULL.*DROP COLUMN ""?password""?;", sql);
        Assert.DoesNotContain("DEFAULT ''", sql);
    }

    [Fact]
    public void PreviouslyMigratedDatabaseOnlyDropsTheDefault()
    {
        using BankDbContext context = BankDbContextFactory.Create("Host=localhost");
        string sql = context.GetService<IMigrator>().GenerateScript("20261213073918_PasswordHash");

        Assert.Contains("ALTER COLUMN password_hash DROP DEFAULT", sql);
        Assert.DoesNotContain("DROP COLUMN", sql);
    }
}
