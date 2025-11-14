using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGENDAMENTOS.BACKEND.INFRA.Migrations
{
    /// <inheritdoc />
    public partial class ConfigureSchedulingCascade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SchedulingAvailabilities_Schedulings_SchedulingId",
                table: "SchedulingAvailabilities");

            migrationBuilder.AddForeignKey(
                name: "FK_SchedulingAvailabilities_Schedulings_SchedulingId",
                table: "SchedulingAvailabilities",
                column: "SchedulingId",
                principalTable: "Schedulings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SchedulingAvailabilities_Schedulings_SchedulingId",
                table: "SchedulingAvailabilities");

            migrationBuilder.AddForeignKey(
                name: "FK_SchedulingAvailabilities_Schedulings_SchedulingId",
                table: "SchedulingAvailabilities",
                column: "SchedulingId",
                principalTable: "Schedulings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
