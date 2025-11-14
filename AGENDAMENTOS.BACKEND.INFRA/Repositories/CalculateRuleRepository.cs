using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.CalculateRules;
using AGENDAMENTOS.BACKEND.INFRA.Database.Contexts;
using Microsoft.EntityFrameworkCore;

namespace AGENDAMENTOS.BACKEND.INFRA.Repositories
{
    public class CalculateRuleRepository : ICalculateRuleRepository
    {
        private readonly AgendamentoContext _context;

        public CalculateRuleRepository(AgendamentoContext context)
        {
            _context = context;
        }
        public async Task<CalculateRule?> GetByCategoryIdAsync(int categoryId)
        {
            return await _context.CalculateRules
            .FirstOrDefaultAsync(r => r.CategoryId == categoryId);
        }
    }
}