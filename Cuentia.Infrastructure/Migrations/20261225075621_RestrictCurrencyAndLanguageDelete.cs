using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cuentia.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RestrictCurrencyAndLanguageDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_asp_Expenses_asp_Currencies_CurrencyID",
                table: "asp_Expenses");

            migrationBuilder.DropForeignKey(
                name: "FK_asp_Transfers_asp_Currencies_CurrencyID",
                table: "asp_Transfers");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_asp_Languages_LanguageID",
                table: "AspNetUsers");

            migrationBuilder.AddForeignKey(
                name: "FK_asp_Expenses_asp_Currencies_CurrencyID",
                table: "asp_Expenses",
                column: "CurrencyID",
                principalTable: "asp_Currencies",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_asp_Transfers_asp_Currencies_CurrencyID",
                table: "asp_Transfers",
                column: "CurrencyID",
                principalTable: "asp_Currencies",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_asp_Languages_LanguageID",
                table: "AspNetUsers",
                column: "LanguageID",
                principalTable: "asp_Languages",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_asp_Expenses_asp_Currencies_CurrencyID",
                table: "asp_Expenses");

            migrationBuilder.DropForeignKey(
                name: "FK_asp_Transfers_asp_Currencies_CurrencyID",
                table: "asp_Transfers");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_asp_Languages_LanguageID",
                table: "AspNetUsers");

            migrationBuilder.AddForeignKey(
                name: "FK_asp_Expenses_asp_Currencies_CurrencyID",
                table: "asp_Expenses",
                column: "CurrencyID",
                principalTable: "asp_Currencies",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_asp_Transfers_asp_Currencies_CurrencyID",
                table: "asp_Transfers",
                column: "CurrencyID",
                principalTable: "asp_Currencies",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_asp_Languages_LanguageID",
                table: "AspNetUsers",
                column: "LanguageID",
                principalTable: "asp_Languages",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
