using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGENDAMENTOS.BACKEND.INFRA.Migrations
{
    /// <inheritdoc />
    public partial class PercentTypeInSchedulins : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Holiday200DayTimeValue",
                table: "Schedulings",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Holiday220NightValue",
                table: "Schedulings",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Sub15DayValue",
                table: "Schedulings",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Sub20NightValue",
                table: "Schedulings",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Holiday200DayTimeValue",
                table: "Schedulings");

            migrationBuilder.DropColumn(
                name: "Holiday220NightValue",
                table: "Schedulings");

            migrationBuilder.DropColumn(
                name: "Sub15DayValue",
                table: "Schedulings");

            migrationBuilder.DropColumn(
                name: "Sub20NightValue",
                table: "Schedulings");
        }
    }
}
