using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace BankAccount.Infrastructure.ConnectDataBase.Migrations;

[DbContext(typeof(BankDbContext))]
[Migration("20261213080000_RemovePasswordHashDefault")]
public sealed class RemovePasswordHashDefault : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Earlier deployments of PasswordHash left an empty default in PostgreSQL.
        migrationBuilder.Sql("ALTER TABLE bank_accounts ALTER COLUMN password_hash DROP DEFAULT;");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // The corrected PasswordHash migration also has no default.
    }
}
