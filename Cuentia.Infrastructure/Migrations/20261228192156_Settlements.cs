using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cuentia.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Settlements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SettlementID",
                table: "Transfers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Settlements",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    MovementDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpensesGroupID = table.Column<int>(type: "int", nullable: false),
                    CurrencyID = table.Column<int>(type: "int", nullable: false),
                    PayerID = table.Column<int>(type: "int", nullable: false),
                    PayeeID = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Settlements", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Settlements_Currencies_CurrencyID",
                        column: x => x.CurrencyID,
                        principalTable: "Currencies",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Settlements_ExpensesGroups_ExpensesGroupID",
                        column: x => x.ExpensesGroupID,
                        principalTable: "ExpensesGroups",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Settlements_Users_PayeeID",
                        column: x => x.PayeeID,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Settlements_Users_PayerID",
                        column: x => x.PayerID,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Transfers_SettlementID_UserID",
                table: "Transfers",
                columns: new[] { "SettlementID", "UserID" },
                unique: true,
                filter: "[SettlementID] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Settlements_CurrencyID",
                table: "Settlements",
                column: "CurrencyID");

            migrationBuilder.CreateIndex(
                name: "IX_Settlements_ExpensesGroupID",
                table: "Settlements",
                column: "ExpensesGroupID");

            migrationBuilder.CreateIndex(
                name: "IX_Settlements_PayeeID",
                table: "Settlements",
                column: "PayeeID");

            migrationBuilder.CreateIndex(
                name: "IX_Settlements_PayerID",
                table: "Settlements",
                column: "PayerID");

            migrationBuilder.AddForeignKey(
                name: "FK_Transfers_Settlements_SettlementID",
                table: "Transfers",
                column: "SettlementID",
                principalTable: "Settlements",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transfers_Settlements_SettlementID",
                table: "Transfers");

            migrationBuilder.DropTable(
                name: "Settlements");

            migrationBuilder.DropIndex(
                name: "IX_Transfers_SettlementID_UserID",
                table: "Transfers");

            migrationBuilder.DropColumn(
                name: "SettlementID",
                table: "Transfers");
        }
    }
}
