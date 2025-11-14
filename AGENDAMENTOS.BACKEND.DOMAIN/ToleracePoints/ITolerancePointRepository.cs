using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.TolerecePoints;

namespace AGENDAMENTOS.BACKEND.DOMAIN.ToleracePoints
{
    public interface ITolerancePointRepository
    {
        Task AddAsync(TolerancePoint tolerancePoint);
        Task<TolerancePoint?> GetByIdAsync(int id);

        Task<IEnumerable<TolerancePoint>> GetActivePeriodAsync(DateTime start, DateTime end, int? islandId = null, int? municipalityId = null);
        Task UpdateAsync(TolerancePoint toleracePoint);
        Task DeleteAsync(int id);
    }
}