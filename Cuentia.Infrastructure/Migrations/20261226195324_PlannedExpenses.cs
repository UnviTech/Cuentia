using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cuentia.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PlannedExpenses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PlannedExpenses",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Frequency = table.Column<int>(type: "int", nullable: false),
                    DayOfMonth = table.Column<int>(type: "int", nullable: false),
                    ExpensesGroupID = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    MovementDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    CurrencyID = table.Column<int>(type: "int", nullable: false),
                    CategoryID = table.Column<int>(type: "int", nullable: false),
                    PaymentMethodID = table.Column<int>(type: "int", nullable: false),
                    AccountID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlannedExpenses", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PlannedExpenses_Accounts_AccountID",
                        column: x => x.AccountID,
                        principalTable: "Accounts",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PlannedExpenses_Categories_CategoryID",
                        column: x => x.CategoryID,
                        principalTable: "Categories",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PlannedExpenses_Currencies_CurrencyID",
                        column: x => x.CurrencyID,
                        principalTable: "Currencies",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PlannedExpenses_ExpensesGroups_ExpensesGroupID",
                        column: x => x.ExpensesGroupID,
                        principalTable: "ExpensesGroups",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PlannedExpenses_PaymentMethods_PaymentMethodID",
                        column: x => x.PaymentMethodID,
                        principalTable: "PaymentMethods",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PlannedExpenses_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PlannedExpenses_AccountID",
                table: "PlannedExpenses",
                column: "AccountID");

            migrationBuilder.CreateIndex(
                name: "IX_PlannedExpenses_CategoryID",
                table: "PlannedExpenses",
                column: "CategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_PlannedExpenses_CurrencyID",
                table: "PlannedExpenses",
                column: "CurrencyID");

            migrationBuilder.CreateIndex(
                name: "IX_PlannedExpenses_ExpensesGroupID",
                table: "PlannedExpenses",
                column: "ExpensesGroupID");

            migrationBuilder.CreateIndex(
                name: "IX_PlannedExpenses_PaymentMethodID",
                table: "PlannedExpenses",
                column: "PaymentMethodID");

            migrationBuilder.CreateIndex(
                name: "IX_PlannedExpenses_UserID",
                table: "PlannedExpenses",
                column: "UserID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlannedExpenses");
        }
    }
}
