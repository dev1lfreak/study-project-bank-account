using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BankAccount.Infrastructure.ConnectDataBase.Migrations
{
    /// <inheritdoc />
    public partial class PasswordHash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // A populated legacy database needs an explicit backfill before cutover.
            migrationBuilder.Sql("""
                ALTER TABLE bank_accounts ADD COLUMN IF NOT EXISTS password_hash varchar(512);
                DO $migration$
                BEGIN
                    IF EXISTS (SELECT 1 FROM bank_accounts WHERE NULLIF(btrim(password_hash), '') IS NULL) THEN
                        RAISE EXCEPTION 'PasswordHash requires a password_hash backfill for all existing accounts. See README.';
                    END IF;
                END
                $migration$;
                ALTER TABLE bank_accounts ALTER COLUMN password_hash SET NOT NULL;
                """);

            migrationBuilder.DropColumn(
                name: "password",
                table: "bank_accounts");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                LOCK TABLE bank_accounts IN ACCESS EXCLUSIVE MODE;
                DO $migration$
                BEGIN
                    IF EXISTS (SELECT 1 FROM bank_accounts) THEN
                        RAISE EXCEPTION 'Cannot reverse PasswordHash for existing accounts. Restore a backup.';
                    END IF;
                END
                $migration$;
                """);

            migrationBuilder.DropColumn(
                name: "password_hash",
                table: "bank_accounts");

            migrationBuilder.AddColumn<long>(
                name: "password",
                table: "bank_accounts",
                type: "bigint",
                nullable: false);
        }
    }
}
