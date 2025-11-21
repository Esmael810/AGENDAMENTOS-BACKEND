using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGENDAMENTOS.BACKEND.INFRA.Migrations
{
    /// <inheritdoc />
    public partial class UpdateNameForBonusAndAddNewValues : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "NightlyBasePrice",
                table: "CalculateRules",
                newName: "WeekendBaseBonus");

            migrationBuilder.RenameColumn(
                name: "HolidayBasePrice",
                table: "CalculateRules",
                newName: "ToleranceBaseBonus");

            migrationBuilder.RenameColumn(
                name: "BasePriceHolidayNight",
                table: "CalculateRules",
                newName: "NightlyBaseBonus");

            migrationBuilder.AddColumn<string>(
                name: "BaseBonusHolidayNight",
                table: "CalculateRules",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "HolidayBaseBonus",
                table: "CalculateRules",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BaseBonusHolidayNight", "HolidayBaseBonus", "NightlyBaseBonus", "ToleranceBaseBonus", "WeekendBaseBonus" },
                values: new object[] { "220%", "200%", "15%", "10%", "5%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BaseBonusHolidayNight", "HolidayBaseBonus", "NightlyBaseBonus", "ToleranceBaseBonus", "WeekendBaseBonus" },
                values: new object[] { "220%", "200%", "15%", "10%", "5%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BaseBonusHolidayNight", "HolidayBaseBonus", "NightlyBaseBonus", "ToleranceBaseBonus", "WeekendBaseBonus" },
                values: new object[] { "220%", "200%", "15%", "10%", "5%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BaseBonusHolidayNight", "HolidayBaseBonus", "NightlyBaseBonus", "ToleranceBaseBonus", "WeekendBaseBonus" },
                values: new object[] { "220%", "200%", "15%", "10%", "5%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BaseBonusHolidayNight", "HolidayBaseBonus", "NightlyBaseBonus", "ToleranceBaseBonus", "WeekendBaseBonus" },
                values: new object[] { "220%", "200%", "15%", "10%", "5%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BaseBonusHolidayNight", "HolidayBaseBonus", "NightlyBaseBonus", "ToleranceBaseBonus", "WeekendBaseBonus" },
                values: new object[] { "220%", "200%", "15%", "10%", "5%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BaseBonusHolidayNight", "HolidayBaseBonus", "NightlyBaseBonus", "ToleranceBaseBonus", "WeekendBaseBonus" },
                values: new object[] { "220%", "200%", "15%", "10%", "5%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BaseBonusHolidayNight", "HolidayBaseBonus", "NightlyBaseBonus", "ToleranceBaseBonus", "WeekendBaseBonus" },
                values: new object[] { "220%", "200%", "15%", "10%", "5%" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BaseBonusHolidayNight",
                table: "CalculateRules");

            migrationBuilder.DropColumn(
                name: "HolidayBaseBonus",
                table: "CalculateRules");

            migrationBuilder.RenameColumn(
                name: "WeekendBaseBonus",
                table: "CalculateRules",
                newName: "NightlyBasePrice");

            migrationBuilder.RenameColumn(
                name: "ToleranceBaseBonus",
                table: "CalculateRules",
                newName: "HolidayBasePrice");

            migrationBuilder.RenameColumn(
                name: "NightlyBaseBonus",
                table: "CalculateRules",
                newName: "BasePriceHolidayNight");

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BasePriceHolidayNight", "HolidayBasePrice", "NightlyBasePrice" },
                values: new object[] { "220%", "200%", "15%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BasePriceHolidayNight", "HolidayBasePrice", "NightlyBasePrice" },
                values: new object[] { "220%", "200%", "15%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BasePriceHolidayNight", "HolidayBasePrice", "NightlyBasePrice" },
                values: new object[] { "220%", "200%", "15%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BasePriceHolidayNight", "HolidayBasePrice", "NightlyBasePrice" },
                values: new object[] { "220%", "200%", "15%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BasePriceHolidayNight", "HolidayBasePrice", "NightlyBasePrice" },
                values: new object[] { "220%", "200%", "15%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BasePriceHolidayNight", "HolidayBasePrice", "NightlyBasePrice" },
                values: new object[] { "220%", "200%", "15%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BasePriceHolidayNight", "HolidayBasePrice", "NightlyBasePrice" },
                values: new object[] { "220%", "200%", "15%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BasePriceHolidayNight", "HolidayBasePrice", "NightlyBasePrice" },
                values: new object[] { "220%", "200%", "15%" });
        }
    }
}
