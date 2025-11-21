using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.ValueObjects;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.CalculeteRules
{
    public class UpdateCalculateRuleDTO
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public decimal DailyBaseValue { get; set; } 
        public decimal DayBaseTime { get; set; }
        public decimal NightlyBaseBonus { get; set; }
        public decimal HolidayBaseBonus { get; set; }
        public decimal BaseBonusHolidayNight { get; set; }
        public decimal WeekendBaseBonus { get; set; }
        public decimal ToleranceBaseBonus { get; set; }
    }
}