using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.ToleracePoints;
using AGENDAMENTOS.BACKEND.DOMAIN.TolerecePoints;
using AGENDAMENTOS.BACKEND.INFRA.Database.Contexts;
using Microsoft.EntityFrameworkCore;

namespace AGENDAMENTOS.BACKEND.INFRA.Repositories
{
    public class TolerancePointRepository : ITolerancePointRepository
    {
        private readonly AgendamentoContext _context;

        public TolerancePointRepository(AgendamentoContext context)
        {
            _context = context;
        }

        public async Task AddAsync(TolerancePoint tolerancePoint)
        {
            _context.TolerancePoints.Add(tolerancePoint);
            await _context.SaveChangesAsync();
        }

        public async Task<TolerancePoint?> GetByIdAsync(int id)
        {
            return await _context.TolerancePoints.FindAsync(id);
        }

        public async Task UpdateAsync(TolerancePoint tolerancePoint)
        {
            _context.TolerancePoints.Update(tolerancePoint);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<TolerancePoint>> GetActivePeriodAsync(DateTime start, DateTime end, int? islandId = null, int? municipalityId = null)
        {
            var query = _context.TolerancePoints.Where(tp => tp.Date.Date >= start.Date && tp.Date.Date <= end.Date);


            /*if (municipalityId.HasValue)
            {
                query = query.Where(tp => tp.MunicipalityId == municipalityId.Value);
            }
            else if (islandId.HasValue)
            {
                query = query.Where(tp => tp.IslandId == islandId.Value);
            }*/
            query = query.Where(tp =>
            (tp.IslandId == null && tp.MunicipalityId == null) ||
            (municipalityId.HasValue && tp.MunicipalityId == municipalityId.Value) ||
            (islandId.HasValue && !municipalityId.HasValue && tp.IslandId == islandId.Value));


            return await query.ToListAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var toleracePoint = await _context.TolerancePoints.FindAsync(id);
            if (toleracePoint != null)
            {
                _context.TolerancePoints.Remove(toleracePoint);
                await _context.SaveChangesAsync();
            }

        }
    }
}