using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.TolerancePoints;
using AGENDAMENTOS.BACKEND.DOMAIN.CalculateRules;
using AGENDAMENTOS.BACKEND.DOMAIN.Categories;
using AGENDAMENTOS.BACKEND.DOMAIN.Constants;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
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
        public async Task<decimal> CalculateAsync(Category category, decimal durationHours, DateTime start, DateTime end, int municipalityId, IEnumerable<ToleranceResponseDTO> activeTolerances)
        {

            var rule = await _calculateRuleRepository.GetByCategoryIdAsync(category.Id);

            if (rule == null)
            {
                throw new BussinessException($"Regra de cálculo não encontrada para a Categoria: {category.Id}. Não é possível calcular o valor.");
            }

            bool isHoliday = await _holidayRepository.ExistsAsync(start.Date, municipalityId);

            bool isWeekend = start.DayOfWeek == DayOfWeek.Saturday || start.DayOfWeek == DayOfWeek.Sunday;

            //bool isNight = IfIsNight(start, end);
            decimal nightHours = CalculateNightHours(start, end);
            decimal dayHours = durationHours - nightHours;

            decimal dayMultiplication = 1.0m;
            decimal nightMultiplication;

            decimal weekendBonus = isWeekend ? (rule.WeekendBaseBonus.Value / 100m) : 0.0m;

            if (isHoliday)
            {
                dayMultiplication = 1.0m + (rule.HolidayBaseBonus.Value / 100m) + weekendBonus;

                nightMultiplication = 1.0m + (rule.BaseBonusHolidayNight.Value / 100m) + weekendBonus;
            }
            else
            {
                dayMultiplication = 1.0m + weekendBonus;

                nightMultiplication = 1.0m + (rule.NightlyBaseBonus.Value / 100m) + weekendBonus;
            }

            decimal baseDailyValue = rule.DailyBaseValue.Value;
            decimal dayValue = dayHours * baseDailyValue * dayMultiplication;
            decimal nightValue = nightHours * baseDailyValue * nightMultiplication;
            decimal valueFinal = dayValue + nightValue;

            decimal toleranceBonusHours = 0.0m;
            decimal toleranceBaseBonus = rule.ToleranceBaseBonus.Value / 100m;

            foreach (var tolerance in activeTolerances)
            {
                DateTime toleranceStart = tolerance.Date.Date.Add(tolerance.StartTime);
                DateTime toleranceEnd = tolerance.Date.Date.Add(tolerance.EndTime);

                if (tolerance.EndTime < tolerance.StartTime)
                {
                    toleranceEnd = toleranceEnd.AddDays(1);
                }

                DateTime intersectionStart = start > toleranceStart ? start : toleranceStart;
                DateTime intersectionEnd = end < toleranceEnd ? end : toleranceEnd;

                if (intersectionStart < intersectionEnd)
                {
                    TimeSpan intersectionDuration = intersectionEnd - intersectionStart;
                    toleranceBonusHours += (decimal)intersectionDuration.TotalHours;
                }

            }
            decimal toleranceBonusValue = toleranceBonusHours * baseDailyValue * toleranceBaseBonus;

            valueFinal += toleranceBonusValue;


            return Math.Round(valueFinal, 2);
        }

        private decimal CalculateNightHours(DateTime start, DateTime end)
        {
            DateTime nightStart = start.Date.AddHours(SchedulingConstants.NightShiftStartHour);

            DateTime nightEnd = start.Date.AddDays(1).AddHours(SchedulingConstants.NightShiftEndHour);

            DateTime intersectionStart = (start > nightStart) ? start : nightStart;
            DateTime intersectionEnd = (end < nightEnd) ? end : nightEnd;

            if (intersectionStart < intersectionEnd)
            {
                TimeSpan duration = intersectionEnd - intersectionStart;
                return (decimal)duration.TotalHours;
            }

            return 0.0m;
        }
    }
}