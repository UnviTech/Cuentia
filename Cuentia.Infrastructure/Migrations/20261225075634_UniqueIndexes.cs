using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cuentia.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UniqueIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "EmailIndex",
                table: "AspNetUsers");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail",
                unique: true,
                filter: "[NormalizedEmail] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_asp_PaymentMethods_MethodType_ProviderName",
                table: "asp_PaymentMethods",
                columns: new[] { "MethodType", "ProviderName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_asp_Languages_Code",
                table: "asp_Languages",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_asp_Currencies_CodeISO",
                table: "asp_Currencies",
                column: "CodeISO",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_asp_Categories_Name",
                table: "asp_Categories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_asp_accounts_IBAN",
                table: "asp_accounts",
                column: "IBAN",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "EmailIndex",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_asp_PaymentMethods_MethodType_ProviderName",
                table: "asp_PaymentMethods");

            migrationBuilder.DropIndex(
                name: "IX_asp_Languages_Code",
                table: "asp_Languages");

            migrationBuilder.DropIndex(
                name: "IX_asp_Currencies_CodeISO",
                table: "asp_Currencies");

            migrationBuilder.DropIndex(
                name: "IX_asp_Categories_Name",
                table: "asp_Categories");

            migrationBuilder.DropIndex(
                name: "IX_asp_accounts_IBAN",
                table: "asp_accounts");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");
        }
    }
}
