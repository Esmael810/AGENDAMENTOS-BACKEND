using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.DOMAIN.CalculateRules
{
    public interface ICalculateRuleRepository
    {
        Task<CalculateRule> AddAsync(CalculateRule calculateRule);
        Task<IEnumerable<CalculateRule>> GetAllAsync();
        Task<CalculateRule?> GetCalculateRuleByIdAsync(int id);
        Task UpdateAsync(CalculateRule calculateRule);
        Task<CalculateRule?> GetByCategoryIdAsync(int categoryId);

    }
}