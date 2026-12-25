using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cuentia.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PersonalMovements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_asp_Transfers_asp_ExpensesGroups_ExpensesGroupID",
                table: "asp_Transfers");

            migrationBuilder.AlterColumn<int>(
                name: "ExpensesGroupID",
                table: "asp_Expenses",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_asp_Transfers_asp_ExpensesGroups_ExpensesGroupID",
                table: "asp_Transfers",
                column: "ExpensesGroupID",
                principalTable: "asp_ExpensesGroups",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_asp_Transfers_asp_ExpensesGroups_ExpensesGroupID",
                table: "asp_Transfers");

            migrationBuilder.AlterColumn<int>(
                name: "ExpensesGroupID",
                table: "asp_Expenses",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_asp_Transfers_asp_ExpensesGroups_ExpensesGroupID",
                table: "asp_Transfers",
                column: "ExpensesGroupID",
                principalTable: "asp_ExpensesGroups",
                principalColumn: "ID");
        }
    }
}
