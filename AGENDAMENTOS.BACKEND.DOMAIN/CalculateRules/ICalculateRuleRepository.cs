using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.DOMAIN.CalculateRules
{
    public interface ICalculateRuleRepository
    {
        Task<CalculateRule?> GetByCategoryIdAsync(int categoryId);

    }
}