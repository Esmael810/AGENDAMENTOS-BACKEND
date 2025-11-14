using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using AGENDAMENTOS.BACKEND.DOMAIN.ToleracePoints;
using AGENDAMENTOS.BACKEND.DOMAIN.TolerecePoints;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.TolerancePoints
{
    public class UpdateTolerancePointUseCase
    {
        private readonly ITolerancePointRepository _tolerancePointRepository;

        public UpdateTolerancePointUseCase(ITolerancePointRepository tolerancePointRepository)
        {
            _tolerancePointRepository = tolerancePointRepository;
        }

        public async Task ExecuteAsync(UpdateTolerancePointDTO updateTolerancePointDTO)
        {
            var tolerance = await _tolerancePointRepository.GetByIdAsync(updateTolerancePointDTO.Id);
         
            if (tolerance == null)
            {
                throw new DomainNotFoundException<TolerancePoint>(updateTolerancePointDTO.Id);
            }
            
            tolerance.Name = updateTolerancePointDTO.Name;
            tolerance.Date = updateTolerancePointDTO.Date;
            tolerance.StartTime = updateTolerancePointDTO.StartTIme;
            tolerance.EndTime = updateTolerancePointDTO.EndTime;
            tolerance.Type = updateTolerancePointDTO.Type;
            tolerance.IslandId = updateTolerancePointDTO.IslandId;
            tolerance.MunicipalityId = updateTolerancePointDTO.MunicipalityId;

            await _tolerancePointRepository.UpdateAsync(tolerance);
        }
    }
}