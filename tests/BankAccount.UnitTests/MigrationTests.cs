using System.Linq;
using BankAccount.Infrastructure.Persistence;
using BankAccount.Infrastructure.Persistence.Migrations;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Xunit;

namespace BankAccount.UnitTests;

public class MigrationTests
{
    [Fact]
    public void InitialCreateGeneratesTheFinalAccountSchemaDirectly()
    {
        using BankDbContext context = BankDbContextFactory.Create("Host=localhost");

        string sql = context.GetService<IMigrator>().GenerateScript(toMigration: nameof(InitialCreate));

        Assert.Contains("password_hash character varying(512) NOT NULL", sql);
        Assert.DoesNotContain("ALTER TABLE bank_accounts", sql);
    }

    [Fact]
    public void AccountsAreCreatedWithARequiredHashAndNoPasswordColumn()
    {
        var migration = new InitialCreate();
        CreateTableOperation accounts = migration.UpOperations
            .OfType<CreateTableOperation>()
            .Single(table => table.Name == "bank_accounts");

        Assert.DoesNotContain(accounts.Columns, column => column.Name == "password");
        AddColumnOperation hash = Assert.Single(accounts.Columns, column => column.Name == "password_hash");
        Assert.Equal(typeof(string), hash.ClrType);
        Assert.Equal(512, hash.MaxLength);
        Assert.False(hash.IsNullable);
        Assert.Null(hash.DefaultValue);
        Assert.Null(hash.DefaultValueSql);
    }
}
