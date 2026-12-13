using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataBase.ConnectDataBase.Migrations
{
    /// <inheritdoc />
    public partial class PasswordHash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "password",
                table: "bank_accounts");

            migrationBuilder.AddColumn<string>(
                name: "password_hash",
                table: "bank_accounts",
                type: "character varying(512)",
                maxLength: 512,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "password_hash",
                table: "bank_accounts");

            migrationBuilder.AddColumn<long>(
                name: "password",
                table: "bank_accounts",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);
        }
    }
}
