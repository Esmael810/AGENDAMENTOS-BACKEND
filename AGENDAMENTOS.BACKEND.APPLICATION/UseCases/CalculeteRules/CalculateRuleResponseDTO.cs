using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.ValueObjects;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.CalculeteRules
{
    public class CalculateRuleResponseDTO
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public Money DailyBaseValue { get; set; } = new Money(0);
        public Percent DayBaseTime { get; set; } = new Percent(0);
        public Percent NightlyBaseBonus { get; set; } = new Percent(0);
        public Percent HolidayBaseBonus { get; set; } = new Percent(0);
        public Percent BaseBonusHolidayNight { get; set; } = new Percent(0);
        public Percent WeekendBaseBonus { get; set; } = new Percent(0);
        public Percent ToleranceBaseBonus { get; set; } = new Percent(0);
    }
}