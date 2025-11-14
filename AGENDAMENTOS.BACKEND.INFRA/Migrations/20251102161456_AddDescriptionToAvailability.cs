using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGENDAMENTOS.BACKEND.INFRA.Migrations
{
    /// <inheritdoc />
    public partial class AddDescriptionToAvailability : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Availabilities",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "Availabilities");
        }
    }
}
