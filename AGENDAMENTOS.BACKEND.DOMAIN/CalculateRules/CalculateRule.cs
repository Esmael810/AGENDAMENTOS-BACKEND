using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Categories;
using AGENDAMENTOS.BACKEND.DOMAIN.ValueObjects;

namespace AGENDAMENTOS.BACKEND.DOMAIN.CalculateRules
{
    public class CalculateRule
    {
        public int Id { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public Money DailyBaseValue { get; set; } = new Money(0);
        public Percent DayBaseTime { get; set; } = new Percent(0);
        public Percent NightlyBaseBonus { get; set; } = new Percent(0);
        public Percent HolidayBaseBonus { get; set; } = new Percent(0);
        public Percent BaseBonusHolidayNight { get; set; } = new Percent(0);
        public Percent WeekendBaseBonus { get; set; } = new Percent(0);
        public Percent ToleranceBaseBonus { get; set; } = new Percent(0);
    }
}