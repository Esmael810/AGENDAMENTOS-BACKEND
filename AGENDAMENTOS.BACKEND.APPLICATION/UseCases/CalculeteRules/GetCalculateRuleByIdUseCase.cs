using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Cache;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.CalculateRules;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.CalculeteRules
{
    public class GetCalculateRuleByIdUseCase
    {
        private readonly ICalculateRuleRepository _repository;
        public GetCalculateRuleByIdUseCase(ICalculateRuleRepository repository)
        {
            _repository = repository;
        }

        public async Task<CalculateRuleResponseDTO> GetByIdAsync(int id)
        {
            var rule = await _repository.GetCalculateRuleByIdAsync(id);
            if (rule == null)
            {
                throw new DomainNotFoundException<CalculateRule>(id);
            }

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