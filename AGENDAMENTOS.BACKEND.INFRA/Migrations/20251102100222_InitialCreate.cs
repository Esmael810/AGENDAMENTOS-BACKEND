using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AGENDAMENTOS.BACKEND.INFRA.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    DailyBaseValue = table.Column<decimal>(type: "numeric", nullable: false),
                    DayBaseTime = table.Column<decimal>(type: "numeric", nullable: false),
                    NightlyBasePrice = table.Column<decimal>(type: "numeric", nullable: false),
                    HolidayBasePrice = table.Column<decimal>(type: "numeric", nullable: false),
                    BasePriceHolidayNight = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Islands",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Islands", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Municipalities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    IslandId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Municipalities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Municipalities_Islands_IslandId",
                        column: x => x.IslandId,
                        principalTable: "Islands",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Collaborators",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    Contact = table.Column<string>(type: "text", nullable: false),
                    CategoryId = table.Column<int>(type: "integer", nullable: false),
                    MunicipalityId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Collaborators", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Collaborators_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Collaborators_Municipalities_MunicipalityId",
                        column: x => x.MunicipalityId,
                        principalTable: "Municipalities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Holidays",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Year = table.Column<int>(type: "integer", nullable: false),
                    HolidayName = table.Column<string>(type: "text", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    MunicipalityId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Holidays", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Holidays_Municipalities_MunicipalityId",
                        column: x => x.MunicipalityId,
                        principalTable: "Municipalities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Availabilities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Date = table.Column<DateTime>(type: "date", nullable: false),
                    StartTime = table.Column<TimeSpan>(type: "interval", nullable: false),
                    EndTime = table.Column<TimeSpan>(type: "interval", nullable: false),
                    IsAvailability = table.Column<bool>(type: "boolean", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CollaboratorId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Availabilities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Availabilities_Collaborators_CollaboratorId",
                        column: x => x.CollaboratorId,
                        principalTable: "Collaborators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Schedulings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Start = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    End = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CalculatedValue = table.Column<decimal>(type: "numeric", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    CollaboratorId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Schedulings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Schedulings_Collaborators_CollaboratorId",
                        column: x => x.CollaboratorId,
                        principalTable: "Collaborators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SchedulingAvailabilities",
                columns: table => new
                {
                    SchedulingId = table.Column<int>(type: "integer", nullable: false),
                    AvailabilityId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SchedulingAvailabilities", x => new { x.SchedulingId, x.AvailabilityId });
                    table.ForeignKey(
                        name: "FK_SchedulingAvailabilities_Availabilities_AvailabilityId",
                        column: x => x.AvailabilityId,
                        principalTable: "Availabilities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SchedulingAvailabilities_Schedulings_SchedulingId",
                        column: x => x.SchedulingId,
                        principalTable: "Schedulings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "BasePriceHolidayNight", "DailyBaseValue", "DayBaseTime", "HolidayBasePrice", "Name", "NightlyBasePrice" },
                values: new object[,]
                {
                    { 1, 2.20m, 393.36m, 0.15m, 2.0m, "Enfermeiro Sénoir Instrutor", 0.20m },
                    { 2, 2.20m, 367.13m, 0.15m, 2.0m, "Enfermeiro Pleno", 0.20m },
                    { 3, 2.20m, 335.66m, 0.15m, 2.0m, "Enfermeiro Júnior", 0.20m },
                    { 4, 2.20m, 262.24m, 0.15m, 2.0m, "Bombeiro/Resgatista Instrutor", 0.20m },
                    { 5, 2.20m, 236.01m, 0.15m, 2.0m, "Bombeiro/Resgatista Operacional", 0.20m },
                    { 6, 2.20m, 209.79m, 0.15m, 2.0m, "Operador CCM HELSAParamedicPro", 0.20m },
                    { 7, 2.20m, 419.58m, 0.15m, 2.0m, "Regulação Médica Geral", 0.20m },
                    { 8, 2.20m, 472.03m, 0.15m, 2.0m, "Regulação Médica Especialidade", 0.20m }
                });

            migrationBuilder.InsertData(
                table: "Holidays",
                columns: new[] { "Id", "Date", "HolidayName", "MunicipalityId", "Type", "Year" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 3, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Terça-Feira de Carnaval", null, 1, 2025 },
                    { 2, new DateTime(2025, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Quarta Feira de Cinzas", null, 1, 2025 },
                    { 3, new DateTime(2025, 4, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sexta Feira Santa", null, 1, 2025 },
                    { 4, new DateTime(2025, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Domingo de pascoa", null, 1, 2025 },
                    { 5, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ano Novo", null, 1, 2025 },
                    { 6, new DateTime(2025, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia da Democracia e da Liberdade", null, 1, 2025 },
                    { 7, new DateTime(2025, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dias dos Heróis Nacionais", null, 1, 2025 },
                    { 8, new DateTime(2025, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia dos Trabalhadores", null, 1, 2025 },
                    { 9, new DateTime(2025, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia Mundial da Criança", null, 1, 2025 },
                    { 10, new DateTime(2025, 7, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia da Independência de Cabo Verde", null, 1, 2025 },
                    { 11, new DateTime(2025, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia da Padroira Nacional/ Assunção de Nossa Senhora", null, 1, 2025 },
                    { 12, new DateTime(2025, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia de Todos os Santos", null, 1, 2025 },
                    { 13, new DateTime(2025, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natal", null, 1, 2025 },
                    { 37, new DateTime(2026, 2, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Terça-Feira de Carnaval", null, 1, 2026 },
                    { 38, new DateTime(2026, 2, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Quarta Feira de Cinzas", null, 1, 2026 },
                    { 39, new DateTime(2026, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sexta Feira Santa", null, 1, 2026 },
                    { 40, new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Domingo de pascoa", null, 1, 2026 },
                    { 41, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ano Novo", null, 1, 2026 },
                    { 42, new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia da Democracia e da Liberdade", null, 1, 2026 },
                    { 43, new DateTime(2026, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dias dos Heróis Nacionais", null, 1, 2026 },
                    { 44, new DateTime(2026, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia dos Trabalhadores", null, 1, 2026 },
                    { 45, new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia Mundial da Criança", null, 1, 2026 },
                    { 46, new DateTime(2026, 7, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia da Independência de Cabo Verde", null, 1, 2026 },
                    { 47, new DateTime(2026, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia da Padroira Nacional/ Assunção de Nossa Senhora", null, 1, 2026 },
                    { 48, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia de Todos os Santos", null, 1, 2026 },
                    { 49, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natal", null, 1, 2026 },
                    { 73, new DateTime(2027, 2, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Terça-Feira de Carnaval", null, 1, 2027 },
                    { 74, new DateTime(2027, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Quarta Feira de Cinzas", null, 1, 2027 },
                    { 75, new DateTime(2027, 3, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sexta Feira Santa", null, 1, 2027 },
                    { 76, new DateTime(2027, 3, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Domingo de pascoa", null, 1, 2027 },
                    { 77, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ano Novo", null, 1, 2027 },
                    { 78, new DateTime(2027, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia da Democracia e da Liberdade", null, 1, 2027 },
                    { 79, new DateTime(2027, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dias dos Heróis Nacionais", null, 1, 2027 },
                    { 80, new DateTime(2027, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia dos Trabalhadores", null, 1, 2027 },
                    { 81, new DateTime(2027, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia Mundial da Criança", null, 1, 2027 },
                    { 82, new DateTime(2027, 7, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia da Independência de Cabo Verde", null, 1, 2027 },
                    { 83, new DateTime(2027, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia da Padroira Nacional/ Assunção de Nossa Senhora", null, 1, 2027 },
                    { 84, new DateTime(2027, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia de Todos os Santos", null, 1, 2027 },
                    { 85, new DateTime(2027, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natal", null, 1, 2027 }
                });

            migrationBuilder.InsertData(
                table: "Islands",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Santo Antão" },
                    { 2, "São Vicente" },
                    { 3, "São Nicolau" },
                    { 4, "Sal" },
                    { 5, "Boavista" },
                    { 6, "Maio" },
                    { 7, "Santiago" },
                    { 8, "Fogo" },
                    { 9, "Brava" }
                });

            migrationBuilder.InsertData(
                table: "Municipalities",
                columns: new[] { "Id", "IslandId", "Name" },
                values: new object[,]
                {
                    { 1, 1, "Porto Novo" },
                    { 2, 1, "Ribeira Grande" },
                    { 3, 1, "Paúl" },
                    { 4, 2, "São Vicente" },
                    { 5, 3, "Ribeira Brava" },
                    { 6, 3, "Tarrafal de São Nicolau" },
                    { 7, 4, "Sal" },
                    { 8, 5, "Boa Vista" },
                    { 9, 6, "Maio" },
                    { 10, 7, "Praia" },
                    { 11, 7, "Santa Cruz" },
                    { 12, 7, "São Domingos" },
                    { 13, 7, "São Salvador do Mundo" },
                    { 14, 7, "Calheta São Miguel" },
                    { 15, 7, "Santa Catarina de Santiago" },
                    { 16, 7, "São Lourenço dos Órgãos" },
                    { 17, 7, "Ribeira Grande de Santiago" },
                    { 18, 7, "Tarrafal de Santiago" },
                    { 19, 8, "Mosteiros" },
                    { 20, 8, "São Filipe do Fogo" },
                    { 21, 8, "Santa Catarina do Fogo" },
                    { 22, 9, "Brava" }
                });

            migrationBuilder.InsertData(
                table: "Holidays",
                columns: new[] { "Id", "Date", "HolidayName", "MunicipalityId", "Type", "Year" },
                values: new object[,]
                {
                    { 14, new DateTime(2025, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia da ilha de Santo Antão", 1, 2, 2025 },
                    { 15, new DateTime(2025, 5, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do Município de Ribeira Grande", 2, 2, 2025 },
                    { 16, new DateTime(2025, 6, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município de Paúl(e do padroeiro Santo António)", 3, 2, 2025 },
                    { 17, new DateTime(2025, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município de Porto Novo", 1, 2, 2025 },
                    { 18, new DateTime(2025, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município de São Vicente(e do padroeiro São Vicente)", 4, 2, 2025 },
                    { 19, new DateTime(2025, 8, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município do Tarrafal de São Nicolau", 6, 2, 2025 },
                    { 20, new DateTime(2025, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município da Rebeira Brava(e do padroeiro São Nicolau)", 5, 2, 2025 },
                    { 21, new DateTime(2025, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do Município (e da padroeira Nossa Senhora das Dores)", 7, 2, 2025 },
                    { 22, new DateTime(2025, 7, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do Município (e da padroeira Santa Isabel)", 8, 2, 2025 },
                    { 23, new DateTime(2025, 9, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do municipio do Maio", 9, 2, 2025 },
                    { 24, new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do municipio de Tarrafal de Santiago(e do Santo padroeiro Santo Amaro)", 18, 2, 2025 },
                    { 25, new DateTime(2025, 1, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do muicipio da Ribeira Grande de Santiago", 17, 2, 2025 },
                    { 26, new DateTime(2025, 3, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do Municipio de São Domingos", 12, 2, 2025 },
                    { 27, new DateTime(2025, 5, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do Município de São Lourenço dos Órgãos", 16, 2, 2025 },
                    { 28, new DateTime(2025, 5, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município da praia", 10, 2, 2025 },
                    { 29, new DateTime(2025, 7, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município de São Salvador do Mundo", 13, 2, 2025 },
                    { 30, new DateTime(2025, 7, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município de Santa Cruz", 11, 2, 2025 },
                    { 31, new DateTime(2025, 9, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município de São Miguel", 14, 2, 2025 },
                    { 32, new DateTime(2025, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município de Santa Catarina de Santiago", 15, 2, 2025 },
                    { 33, new DateTime(2025, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município de São Felipe(e do padroeiro São Felipe),", 20, 2, 2025 },
                    { 34, new DateTime(2025, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município dos Mosteiros", 19, 2, 2025 },
                    { 35, new DateTime(2025, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município de Santa Catarina do Fogo(e da padroeira de Santa Catarina),", 21, 2, 2025 },
                    { 36, new DateTime(2025, 6, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "dia do município da Brava", 22, 2, 2025 },
                    { 50, new DateTime(2026, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia da ilha de Santo Antão", 1, 2, 2026 },
                    { 51, new DateTime(2026, 5, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do Município de Ribeira Grande", 2, 2, 2026 },
                    { 52, new DateTime(2026, 6, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município de Paúl(e do padroeiro Santo António)", 3, 2, 2026 },
                    { 53, new DateTime(2026, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município de Porto Novo", 1, 2, 2026 },
                    { 54, new DateTime(2026, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município de São Vicente(e do padroeiro São Vicente)", 4, 2, 2026 },
                    { 55, new DateTime(2026, 8, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município do Tarrafal de São Nicolau", 6, 2, 2026 },
                    { 56, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município da Rebeira Brava(e do padroeiro São Nicolau)", 5, 2, 2026 },
                    { 57, new DateTime(2026, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do Município (e da padroeira Nossa Senhora das Dores)", 7, 2, 2026 },
                    { 58, new DateTime(2026, 7, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do Município (e da padroeira Santa Isabel)", 8, 2, 2026 },
                    { 59, new DateTime(2026, 9, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do municipio do Maio", 9, 2, 2026 },
                    { 60, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do municipio de Tarrafal de Santiago(e do Santo padroeiro Santo Amaro)", 18, 2, 2026 },
                    { 61, new DateTime(2026, 1, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do muicipio da Ribeira Grande de Santiago", 17, 2, 2026 },
                    { 62, new DateTime(2026, 3, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do Municipio de São Domingos", 12, 2, 2026 },
                    { 63, new DateTime(2026, 5, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do Município de São Lourenço dos Órgãos", 16, 2, 2026 },
                    { 64, new DateTime(2026, 5, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município da praia", 10, 2, 2026 },
                    { 65, new DateTime(2026, 7, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município de São Salvador do Mundo", 13, 2, 2026 },
                    { 66, new DateTime(2026, 7, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município de Santa Cruz", 11, 2, 2026 },
                    { 67, new DateTime(2026, 9, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município de São Miguel", 14, 2, 2026 },
                    { 68, new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município de Santa Catarina de Santiago", 15, 2, 2026 },
                    { 69, new DateTime(2026, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município de São Felipe(e do padroeiro São Felipe),", 20, 2, 2026 },
                    { 70, new DateTime(2026, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município dos Mosteiros", 19, 2, 2026 },
                    { 71, new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município de Santa Catarina do Fogo(e da padroeira de Santa Catarina),", 21, 2, 2026 },
                    { 72, new DateTime(2026, 6, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "dia do município da Brava", 22, 2, 2026 },
                    { 86, new DateTime(2027, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia da ilha de Santo Antão", 1, 2, 2027 },
                    { 87, new DateTime(2027, 5, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do Município de Ribeira Grande", 2, 2, 2027 },
                    { 88, new DateTime(2027, 6, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município de Paúl(e do padroeiro Santo António)", 3, 2, 2027 },
                    { 89, new DateTime(2027, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município de Porto Novo", 1, 2, 2027 },
                    { 90, new DateTime(2027, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município de São Vicente(e do padroeiro São Vicente)", 4, 2, 2027 },
                    { 91, new DateTime(2027, 8, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município do Tarrafal de São Nicolau", 6, 2, 2027 },
                    { 92, new DateTime(2027, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município da Rebeira Brava(e do padroeiro São Nicolau)", 5, 2, 2027 },
                    { 93, new DateTime(2027, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do Município (e da padroeira Nossa Senhora das Dores)", 7, 2, 2027 },
                    { 94, new DateTime(2027, 7, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do Município (e da padroeira Santa Isabel)", 8, 2, 2027 },
                    { 95, new DateTime(2027, 9, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do municipio do Maio", 9, 2, 2027 },
                    { 96, new DateTime(2027, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do municipio de Tarrafal de Santiago(e do Santo padroeiro Santo Amaro)", 18, 2, 2027 },
                    { 97, new DateTime(2027, 1, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do muicipio da Ribeira Grande de Santiago", 17, 2, 2027 },
                    { 98, new DateTime(2027, 3, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do Municipio de São Domingos", 12, 2, 2027 },
                    { 99, new DateTime(2027, 5, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do Município de São Lourenço dos Órgãos", 16, 2, 2027 },
                    { 100, new DateTime(2027, 5, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município da praia", 10, 2, 2027 },
                    { 101, new DateTime(2027, 7, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município de São Salvador do Mundo", 13, 2, 2027 },
                    { 102, new DateTime(2027, 7, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município de Santa Cruz", 11, 2, 2027 },
                    { 103, new DateTime(2027, 9, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município de São Miguel", 14, 2, 2027 },
                    { 104, new DateTime(2027, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município de Santa Catarina de Santiago", 15, 2, 2027 },
                    { 105, new DateTime(2027, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município de São Felipe(e do padroeiro São Felipe),", 20, 2, 2027 },
                    { 106, new DateTime(2027, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município dos Mosteiros", 19, 2, 2027 },
                    { 107, new DateTime(2027, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dia do município de Santa Catarina do Fogo(e da padroeira de Santa Catarina),", 21, 2, 2027 },
                    { 108, new DateTime(2027, 6, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "dia do município da Brava", 22, 2, 2027 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Availabilities_CollaboratorId",
                table: "Availabilities",
                column: "CollaboratorId");

            migrationBuilder.CreateIndex(
                name: "IX_Collaborators_CategoryId",
                table: "Collaborators",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Collaborators_MunicipalityId",
                table: "Collaborators",
                column: "MunicipalityId");

            migrationBuilder.CreateIndex(
                name: "IX_Holidays_MunicipalityId",
                table: "Holidays",
                column: "MunicipalityId");

            migrationBuilder.CreateIndex(
                name: "IX_Municipalities_IslandId",
                table: "Municipalities",
                column: "IslandId");

            migrationBuilder.CreateIndex(
                name: "IX_SchedulingAvailabilities_AvailabilityId",
                table: "SchedulingAvailabilities",
                column: "AvailabilityId");

            migrationBuilder.CreateIndex(
                name: "IX_Schedulings_CollaboratorId",
                table: "Schedulings",
                column: "CollaboratorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Holidays");

            migrationBuilder.DropTable(
                name: "SchedulingAvailabilities");

            migrationBuilder.DropTable(
                name: "Availabilities");

            migrationBuilder.DropTable(
                name: "Schedulings");

            migrationBuilder.DropTable(
                name: "Collaborators");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Municipalities");

            migrationBuilder.DropTable(
                name: "Islands");
        }
    }
}
