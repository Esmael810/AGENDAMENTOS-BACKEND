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
                    (entityType.ClrType == typeof(Scheduling) && (property.Name == "Start" || property.Name == "End")) ||
                    (entityType.ClrType == typeof(Availability) && property.Name == "Date");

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

        }
    }
}