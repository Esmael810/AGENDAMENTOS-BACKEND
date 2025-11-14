using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace AGENDAMENTOS.BACKEND.DOMAIN.Holidays
{
    public interface IHolidayRepository
    {
        Task<bool> ExistsAsync(DateTime data, int? municipalityId);
        Task Addasync(Holiday holiday);
        Task<IEnumerable<Holiday>> GetAllAsync();
    }
}