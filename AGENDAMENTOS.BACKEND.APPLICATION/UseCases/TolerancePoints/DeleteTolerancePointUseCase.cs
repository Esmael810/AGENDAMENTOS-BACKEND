using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using AGENDAMENTOS.BACKEND.DOMAIN.ToleracePoints;
using AGENDAMENTOS.BACKEND.DOMAIN.TolerecePoints;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.TolerancePoints
{
    public class DeleteTolerancePointUseCase
    {
        private readonly ITolerancePointRepository _tolerancePointRepository;
        public DeleteTolerancePointUseCase(ITolerancePointRepository tolerancePointRepository)
        {
            _tolerancePointRepository = tolerancePointRepository;
        }

        public async Task ExecuteAsync(int id)
        {

            var tolerancePoint = await _tolerancePointRepository.GetByIdAsync(id);
            if (tolerancePoint == null)
            {
                throw new DomainNotFoundException<TolerancePoint>(id);
            }
            
            await _tolerancePointRepository.DeleteAsync(id);
        }
    }
}