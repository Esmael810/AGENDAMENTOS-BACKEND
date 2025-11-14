using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.ToleracePoints;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.TolerancePoints
{
    public class GetActiveToleancePointUseCase
    {
        private readonly ITolerancePointRepository _tolerancePointRepository;
        public GetActiveToleancePointUseCase(ITolerancePointRepository tolerancePointRepository)
        {
            _tolerancePointRepository = tolerancePointRepository;
        }

        public async Task<IEnumerable<ToleranceResponseDTO>> ExecuteAsync(DateTime start, DateTime end, int? islandId = null, int? municipalityId = null)
        {
            var tolerancePoints = await _tolerancePointRepository.GetActivePeriodAsync(start, end, islandId, municipalityId);

            return tolerancePoints.Select(tp => new ToleranceResponseDTO
            {
                Id = tp.Id,
                Name = tp.Name,
                Date = tp.Date,
                StartTime = tp.StartTime,
                EndTime = tp.EndTime,
                Type = tp.Type,
                IslandId = tp.IslandId,
                MunicipalityId = tp.MunicipalityId
            });
        }
    }
}