using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AGENDAMENTOS.BACKEND.INFRA.Migrations
{
    /// <inheritdoc />
    public partial class AddCalculateRuleTabe : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BasePriceHolidayNight",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "DailyBaseValue",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "DayBaseTime",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "HolidayBasePrice",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "NightlyBasePrice",
                table: "Categories");

            migrationBuilder.CreateTable(
                name: "CalculateRules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CategoryId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CalculateRules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CalculateRules_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "CalculateRules",
                columns: new[] { "Id", "CategoryId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 2 },
                    { 3, 3 },
                    { 4, 4 },
                    { 5, 5 },
                    { 6, 6 },
                    { 7, 7 },
                    { 8, 8 }
                });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Enfermeiro Sénior Instrutor");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 6,
                column: "Name",
                value: "Operador CMM HelsaParamedicPro");

            migrationBuilder.CreateIndex(
                name: "IX_CalculateRules_CategoryId",
                table: "CalculateRules",
                column: "CategoryId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CalculateRules");

            migrationBuilder.AddColumn<decimal>(
                name: "BasePriceHolidayNight",
                table: "Categories",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "DailyBaseValue",
                table: "Categories",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "DayBaseTime",
                table: "Categories",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "HolidayBasePrice",
                table: "Categories",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "NightlyBasePrice",
                table: "Categories",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BasePriceHolidayNight", "DailyBaseValue", "DayBaseTime", "HolidayBasePrice", "Name", "NightlyBasePrice" },
                values: new object[] { 2.20m, 393.36m, 0.15m, 2.0m, "Enfermeiro Sénoir Instrutor", 0.20m });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BasePriceHolidayNight", "DailyBaseValue", "DayBaseTime", "HolidayBasePrice", "NightlyBasePrice" },
                values: new object[] { 2.20m, 367.13m, 0.15m, 2.0m, 0.20m });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BasePriceHolidayNight", "DailyBaseValue", "DayBaseTime", "HolidayBasePrice", "NightlyBasePrice" },
                values: new object[] { 2.20m, 335.66m, 0.15m, 2.0m, 0.20m });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BasePriceHolidayNight", "DailyBaseValue", "DayBaseTime", "HolidayBasePrice", "NightlyBasePrice" },
                values: new object[] { 2.20m, 262.24m, 0.15m, 2.0m, 0.20m });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BasePriceHolidayNight", "DailyBaseValue", "DayBaseTime", "HolidayBasePrice", "NightlyBasePrice" },
                values: new object[] { 2.20m, 236.01m, 0.15m, 2.0m, 0.20m });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BasePriceHolidayNight", "DailyBaseValue", "DayBaseTime", "HolidayBasePrice", "Name", "NightlyBasePrice" },
                values: new object[] { 2.20m, 209.79m, 0.15m, 2.0m, "Operador CCM HELSAParamedicPro", 0.20m });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BasePriceHolidayNight", "DailyBaseValue", "DayBaseTime", "HolidayBasePrice", "NightlyBasePrice" },
                values: new object[] { 2.20m, 419.58m, 0.15m, 2.0m, 0.20m });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BasePriceHolidayNight", "DailyBaseValue", "DayBaseTime", "HolidayBasePrice", "NightlyBasePrice" },
                values: new object[] { 2.20m, 472.03m, 0.15m, 2.0m, 0.20m });
        }
    }
}
