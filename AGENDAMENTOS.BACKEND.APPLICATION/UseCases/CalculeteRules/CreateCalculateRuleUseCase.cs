using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.CalculateRules;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using AGENDAMENTOS.BACKEND.DOMAIN.ValueObjects;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.CalculeteRules
{
    public class CreateCalculateRuleUseCase
    {
        private readonly ICalculateRuleRepository _repository;

        public CreateCalculateRuleUseCase(ICalculateRuleRepository repository)
        {
            _repository = repository;
        }

        public async Task<CalculateRuleResponseDTO> ExecuteAsync(CreateCalculeteRuleDTO createCalculeteRuleDTO)
        {
            var existingRule = await _repository.GetByCategoryIdAsync(createCalculeteRuleDTO.CategoryId);

            if (existingRule != null)
            {
                throw new BussinessException($"Regra de calculo para {createCalculeteRuleDTO.CategoryId} ja existe.");
            }
            var rule = new CalculateRule
            {
                CategoryId = createCalculeteRuleDTO.CategoryId,
                DailyBaseValue = new Money(createCalculeteRuleDTO.DailyBaseValue),
                DayBaseTime = new Percent(createCalculeteRuleDTO.DayBaseTime),
                NightlyBaseBonus = new Percent(createCalculeteRuleDTO.NightlyBaseBonus),
                HolidayBaseBonus = new Percent(createCalculeteRuleDTO.HolidayBaseBonus),
                BaseBonusHolidayNight = new Percent(createCalculeteRuleDTO.BaseBonusHolidayNight),
                WeekendBaseBonus = new Percent(createCalculeteRuleDTO.WeekendBaseBonus),
                ToleranceBaseBonus = new Percent(createCalculeteRuleDTO.ToleranceBaseBonus)
            };
            await _repository.AddAsync(rule);

            return new CalculateRuleResponseDTO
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

            };
        }
    }
}