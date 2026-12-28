using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cuentia.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ExpensePartnerShare : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            // los gastos de grupo que ya existen van a medias. El último 1 trunca: si sobra un céntimo, lo asume quien pagó
            migrationBuilder.Sql("UPDATE Expenses SET PartnerShare = ROUND(Amount / 2, 2, 1) WHERE ExpensesGroupID IS NOT NULL");
            migrationBuilder.Sql("UPDATE PlannedExpenses SET PartnerShare = ROUND(Amount / 2, 2, 1) WHERE ExpensesGroupID IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PartnerShare",
                table: "PlannedExpenses");

            migrationBuilder.DropColumn(
                name: "PartnerShare",
                table: "Expenses");
        }
    }
}
