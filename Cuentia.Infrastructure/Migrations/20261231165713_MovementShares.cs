using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cuentia.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MovementShares : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ExpenseShares",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExpenseID = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    UserID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExpenseShares", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ExpenseShares_Expenses_ExpenseID",
                        column: x => x.ExpenseID,
                        principalTable: "Expenses",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExpenseShares_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PlannedExpenseShares",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlannedExpenseID = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    UserID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlannedExpenseShares", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PlannedExpenseShares_PlannedExpenses_PlannedExpenseID",
                        column: x => x.PlannedExpenseID,
                        principalTable: "PlannedExpenses",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PlannedExpenseShares_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseShares_ExpenseID_UserID",
                table: "ExpenseShares",
                columns: new[] { "ExpenseID", "UserID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseShares_UserID",
                table: "ExpenseShares",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_PlannedExpenseShares_PlannedExpenseID_UserID",
                table: "PlannedExpenseShares",
                columns: new[] { "PlannedExpenseID", "UserID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PlannedExpenseShares_UserID",
                table: "PlannedExpenseShares",
                column: "UserID");

            // antes solo se guardaba la parte de la otra persona: ahora hay una fila para ella y otra, con el resto, para quien paga
            migrationBuilder.Sql("""
                INSERT INTO ExpenseShares (ExpenseID, UserID, Amount, CreatedAt)
                SELECT e.ID, CASE WHEN e.UserID = g.OwnerID THEN g.GuestID ELSE g.OwnerID END, ISNULL(e.PartnerShare, ROUND(e.Amount / 2, 2, 1)), e.CreatedAt
                FROM Expenses e JOIN ExpensesGroups g ON g.ID = e.ExpensesGroupID;

                INSERT INTO ExpenseShares (ExpenseID, UserID, Amount, CreatedAt)
                SELECT e.ID, e.UserID, e.Amount - s.Amount, e.CreatedAt
                FROM Expenses e JOIN ExpenseShares s ON s.ExpenseID = e.ID
                WHERE e.Amount > s.Amount;

                INSERT INTO PlannedExpenseShares (PlannedExpenseID, UserID, Amount, CreatedAt)
                SELECT e.ID, CASE WHEN e.UserID = g.OwnerID THEN g.GuestID ELSE g.OwnerID END, ISNULL(e.PartnerShare, ROUND(e.Amount / 2, 2, 1)), e.CreatedAt
                FROM PlannedExpenses e JOIN ExpensesGroups g ON g.ID = e.ExpensesGroupID;

                INSERT INTO PlannedExpenseShares (PlannedExpenseID, UserID, Amount, CreatedAt)
                SELECT e.ID, e.UserID, e.Amount - s.Amount, e.CreatedAt
                FROM PlannedExpenses e JOIN PlannedExpenseShares s ON s.PlannedExpenseID = e.ID
                WHERE e.Amount > s.Amount;
                """);

            migrationBuilder.DropColumn(
                name: "PartnerShare",
                table: "PlannedExpenses");

            migrationBuilder.DropColumn(
                name: "PartnerShare",
                table: "Expenses");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "PartnerShare",
                table: "PlannedExpenses",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PartnerShare",
                table: "Expenses",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            // con más de dos personas en el grupo, lo que les toca a las demás queda sumado
            migrationBuilder.Sql("""
                UPDATE e SET PartnerShare = (SELECT ISNULL(SUM(s.Amount), 0) FROM ExpenseShares s WHERE s.ExpenseID = e.ID AND s.UserID <> e.UserID)
                FROM Expenses e WHERE e.ExpensesGroupID IS NOT NULL;

                UPDATE e SET PartnerShare = (SELECT ISNULL(SUM(s.Amount), 0) FROM PlannedExpenseShares s WHERE s.PlannedExpenseID = e.ID AND s.UserID <> e.UserID)
                FROM PlannedExpenses e WHERE e.ExpensesGroupID IS NOT NULL;
                """);

            migrationBuilder.DropTable(
                name: "ExpenseShares");

            migrationBuilder.DropTable(
                name: "PlannedExpenseShares");
        }
    }
}
