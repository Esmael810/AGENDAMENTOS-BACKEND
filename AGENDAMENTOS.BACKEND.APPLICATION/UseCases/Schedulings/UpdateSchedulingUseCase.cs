using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using AGENDAMENTOS.BACKEND.DOMAIN.Schedulings;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Schedulings
{
    public class UpdateSchedulingUseCase
    {
        private readonly ISchedulingRepository _repository;

        public UpdateSchedulingUseCase(ISchedulingRepository repository)
        {
            _repository = repository;
        }

        public async Task ExecuteAsync(UpdateSchedulingDTO updateSchedulingDTO, DateTime newTime)
        {
            var scheduling = await _repository.GetByIdAsync(updateSchedulingDTO.Id);
            if (scheduling == null)
            {
                throw new DomainNotFoundException<Scheduling>(updateSchedulingDTO.Id);
            }

            if ((scheduling.Start - DateTime.UtcNow).TotalHours < 24)
            {
                throw new BussinessException("A modificação só é possivel com 24 horas de antecedência.");
            }

            if (scheduling.Start <= DateTime.UtcNow)
            {
                throw new BussinessException("As alterações só podem ser feitas em turnos futuros.");
            }

            //scheduling.Start = newTime;
            // scheduling.UpdateDate = DateTime.UtcNow;
            scheduling.Update(newTime);

            await _repository.UpdateAsync(scheduling);

        }
    }
}