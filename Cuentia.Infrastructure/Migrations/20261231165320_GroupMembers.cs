using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cuentia.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class GroupMembers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GroupMembers",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Status = table.Column<int>(type: "int", nullable: false),
                    JoinedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExpensesGroupID = table.Column<int>(type: "int", nullable: false),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupMembers", x => x.ID);
                    table.ForeignKey(
                        name: "FK_GroupMembers_ExpensesGroups_ExpensesGroupID",
                        column: x => x.ExpensesGroupID,
                        principalTable: "ExpensesGroups",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GroupMembers_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GroupMembers_ExpensesGroupID_UserID",
                table: "GroupMembers",
                columns: new[] { "ExpensesGroupID", "UserID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GroupMembers_UserID",
                table: "GroupMembers",
                column: "UserID");

            // propietario e invitado de cada grupo pasan a ser miembros activos (Status 2) desde que se creó
            migrationBuilder.Sql("""
                INSERT INTO GroupMembers (ExpensesGroupID, UserID, Status, JoinedAt, CreatedAt)
                SELECT ID, OwnerID, 2, CreatedAt, CreatedAt FROM ExpensesGroups
                UNION
                SELECT ID, GuestID, 2, CreatedAt, CreatedAt FROM ExpensesGroups;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GroupMembers");
        }
    }
}
