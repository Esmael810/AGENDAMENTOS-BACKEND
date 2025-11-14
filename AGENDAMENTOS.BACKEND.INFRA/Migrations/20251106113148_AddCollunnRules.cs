using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGENDAMENTOS.BACKEND.INFRA.Migrations
{
    /// <inheritdoc />
    public partial class AddCollunnRules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BasePriceHolidayNight",
                table: "CalculateRules",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DailyBaseValue",
                table: "CalculateRules",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DayBaseTime",
                table: "CalculateRules",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "HolidayBasePrice",
                table: "CalculateRules",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NightlyBasePrice",
                table: "CalculateRules",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BasePriceHolidayNight", "DailyBaseValue", "DayBaseTime", "HolidayBasePrice", "NightlyBasePrice" },
                values: new object[] { "220%", "393.36 CVE", "15%", "200%", "20%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BasePriceHolidayNight", "DailyBaseValue", "DayBaseTime", "HolidayBasePrice", "NightlyBasePrice" },
                values: new object[] { "220%", "367.13 CVE", "15%", "200%", "20%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BasePriceHolidayNight", "DailyBaseValue", "DayBaseTime", "HolidayBasePrice", "NightlyBasePrice" },
                values: new object[] { "220%", "335.66 CVE", "15%", "200%", "20%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BasePriceHolidayNight", "DailyBaseValue", "DayBaseTime", "HolidayBasePrice", "NightlyBasePrice" },
                values: new object[] { "220%", "262.24 CVE", "15%", "200%", "20%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BasePriceHolidayNight", "DailyBaseValue", "DayBaseTime", "HolidayBasePrice", "NightlyBasePrice" },
                values: new object[] { "220%", "236.01 CVE", "15%", "200%", "20%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BasePriceHolidayNight", "DailyBaseValue", "DayBaseTime", "HolidayBasePrice", "NightlyBasePrice" },
                values: new object[] { "220%", "209.79 CVE", "15%", "200%", "20%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BasePriceHolidayNight", "DailyBaseValue", "DayBaseTime", "HolidayBasePrice", "NightlyBasePrice" },
                values: new object[] { "220%", "419.58 CVE", "15%", "200%", "20%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BasePriceHolidayNight", "DailyBaseValue", "DayBaseTime", "HolidayBasePrice", "NightlyBasePrice" },
                values: new object[] { "220%", "472.03 CVE", "15%", "200%", "20%" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BasePriceHolidayNight",
                table: "CalculateRules");

            migrationBuilder.DropColumn(
                name: "DailyBaseValue",
                table: "CalculateRules");

            migrationBuilder.DropColumn(
                name: "DayBaseTime",
                table: "CalculateRules");

            migrationBuilder.DropColumn(
                name: "HolidayBasePrice",
                table: "CalculateRules");

            migrationBuilder.DropColumn(
                name: "NightlyBasePrice",
                table: "CalculateRules");
        }
    }
}
