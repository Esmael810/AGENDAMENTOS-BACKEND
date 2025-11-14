using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using AGENDAMENTOS.BACKEND.DOMAIN.ToleracePoints;
using AGENDAMENTOS.BACKEND.DOMAIN.TolerecePoints;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.TolerancePoints
{
    public class GetTolerancePointByIdUseCase
    {
        private readonly ITolerancePointRepository _tolerancePointRepository;
        public GetTolerancePointByIdUseCase(ITolerancePointRepository tolerancePointRepository)
        {
            _tolerancePointRepository = tolerancePointRepository;
        }

        public async Task<ToleranceResponseDTO> ExecuteAsync(int id)
        {
            var tolerance = await _tolerancePointRepository.GetByIdAsync(id);
            if (tolerance == null)
            {
                throw new DomainNotFoundException<TolerancePoint>(id);
            }
            return new ToleranceResponseDTO
            {
                Id = tolerance.Id,
                Name = tolerance.Name,
                Date = tolerance.Date,
                StartTime = tolerance.StartTime,
                EndTime = tolerance.EndTime,
                Type = tolerance.Type,
                IslandId = tolerance.IslandId,
                MunicipalityId = tolerance.MunicipalityId
            };
        }
    }
}