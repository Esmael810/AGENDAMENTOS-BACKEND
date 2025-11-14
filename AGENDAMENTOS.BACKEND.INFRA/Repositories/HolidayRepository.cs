using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Enums;
using AGENDAMENTOS.BACKEND.DOMAIN.Holidays;
using AGENDAMENTOS.BACKEND.INFRA.Database.Contexts;
using Microsoft.EntityFrameworkCore;

namespace AGENDAMENTOS.BACKEND.INFRA.Repositories
{
    public class HolidayRepository : IHolidayRepository
    {
        private readonly AgendamentoContext _context;

        public HolidayRepository(AgendamentoContext context)
        {
            _context = context;
        }

        public async Task<bool> ExistsAsync(DateTime date, int? municipalityId)
        {
            var query = _context.Holidays.Where(h => h.Date.Date == date.Date);
            if (municipalityId.HasValue)
            {
                query = query.Where(h => h.Type == HolidayType.Nacional || (h.Type == HolidayType.Municipal && h.MunicipalityId == municipalityId.Value));
            }
            else
            {
                query = query.Where(h => h.Type == HolidayType.Nacional);
            }
            return await query.AnyAsync();
        }

        public async Task Addasync(Holiday holiday)
        {
            _context.Holidays.Add(holiday);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Holiday>> GetAllAsync()
        {
            return await _context.Holidays.ToListAsync();
        }

    }
}