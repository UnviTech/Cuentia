using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cuentia.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class GroupInvitations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // no se pierde nadie: GroupMembers ya copió a los invitados como miembros
            migrationBuilder.DropForeignKey(
                name: "FK_ExpensesGroups_Users_GuestID",
                table: "ExpensesGroups");

            migrationBuilder.DropIndex(
                name: "IX_ExpensesGroups_GuestID",
                table: "ExpensesGroups");

            migrationBuilder.DropColumn(
                name: "GuestID",
                table: "ExpensesGroups");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GuestID",
                table: "ExpensesGroups",
                type: "int",
                nullable: false,
                defaultValue: 0);

            // solo cabe una persona: la que antes entró o, si no hay más, quien lleva el grupo
            migrationBuilder.Sql("""
                UPDATE g SET GuestID = ISNULL((
                    SELECT TOP 1 m.UserID FROM GroupMembers m
                    WHERE m.ExpensesGroupID = g.ID AND m.UserID <> g.OwnerID AND m.JoinedAt IS NOT NULL
                    ORDER BY m.JoinedAt, m.ID), g.OwnerID)
                FROM ExpensesGroups g;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_ExpensesGroups_GuestID",
                table: "ExpensesGroups",
                column: "GuestID");

            migrationBuilder.AddForeignKey(
                name: "FK_ExpensesGroups_Users_GuestID",
                table: "ExpensesGroups",
                column: "GuestID",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
