using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Enums;
using AGENDAMENTOS.BACKEND.DOMAIN.Schedulings;
using AGENDAMENTOS.BACKEND.INFRA.Database.Contexts;
using Microsoft.EntityFrameworkCore;

namespace AGENDAMENTOS.BACKEND.INFRA.Repositories
{
    public class SchedulingRepositry : ISchedulingRepository
    {
        private readonly AgendamentoContext _context;
        public SchedulingRepositry(AgendamentoContext context)
        {
            _context = context;
        }

        public async Task<Scheduling> AddAsync(Scheduling scheduling)
        {
            await _context.Schedulings.AddAsync(scheduling);
            await _context.SaveChangesAsync();
            return scheduling;
        }
        public async Task<Scheduling?> GetByIdAsync(int id)
        {
            return await _context.Schedulings
            .Include(s => s.Collaborator)
            .ThenInclude(c => c.Category)
            .Include(s => s.SchedulingAvailabilities)
            .ThenInclude(sa => sa.Availability)
            .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<IEnumerable<Scheduling>> GetByCollaborator(int collaboratorId)
        {
            return await _context.Schedulings.Where(s => s.CollaboratorId == collaboratorId).ToListAsync();
        }

        public async Task<IEnumerable<Scheduling>> GetAllAsync()
        {
            return await _context.Schedulings
            .Include(s => s.Collaborator)
            .ThenInclude(c => c.Category)
            .Include(s => s.SchedulingAvailabilities)
            .ThenInclude(sa => sa.Availability)
            .ToListAsync();
        }
        
        public async Task UpdateAsync(Scheduling scheduling)
        {
            _context.Schedulings.Update(scheduling);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var scheduling = await _context.Schedulings.FindAsync(id);
            if (scheduling != null)
            {
                _context.Schedulings.Remove(scheduling);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(Expression<Func<Scheduling, bool>> predicate)
        {
            return await _context.Schedulings.AnyAsync(predicate);
        }

        public async Task<IEnumerable<Scheduling>> GetCompletedByCollaboratorIdAsync(int collaboratorId)
        {
            return await _context.Schedulings
            .Where(s => s.CollaboratorId == collaboratorId && s.Status == SchedulingsStatus.CONFIRMADO)
            .ToListAsync();
        }

    }
}