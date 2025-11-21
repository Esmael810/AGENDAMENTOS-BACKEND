using AGENDAMENTOS.BACKEND.DOMAIN.Availabilities;
using AGENDAMENTOS.BACKEND.DOMAIN.CalculateRules;
using AGENDAMENTOS.BACKEND.DOMAIN.Categories;
using AGENDAMENTOS.BACKEND.DOMAIN.Collaborators;
using AGENDAMENTOS.BACKEND.DOMAIN.Enums;
using AGENDAMENTOS.BACKEND.DOMAIN.HolidayCalculators;
using AGENDAMENTOS.BACKEND.DOMAIN.Holidays;
using AGENDAMENTOS.BACKEND.DOMAIN.Islands;
using AGENDAMENTOS.BACKEND.DOMAIN.Municipalities;

//using AGENDAMENTOS.BACKEND.DOMAIN.Description;
using AGENDAMENTOS.BACKEND.DOMAIN.Schedulings;
using AGENDAMENTOS.BACKEND.DOMAIN.TolerecePoints;
using AGENDAMENTOS.BACKEND.DOMAIN.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace AGENDAMENTOS.BACKEND.INFRA.Database.Contexts
{
    public class AgendamentoContext : DbContext
    {

        public AgendamentoContext(DbContextOptions<AgendamentoContext> options) : base(options)
        { }


        public DbSet<Collaborator> Collaborators { get; set; } = null!;
        //  public DbSet<Description> Descriptions { get; set; } = null!;
        public DbSet<Availability> Availabilities { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Scheduling> Schedulings { get; set; } = null!;
        public DbSet<SchedulingAvailability> SchedulingAvailabilities { get; set; }
        public DbSet<Holiday> Holidays { get; set; }
        public DbSet<Island> Islands { get; set; }
        public DbSet<Municipality> Municipalities { get; set; }
        public DbSet<CalculateRule> CalculateRules { get; set; }
        public DbSet<TolerancePoint> TolerancePoints { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties()
                    .Where(p => p.ClrType == typeof(DateTime) || p.ClrType == typeof(DateTime?)))
                {
                    bool shouldBeUnspecified =
                    (entityType.ClrType == typeof(AGENDAMENTOS.BACKEND.DOMAIN.Schedulings.Scheduling) && (property.Name == "Start" || property.Name == "End")) ||
                    (entityType.ClrType == typeof(AGENDAMENTOS.BACKEND.DOMAIN.Availabilities.Availability) && property.Name == "Date");

                    if (shouldBeUnspecified)
                    {

                        if (property.Name == "Date")
                        {
                            property.SetColumnType("date");
                        }
                        else
                        {
                            property.SetColumnType("timestamp without time zone");
                        }
                        property.SetValueConverter(new ValueConverter<DateTime, DateTime>(

                      v => DateTime.SpecifyKind(v, DateTimeKind.Unspecified),

                      v => DateTime.SpecifyKind(v, DateTimeKind.Unspecified)
                    ));

                        continue;
                    }
                    property.SetValueConverter(new ValueConverter<DateTime, DateTime>(
                        v => v.Kind == DateTimeKind.Utc ? v : DateTime.SpecifyKind(v, DateTimeKind.Utc),
                        v => DateTime.SpecifyKind(v, DateTimeKind.Utc)
                    ));
                }
            }
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AgendamentoContext).Assembly);

            //modelBuilder.Ignore<Money>();
            //modelBuilder.Ignore<Percent>();


            modelBuilder.Entity<Category>()
           .HasMany(c => c.Collaborators)
           .WithOne(c => c.Category)
           .HasForeignKey(c => c.CategoryId)
           .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Collaborator>()
           .HasMany(c => c.Availabilities)
           .WithOne(a => a.Collaborator)
           .HasForeignKey(a => a.CollaboratorId)
           .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<Collaborator>()
           .HasMany(c => c.Schedulings)
           .WithOne(s => s.Collaborator)
           .HasForeignKey(s => s.CollaboratorId)
           .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Collaborator>()
            .HasOne(c => c.Category)
            .WithMany(ca => ca.Collaborators)
            .HasForeignKey(c => c.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SchedulingAvailability>()
            .HasKey(sa => new { sa.SchedulingId, sa.AvailabilityId });


            modelBuilder.Entity<SchedulingAvailability>()
            .HasOne(sa => sa.Scheduling)
            .WithMany(s => s.SchedulingAvailabilities)
            .HasForeignKey(sa => sa.SchedulingId)
            .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<SchedulingAvailability>()
            .HasOne(sa => sa.Availability)
            .WithMany(a => a.SchedulingAvailabilities)
            .HasForeignKey(sa => sa.AvailabilityId)
            .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Scheduling>()
            .Property(s => s.Status)
            .HasConversion<string>();

            modelBuilder.Entity<Availability>()
            .Property(a => a.Status)
            .HasConversion<string>();


            modelBuilder.Entity<Availability>()
           .Property(a => a.Date)
           .HasColumnType("date");

            modelBuilder.Entity<Island>()
            .HasMany(i => i.Municipalities)
            .WithOne(m => m.Island)
            .HasForeignKey(m => m.IslandId);

            modelBuilder.Entity<Municipality>()
            .HasMany(m => m.Holidays)
            .WithOne(h => h.Municipality)
            .HasForeignKey(h => h.MunicipalityId)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Municipality>()
            .HasMany(m => m.Collaborators)
            .WithOne(c => c.Municipality)
            .HasForeignKey(c => c.MunicipalityId);

            modelBuilder.Entity<Category>()
            .HasOne(c => c.CalculateRule)
            .WithOne(r => r.Category)
            .HasForeignKey<CalculateRule>(r => r.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Holiday>()
            .Property(h => h.Date)
            .HasColumnType("timestamptz");

            modelBuilder.Entity<TolerancePoint>()
            .Property(t => t.Type)
            .HasConversion<string>();


            modelBuilder.Entity<Category>().HasData(

                new Category { Id = 1, Name = "Enfermeiro Sénior Instrutor" },
                new Category { Id = 2, Name = "Enfermeiro Pleno" },
                new Category { Id = 3, Name = "Enfermeiro Júnior" },
                new Category { Id = 4, Name = "Bombeiro/Resgatista Instrutor" },
                new Category { Id = 5, Name = "Bombeiro/Resgatista Operacional" },
                new Category { Id = 6, Name = "Operador CMM HelsaParamedicPro" },
                new Category { Id = 7, Name = "Regulação Médica Geral" },
                new Category { Id = 8, Name = "Regulação Médica Especialidade" }

            );

            modelBuilder.Entity<CalculateRule>().HasData(
                new CalculateRule
                {
                    Id = 1,
                    CategoryId = 1,
                    DailyBaseValue = new Money(393.36m),
                    DayBaseTime = new Percent(0m),
                    NightlyBaseBonus = new Percent(15m),
                    HolidayBaseBonus = new Percent(200m),
                    BaseBonusHolidayNight = new Percent(220m),
                    WeekendBaseBonus = new Percent(5m),
                    ToleranceBaseBonus = new Percent(10)
                },

                new CalculateRule
                {
                    Id = 2,
                    CategoryId = 2,
                    DailyBaseValue = new Money(367.13m),
                    DayBaseTime = new Percent(0m),
                    NightlyBaseBonus = new Percent(15m),
                    HolidayBaseBonus = new Percent(200m),
                    BaseBonusHolidayNight = new Percent(220m),
                    WeekendBaseBonus = new Percent(5m),
                    ToleranceBaseBonus = new Percent(10)

                },
                new CalculateRule
                {
                    Id = 3,
                    CategoryId = 3,
                    DailyBaseValue = new Money(335.66m),
                    DayBaseTime = new Percent(0m),
                    NightlyBaseBonus = new Percent(15m),
                    HolidayBaseBonus = new Percent(200m),
                    BaseBonusHolidayNight = new Percent(220m),
                    WeekendBaseBonus = new Percent(5m),
                    ToleranceBaseBonus = new Percent(10)
                },
                new CalculateRule
                {
                    Id = 4,
                    CategoryId = 4,
                    DailyBaseValue = new Money(262.24m),
                    DayBaseTime = new Percent(0m),
                    NightlyBaseBonus = new Percent(15m),
                    HolidayBaseBonus = new Percent(200m),
                    BaseBonusHolidayNight = new Percent(220m),
                    WeekendBaseBonus = new Percent(5m),
                    ToleranceBaseBonus = new Percent(10)
                },
                new CalculateRule
                {
                    Id = 5,
                    CategoryId = 5,
                    DailyBaseValue = new Money(236.01m),
                    DayBaseTime = new Percent(0m),
                    NightlyBaseBonus = new Percent(15m),
                    HolidayBaseBonus = new Percent(200m),
                    BaseBonusHolidayNight = new Percent(220m),
                    WeekendBaseBonus = new Percent(5m),
                    ToleranceBaseBonus = new Percent(10)
                },
                new CalculateRule
                {
                    Id = 6,
                    CategoryId = 6,
                    DailyBaseValue = new Money(209.79m),
                    DayBaseTime = new Percent(0m),
                    NightlyBaseBonus = new Percent(15m),
                    HolidayBaseBonus = new Percent(200m),
                    BaseBonusHolidayNight = new Percent(220m),
                    WeekendBaseBonus = new Percent(5m),
                    ToleranceBaseBonus = new Percent(10)
                },
                new CalculateRule
                {
                    Id = 7,
                    CategoryId = 7,
                    DailyBaseValue = new Money(419.58m),
                    DayBaseTime = new Percent(0m),
                    NightlyBaseBonus = new Percent(15m),
                    HolidayBaseBonus = new Percent(200m),
                    BaseBonusHolidayNight = new Percent(220m),
                    WeekendBaseBonus = new Percent(5m),
                    ToleranceBaseBonus = new Percent(10)
                },
                new CalculateRule
                {
                    Id = 8,
                    CategoryId = 8,
                    DailyBaseValue = new Money(472.03m),
                    DayBaseTime = new Percent(0m),
                    NightlyBaseBonus = new Percent(15m),
                    HolidayBaseBonus = new Percent(200m),
                    BaseBonusHolidayNight = new Percent(220m),
                    WeekendBaseBonus = new Percent(5m),
                    ToleranceBaseBonus = new Percent(10)
                }

            );

            modelBuilder.Entity<Island>().HasData(
                new Island { Id = 1, Name = "Santo Antão" },
                new Island { Id = 2, Name = "São Vicente" },
                new Island { Id = 3, Name = "São Nicolau" },
                new Island { Id = 4, Name = "Sal" },
                new Island { Id = 5, Name = "Boavista" },
                new Island { Id = 6, Name = "Maio" },
                new Island { Id = 7, Name = "Santiago" },
                new Island { Id = 8, Name = "Fogo" },
                new Island { Id = 9, Name = "Brava" }

            );

            modelBuilder.Entity<Municipality>().HasData(

                new Municipality { Id = 1, Name = "Porto Novo", IslandId = 1 },
                new Municipality { Id = 2, Name = "Ribeira Grande", IslandId = 1 },
                new Municipality { Id = 3, Name = "Paúl", IslandId = 1 },

                new Municipality { Id = 4, Name = "São Vicente", IslandId = 2 },

                new Municipality { Id = 5, Name = "Ribeira Brava", IslandId = 3 },
                new Municipality { Id = 6, Name = "Tarrafal de São Nicolau", IslandId = 3 },

                new Municipality { Id = 7, Name = "Sal", IslandId = 4 },

                new Municipality { Id = 8, Name = "Boa Vista", IslandId = 5 },

                new Municipality { Id = 9, Name = "Maio", IslandId = 6 },

                new Municipality { Id = 10, Name = "Praia", IslandId = 7 },
                new Municipality { Id = 11, Name = "Santa Cruz", IslandId = 7 },
                new Municipality { Id = 12, Name = "São Domingos", IslandId = 7 },
                new Municipality { Id = 13, Name = "São Salvador do Mundo", IslandId = 7 },
                new Municipality { Id = 14, Name = "Calheta São Miguel", IslandId = 7 },
                new Municipality { Id = 15, Name = "Santa Catarina de Santiago", IslandId = 7 },
                new Municipality { Id = 16, Name = "São Lourenço dos Órgãos", IslandId = 7 },
                new Municipality { Id = 17, Name = "Ribeira Grande de Santiago", IslandId = 7 },
                new Municipality { Id = 18, Name = "Tarrafal de Santiago", IslandId = 7 },

                new Municipality { Id = 19, Name = "Mosteiros", IslandId = 8 },
                new Municipality { Id = 20, Name = "São Filipe do Fogo", IslandId = 8 },
                new Municipality { Id = 21, Name = "Santa Catarina do Fogo", IslandId = 8 },

                new Municipality { Id = 22, Name = "Brava", IslandId = 9 }

            );
            int currentYear = DateTime.Now.Year;
            int holidayStartId = 1;

            for (int year = currentYear; year <= currentYear + 2; year++)
            {
                var holidaysForYear = HolidayCalculator.GenerateHolidaysForYear(year, ref holidayStartId);
                modelBuilder.Entity<Holiday>().HasData(holidaysForYear);
            }


            /*modelBuilder.Entity<Holiday>().HasData(

                new Holiday { Id = 1, Year = 2025, HolidayName = "Ano Novo", Date = new DateTime(2025, 1, 1), Type = HolidayType.Nacional },

                new Holiday { Id = 2, Year = 2025, HolidayName = "Dia da Democracia e da Liberdade", Date = new DateTime(2025, 1, 13), Type = HolidayType.Nacional },

                new Holiday { Id = 3, Year = 2025, HolidayName = "Dias dos Heróis Nacionais", Date = new DateTime(2025, 1, 20), Type = HolidayType.Nacional },

                new Holiday { Id = 4, Year = 2025, HolidayName = "Terça-Feira de Carnaval", Date = new DateTime(2025, 3, 4), Type = HolidayType.Nacional },

                new Holiday { Id = 5, Year = 2025, HolidayName = "Quarta Feira de Cinzas", Date = new DateTime(2025, 3, 5), Type = HolidayType.Nacional },

                new Holiday { Id = 6, Year = 2025, HolidayName = "Sexta Feira Santa", Date = new DateTime(2025, 4, 18), Type = HolidayType.Nacional },

                new Holiday { Id = 7, Year = 2025, HolidayName = "Domingo de pascoa", Date = new DateTime(2025, 4, 20), Type = HolidayType.Nacional },

                new Holiday { Id = 8, Year = 2025, HolidayName = "Dia dos Trabalhadores", Date = new DateTime(2025, 5, 1), Type = HolidayType.Nacional },

                new Holiday { Id = 9, Year = 2025, HolidayName = "Dia Mundial da Criança", Date = new DateTime(2025, 6, 1), Type = HolidayType.Nacional },

                new Holiday { Id = 10, Year = 2025, HolidayName = "Dia da Independência de Cabo Verde", Date = new DateTime(2025, 7, 1), Type = HolidayType.Nacional },

                new Holiday { Id = 11, Year = 2025, HolidayName = "Dia da Padroira Nacional/ Assunção de Nossa Senhora", Date = new DateTime(2025, 8, 15), Type = HolidayType.Nacional },

                new Holiday { Id = 12, Year = 2025, HolidayName = "Dia de Todos os Santos", Date = new DateTime(2025, 11, 1), Type = HolidayType.Nacional },

                new Holiday { Id = 13, Year = 2025, HolidayName = "Natal", Date = new DateTime(2025, 12, 25), Type = HolidayType.Nacional }
            );

            modelBuilder.Entity<Holiday>().HasData(
                new Holiday { Id = 14, Year = 2025, HolidayName = "Dia da ilha de Santo Antão", Date = new DateTime(2025, 1, 17), Type = HolidayType.Municipal, MunicipalityId = 1 },

                new Holiday { Id = 15, Year = 2025, HolidayName = "Dia do Município de Ribeira Grande", Date = new DateTime(2025, 5, 7), Type = HolidayType.Municipal, MunicipalityId = 2 },

                new Holiday { Id = 16, Year = 2025, HolidayName = "Dia do município de Paúl(e do padroeiro Santo António)", Date = new DateTime(2025, 6, 13), Type = HolidayType.Municipal, MunicipalityId = 3 },

                new Holiday { Id = 17, Year = 2025, HolidayName = "Dia do município de Porto Novo", Date = new DateTime(2025, 9, 2), Type = HolidayType.Municipal, MunicipalityId = 1 },

                new Holiday { Id = 18, Year = 2025, HolidayName = "Dia do município de São Vicente(e do padroeiro São Vicente)", Date = new DateTime(2025, 1, 22), Type = HolidayType.Municipal, MunicipalityId = 4 },

                new Holiday { Id = 19, Year = 2025, HolidayName = "Dia do município de do Tarrafal de São Nicolau", Date = new DateTime(2025, 8, 2), Type = HolidayType.Municipal, MunicipalityId = 6 },

                new Holiday { Id = 20, Year = 2025, HolidayName = "Dia do município da Rebeira Brava(e do padroeiro São Nicolau)", Date = new DateTime(2025, 12, 6), Type = HolidayType.Municipal, MunicipalityId = 5 },

                new Holiday { Id = 21, Year = 2025, HolidayName = "Dia do Município (e da padroeira Nossa Senhora das Dores)", Date = new DateTime(2025, 9, 15), Type = HolidayType.Municipal, MunicipalityId = 7 },

                new Holiday { Id = 22, Year = 2025, HolidayName = "Dia do Município (e da padroeira Santa Isabel)", Date = new DateTime(2025, 7, 4), Type = HolidayType.Municipal, MunicipalityId = 8 },

                new Holiday { Id = 23, Year = 2025, HolidayName = "Dia do municipio do Maio", Date = new DateTime(2025, 9, 8), Type = HolidayType.Municipal, MunicipalityId = 10 },

                new Holiday { Id = 24, Year = 2025, HolidayName = "Dia do municipio de Tarrafal de Santiago(e do Santo padroeiro Santo Amaro)", Date = new DateTime(2025, 1, 15), Type = HolidayType.Municipal, MunicipalityId = 19 },

                new Holiday { Id = 25, Year = 2025, HolidayName = "Dia do muicipio da Ribeira Grande de Santiago", Date = new DateTime(2025, 1, 31), Type = HolidayType.Municipal, MunicipalityId = 18 },

                new Holiday { Id = 26, Year = 2025, HolidayName = "Dia do Municipio de São Domingos", Date = new DateTime(2025, 3, 13), Type = HolidayType.Municipal, MunicipalityId = 13 },

                new Holiday { Id = 27, Year = 2025, HolidayName = "Dia do Município de São Lourenço dos Órgãos", Date = new DateTime(2025, 5, 9), Type = HolidayType.Municipal, MunicipalityId = 17 },

                new Holiday { Id = 28, Year = 2025, HolidayName = "Dia do município da praia", Date = new DateTime(2025, 5, 19), Type = HolidayType.Municipal, MunicipalityId = 11 },

                new Holiday { Id = 29, Year = 2025, HolidayName = "Dia do município de São Salvador do Mundo", Date = new DateTime(2025, 7, 19), Type = HolidayType.Municipal, MunicipalityId = 14 },

                new Holiday { Id = 30, Year = 2025, HolidayName = "Dia do município de Santa Cruz", Date = new DateTime(2025, 7, 29), Type = HolidayType.Municipal, MunicipalityId = 12 },

                new Holiday { Id = 31, Year = 2025, HolidayName = "Dia do município de São Miguel", Date = new DateTime(2025, 9, 29), Type = HolidayType.Municipal, MunicipalityId = 15 },

                new Holiday { Id = 32, Year = 2025, HolidayName = "Dia do município de Santa Catarina de Santiago", Date = new DateTime(2025, 11, 25), Type = HolidayType.Municipal, MunicipalityId = 16 },

                new Holiday { Id = 33, Year = 2025, HolidayName = "Dia do município de São Felipe(e do padroeiro  São Felipe),", Date = new DateTime(2025, 5, 1), Type = HolidayType.Municipal, MunicipalityId = 21 },

                new Holiday { Id = 34, Year = 2025, HolidayName = "Dia do município dos Mosteiros", Date = new DateTime(2025, 8, 15), Type = HolidayType.Municipal, MunicipalityId = 20 },

                new Holiday { Id = 35, Year = 2025, HolidayName = "Dia do município de Santa Catarina do Fogo(e da padroeira de Santa Catarina),", Date = new DateTime(2025, 11, 25), Type = HolidayType.Municipal, MunicipalityId = 22 },

                new Holiday { Id = 36, Year = 2025, HolidayName = "dia do município da Brava", Date = new DateTime(2025, 6, 24), Type = HolidayType.Municipal, MunicipalityId = 23 }

            );*/

        }
    }
}