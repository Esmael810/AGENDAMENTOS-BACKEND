using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.CalculateRules;
using AGENDAMENTOS.BACKEND.DOMAIN.Categories;
using AGENDAMENTOS.BACKEND.DOMAIN.Holidays;
using Nager.Date;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Services
{
    public class ValueCalculatorService : IValueCalculatorService
    {
        private readonly IHolidayRepository _holidayRepository;
        private readonly ICalculateRuleRepository _calculateRuleRepository;
        
        public ValueCalculatorService(IHolidayRepository holidayRepository, ICalculateRuleRepository calculateRuleRepository)
        {
            _holidayRepository = holidayRepository;
            _calculateRuleRepository = calculateRuleRepository;
        }
        public async Task<decimal> CalculateAsync(Category category, decimal durationHours, DateTime start, DateTime end, int municipalityId)
        {

            bool isHoliday = await _holidayRepository.ExistsAsync(start.Date, municipalityId);
            bool isNight = IfIsNight(start, end);
            var rule = await _calculateRuleRepository.GetByCategoryIdAsync(category.Id);

            decimal baseValue = rule.DailyBaseValue.Value * durationHours;
            decimal valueFinal;

            if (isHoliday && isNight)
            {
                valueFinal = baseValue * (1 + (rule.BasePriceHolidayNight.Value /100m));
            }
            else if (isHoliday)
            {
                valueFinal = baseValue * (1 + (rule.HolidayBasePrice.Value /100m));
            }
            else if (isNight)
            {
                valueFinal = baseValue * (1 + (rule.NightlyBasePrice.Value /100m));
            }
            else
            {
                valueFinal = baseValue;
            }
            return Math.Round(valueFinal, 2);
        }

        private bool IfIsNight(DateTime start, DateTime end)
        {

            TimeSpan nightStart = new TimeSpan(18, 0, 0);
            TimeSpan nightEnd = new TimeSpan(6, 0, 0);

            if (start.Date == end.Date)
            {
                return (start.TimeOfDay >= nightStart) || (start.TimeOfDay < nightEnd) ||
                (end.TimeOfDay > nightStart) || (end.TimeOfDay <= nightEnd);
            }
            return true;
        }
    }
}