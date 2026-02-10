using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Availabilities;
using AGENDAMENTOS.BACKEND.DOMAIN.Enums;
using AGENDAMENTOS.BACKEND.INFRA.Database.Contexts;
using Microsoft.EntityFrameworkCore;

namespace AGENDAMENTOS.BACKEND.INFRA.Repositories
{
    public class AvailabilityRepository : IAvailabilityRepository
    {
        private readonly AgendamentoContext _context;

        public AvailabilityRepository(AgendamentoContext context)
        {
            _context = context;
        }

        public async Task<Availability> AddAsync(Availability availability)
        {
            _context.Availabilities.Add(availability);
            await _context.SaveChangesAsync();
            return availability;
        }
        public async Task<IEnumerable<Availability>> GetByCollaboratorAsync(int collaboratorId)
        {
            return await _context.Availabilities
            // .Include(a => a.Schedulings)
            .Where(a => a.CollaboratorId == collaboratorId && a.IsAvailability == true)
            .ToListAsync();
        }

        public async Task<IEnumerable<Availability>> GetBySchedulingIdAsync(int schedulingId)
        {
            return await _context.SchedulingAvailabilities
            .Where(sa => sa.SchedulingId == schedulingId)
            .Select(sa => sa.Availability)
            .ToListAsync();
        }

        public async Task<Availability?> GetByIdAsync(int id)
        {
            return await _context.Availabilities
            .Include(a => a.SchedulingAvailabilities)
            .ThenInclude(sa => sa.Scheduling)
            .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task UpdateAsync(int id, Availability updatedAvailability)
        {

            var existingCollaborator = await _context.Availabilities.FindAsync(id);

            if (existingCollaborator == null)
            {
                throw new Exception("Disponibilidade não encontrado.");
            }

            existingCollaborator.StartTime = updatedAvailability.StartTime;
            existingCollaborator.EndTime = updatedAvailability.EndTime;
            await _context.SaveChangesAsync();
        }

        public async Task UpdateBaseAsync(IEnumerable<Availability> availabilities)
        {
            _context.Availabilities.UpdateRange(availabilities);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var availability = await _context.Availabilities.FindAsync(id);
            if (availability != null)
            {
                _context.Availabilities.Remove(availability);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Availability>> GetByCollaboratorAndDateAsync(int collaboratorId, DateTime date)
        {
            return await _context.Availabilities
            .Where(a => a.CollaboratorId == collaboratorId && a.Date.Date == date.Date)
            .ToListAsync();
        }

        public async Task<IEnumerable<Availability>> GetByCategoryAndDateAsync(int categoryId, DateTime date)
        {
            return await _context.Availabilities
            .Include(a => a.Collaborator)
            .Where(a => a.Collaborator.CategoryId == categoryId && a.Date == date.Date)
            .ToListAsync();
        }

        public async Task<int> CountPedingAvailabilityByCollaborator(int collaboratorId)
        {
            return await _context.Availabilities
            .Where(a => a.CollaboratorId == collaboratorId && a.Status == AvailabilityStatus.PENDENTE)
            .CountAsync();
        }

        public async Task<IEnumerable<Availability>> GetPedingAvailabilityByCollaborator(int collaboratorId)
        {
            return await _context.Availabilities
            .Where(a => a.CollaboratorId == collaboratorId && a.Status == AvailabilityStatus.PENDENTE)
            .ToListAsync();
        }

        public async Task<IEnumerable<Availability>> GetConfirmedByCollaboratorAsync(int collaboratorId)
        {
            return await _context.Availabilities
                .Where(a => a.CollaboratorId == collaboratorId && a.Status == AvailabilityStatus.CONFIRMADO)
                .ToListAsync();
        }

       public async Task<IEnumerable<Availability>> GetAllAsync()
        {
            return await _context.Availabilities
            .Include(a => a.Collaborator)
            .OrderBy(a => a.Date)
            .ThenBy(a => a.StartTime)
            .ToListAsync();
        }



        /*
               public async Task CancelAsync(int id)
               {
                   var availability = await _context.Availabilities.FindAsync(id);
                   if (availability != null)
                   {
                       availability.Status = false;
                       _context.Availabilities.Update(availability);
                       await _context.SaveChangesAsync();
                   }
               }*/
    }
}