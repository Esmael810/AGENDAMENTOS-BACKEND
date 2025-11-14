using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGENDAMENTOS.BACKEND.INFRA.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCalculateRuleTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DayBaseTime", "NightlyBasePrice" },
                values: new object[] { "0%", "15%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DayBaseTime", "NightlyBasePrice" },
                values: new object[] { "0%", "15%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DayBaseTime", "NightlyBasePrice" },
                values: new object[] { "0%", "15%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DayBaseTime", "NightlyBasePrice" },
                values: new object[] { "0%", "15%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "DayBaseTime", "NightlyBasePrice" },
                values: new object[] { "0%", "15%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "DayBaseTime", "NightlyBasePrice" },
                values: new object[] { "0%", "15%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "DayBaseTime", "NightlyBasePrice" },
                values: new object[] { "0%", "15%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "DayBaseTime", "NightlyBasePrice" },
                values: new object[] { "0%", "15%" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DayBaseTime", "NightlyBasePrice" },
                values: new object[] { "15%", "20%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DayBaseTime", "NightlyBasePrice" },
                values: new object[] { "15%", "20%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DayBaseTime", "NightlyBasePrice" },
                values: new object[] { "15%", "20%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DayBaseTime", "NightlyBasePrice" },
                values: new object[] { "15%", "20%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "DayBaseTime", "NightlyBasePrice" },
                values: new object[] { "15%", "20%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "DayBaseTime", "NightlyBasePrice" },
                values: new object[] { "15%", "20%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "DayBaseTime", "NightlyBasePrice" },
                values: new object[] { "15%", "20%" });

            migrationBuilder.UpdateData(
                table: "CalculateRules",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "DayBaseTime", "NightlyBasePrice" },
                values: new object[] { "15%", "20%" });
        }
    }
}
