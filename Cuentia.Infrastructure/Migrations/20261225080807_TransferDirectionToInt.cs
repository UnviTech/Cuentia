using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cuentia.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class TransferDirectionToInt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // SQL Server no puede convertir "Incoming" en número: antes se cambia el texto por su valor
            migrationBuilder.Sql("UPDATE Transfers SET Direction = CASE Direction WHEN 'Incoming' THEN '1' WHEN 'Outgoing' THEN '2' END");

            migrationBuilder.AlterColumn<int>(
                name: "Direction",
                table: "Transfers",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Direction",
                table: "Transfers",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.Sql("UPDATE Transfers SET Direction = CASE Direction WHEN '1' THEN 'Incoming' WHEN '2' THEN 'Outgoing' END");
        }
    }
}
