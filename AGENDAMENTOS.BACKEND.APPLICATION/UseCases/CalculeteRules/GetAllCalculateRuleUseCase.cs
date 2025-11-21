using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.CalculateRules;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.CalculeteRules
{
    public class GetAllCalculateRuleUseCase
    {
        private readonly ICalculateRuleRepository _repository;

        public GetAllCalculateRuleUseCase(ICalculateRuleRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<CalculateRuleResponseDTO>> GetAllAsync()
        {
            var rules = await _repository.GetAllAsync();

            return rules.Select(rule => new CalculateRuleResponseDTO
            {
                Id = rule.Id,
                CategoryId = rule.CategoryId,
                DailyBaseValue = rule.DailyBaseValue,
                DayBaseTime = rule.DayBaseTime,
                NightlyBaseBonus = rule.NightlyBaseBonus,
                HolidayBaseBonus = rule.HolidayBaseBonus,
                BaseBonusHolidayNight = rule.BaseBonusHolidayNight,
                WeekendBaseBonus = rule.WeekendBaseBonus,
                ToleranceBaseBonus = rule.ToleranceBaseBonus
            }).ToList();
        }
    }
}