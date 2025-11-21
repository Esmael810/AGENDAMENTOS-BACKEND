using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.CalculateRules;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using AGENDAMENTOS.BACKEND.DOMAIN.ValueObjects;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.CalculeteRules
{
    public class UpdateCalculateRuleUseCase
    {
        private readonly ICalculateRuleRepository _repository;
        public UpdateCalculateRuleUseCase(ICalculateRuleRepository repository)
        {
            _repository = repository;
        }

        public async Task<CalculateRuleResponseDTO> UpdateAsync(UpdateCalculateRuleDTO updateCalculateRuleDTO)
        {
            var rule = await _repository.GetCalculateRuleByIdAsync(updateCalculateRuleDTO.Id);
            if (rule == null)
            {
                throw new DomainNotFoundException<CalculateRule>(updateCalculateRuleDTO.Id);
            }

            if (rule.CategoryId != updateCalculateRuleDTO.CategoryId)
            {
                var exitingRuleForNewCategory = await _repository.GetByCategoryIdAsync(updateCalculateRuleDTO.CategoryId);

                if (exitingRuleForNewCategory != null && exitingRuleForNewCategory.Id != rule.Id)
                {
                    throw new BussinessException($"Não é possivel. Uma regra de cálculo já existe para a Categoria {updateCalculateRuleDTO.CategoryId}.");
                }
            }
            rule.CategoryId = updateCalculateRuleDTO.CategoryId;
            rule.DailyBaseValue = new Money(updateCalculateRuleDTO.DailyBaseValue);
            rule.DayBaseTime = new Percent(updateCalculateRuleDTO.DayBaseTime);
            rule.NightlyBaseBonus = new Percent(updateCalculateRuleDTO.NightlyBaseBonus);
            rule.HolidayBaseBonus = new Percent(updateCalculateRuleDTO.HolidayBaseBonus);
            rule.BaseBonusHolidayNight = new Percent(updateCalculateRuleDTO.BaseBonusHolidayNight);
            rule.WeekendBaseBonus = new Percent(updateCalculateRuleDTO.WeekendBaseBonus);
            rule.ToleranceBaseBonus = new Percent(updateCalculateRuleDTO.ToleranceBaseBonus);

            await _repository.UpdateAsync(rule);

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