using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.CalculateRules;
using AGENDAMENTOS.BACKEND.DOMAIN.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGENDAMENTOS.BACKEND.INFRA.Configuration
{
    public class CalculateRuleConfiguration : IEntityTypeConfiguration<CalculateRule>
    {
        public void Configure(EntityTypeBuilder<CalculateRule> builder)
        {
            builder.Property(r => r.DailyBaseValue)
            .HasConversion(
            v => v.ToString(),
            v => MoneyParser.FromString(v))
            .HasColumnType("text");

            builder.Property(r => r.DayBaseTime)
            .HasConversion(v => v.ToString(), v => PercentParser.FromString(v))
            .HasColumnType("text");

            builder.Property(r => r.NightlyBasePrice)
            .HasConversion(v => v.ToString(), v => PercentParser.FromString(v))
            .HasColumnType("text");

            builder.Property(r => r.HolidayBasePrice)
            .HasConversion(v => v.ToString(), v => PercentParser.FromString(v))
            .HasColumnType("text");

            builder.Property(r => r.BasePriceHolidayNight)
            .HasConversion(v => v.ToString(), v => PercentParser.FromString(v))
            .HasColumnType("text");

        }
    }
}