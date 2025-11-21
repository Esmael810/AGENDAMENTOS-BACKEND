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

        public async Task<IEnumerable<CalculateRule>> GetAllAsync()
        {
            return await _context.CalculateRules.ToListAsync();
        }

        public async Task<CalculateRule> AddAsync(CalculateRule calculateRule)
        {
            await _context.CalculateRules.AddAsync(calculateRule);
            await _context.SaveChangesAsync();
            return calculateRule;
        }

        public async Task UpdateAsync(CalculateRule calculateRule)
        {
            _context.CalculateRules.Update(calculateRule);
            await _context.SaveChangesAsync();
        }
        public async Task<CalculateRule?> GetCalculateRuleByIdAsync(int id)
        {
            return await _context.CalculateRules
            .FirstOrDefaultAsync(r => r.Id == id);
        }



    }
}