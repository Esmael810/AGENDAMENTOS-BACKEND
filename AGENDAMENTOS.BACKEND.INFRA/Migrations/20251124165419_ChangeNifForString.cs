using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGENDAMENTOS.BACKEND.INFRA.Migrations
{
    /// <inheritdoc />
    public partial class ChangeNifForString : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Nif",
                table: "Collaborators",
                type: "text",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Nif",
                table: "Collaborators",
                type: "integer",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");
        }
    }
}
