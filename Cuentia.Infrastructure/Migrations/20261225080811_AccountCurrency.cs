using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cuentia.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AccountCurrency : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CurrencyID",
                table: "Accounts",
                type: "int",
                nullable: true);

            // cuentas existentes: la moneda que más usan sus movimientos o, si no tienen, el euro (ID 2)
            migrationBuilder.Sql(@"
                UPDATE a SET CurrencyID = COALESCE(
                    (SELECT TOP 1 m.CurrencyID
                     FROM (SELECT AccountID, CurrencyID FROM Expenses
                           UNION ALL
                           SELECT AccountID, CurrencyID FROM Transfers) m
                     WHERE m.AccountID = a.ID
                     GROUP BY m.CurrencyID
                     ORDER BY COUNT(*) DESC, m.CurrencyID),
                    (SELECT ID FROM Currencies WHERE ID = 2),
                    (SELECT MIN(ID) FROM Currencies))
                FROM Accounts a");

            migrationBuilder.AlterColumn<int>(
                name: "CurrencyID",
                table: "Accounts",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_CurrencyID",
                table: "Accounts",
                column: "CurrencyID");

            migrationBuilder.AddForeignKey(
                name: "FK_Accounts_Currencies_CurrencyID",
                table: "Accounts",
                column: "CurrencyID",
                principalTable: "Currencies",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Accounts_Currencies_CurrencyID",
                table: "Accounts");

            migrationBuilder.DropIndex(
                name: "IX_Accounts_CurrencyID",
                table: "Accounts");

            migrationBuilder.DropColumn(
                name: "CurrencyID",
                table: "Accounts");
        }
    }
}
