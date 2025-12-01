using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.Services.ResumTable;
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

        public async Task<CalculationDetailResponse> CalculateDetailAsync(Category category, decimal durationHours, DateTime start, DateTime end, int municipalityId, IEnumerable<ToleranceResponseDTO> activeTolerances)
        {
            var response = new CalculationDetailResponse();

            var rule = await _calculateRuleRepository.GetByCategoryIdAsync(category.Id);

            if (rule == null)
            {
                throw new BussinessException($"Regra de calculo não encontrada para a Categoria {category.Id}. Não é possivel calcular o valor.");
            }

            bool isHoliday = await _holidayRepository.ExistsAsync(start.Date, municipalityId);

            bool isWeekend = start.DayOfWeek == DayOfWeek.Saturday || start.DayOfWeek == DayOfWeek.Sunday;

            decimal nightHours = CalculateNightHours(start, end);
            decimal dayHours = durationHours - nightHours;

            response.BaseDurationHours = durationHours;
            response.NightHours = nightHours;

            decimal dayMultiplication = 1.0m;
            decimal nightMultiplication = 1.0m;
            decimal weekendBonus = isWeekend ? (rule.WeekendBaseBonus.Value / 100m) : 0.0m;
            decimal baseDailyValue = rule.DailyBaseValue.Value;

            decimal totatalFinalValue = 0.0m;

            if (isHoliday)
            {
                dayMultiplication = 1.0m + (rule.HolidayBaseBonus.Value / 100) + weekendBonus;
                nightMultiplication = 1.0m + (rule.BaseBonusHolidayNight.Value / 100) + weekendBonus;

                response.Sub_200_HolidayDay_CVE = dayHours * baseDailyValue * dayMultiplication;
                response.Sub_220_HolidayNight_CVE = nightHours * baseDailyValue * nightMultiplication;

                totatalFinalValue += response.Sub_200_HolidayDay_CVE + response.Sub_220_HolidayNight_CVE;
            }
            else
            {
                dayMultiplication = 1.0m + weekendBonus;
                nightMultiplication = 1.0m + (rule.NightlyBaseBonus.Value / 100m);

                response.Sub_15_Day_CVE = dayHours * baseDailyValue * nightMultiplication;

                totatalFinalValue += response.Sub_15_Day_CVE + response.Sub_20_Night_CVE;
            }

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

            response.FinalValue = Math.Round(totatalFinalValue, 2);
            response.Sub_15_Day_CVE = Math.Round(response.Sub_15_Day_CVE, 2);
            response.Sub_20_Night_CVE = Math.Round(response.Sub_200_HolidayDay_CVE, 2);
            response.Sub_220_HolidayNight_CVE = Math.Round(response.Sub_220_HolidayNight_CVE, 2);

            return response;
            
        
        }
    
        public async Task<decimal> CalculateAsync(Category category, decimal durationHours, DateTime start, DateTime end, int municipalityId, IEnumerable<ToleranceResponseDTO> activeTolerances)
        {
            var result = await CalculateDetailAsync(category, durationHours, start, end, municipalityId, activeTolerances);

            return result.FinalValue;
        
            
            /*var rule = await _calculateRuleRepository.GetByCategoryIdAsync(category.Id);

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


            return Math.Round(valueFinal, 2);*/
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