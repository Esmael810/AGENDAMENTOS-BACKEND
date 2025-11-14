using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.TolerancePoints;
using AGENDAMENTOS.BACKEND.DOMAIN.TolerecePoints;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Services
{
    public interface ITolerancePointService
    {
        Task<ToleranceResponseDTO> CreateAsync(CreateTolerancePointDTO createTolerncePointDTO);
        Task<IEnumerable<ToleranceResponseDTO>> GetActivePeriodAsync(DateTime start, DateTime end, int? islandId = null, int? municipalityId = null);

        Task UpdateAsync(UpdateTolerancePointDTO updateTolerancePointDTO);

        Task<ToleranceResponseDTO> GetByIdAsync(int id);

        Task<bool> DeleteAsync(int id);




    }
}