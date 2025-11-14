/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Availabilities;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using AGENDAMENTOS.BACKEND.DOMAIN.Schedulings;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Schedulings
{
    public class ConfirmSchedulingUseCase
    {
        private readonly ISchedulingRepository _schedulingRepository;
        private readonly IAvailabilityRepository _availabilityRepository;

        public ConfirmSchedulingUseCase(ISchedulingRepository schedulingRepository, IAvailabilityRepository availabilityRepository)
        {
            _schedulingRepository = schedulingRepository;
            _availabilityRepository = availabilityRepository;
        }

        public async Task ExecuteAsync(int schedulingId, bool isAdmin)
        {
            var scheduling = await _schedulingRepository.GetByIdAsync(schedulingId);
            if (scheduling == null)
            {
                throw new DomainNotFoundException<Scheduling>(schedulingId);
            }

            var availabilities = await _availabilityRepository.GetBySchedulingIdAsync(schedulingId);

            scheduling.Confirm(availabilities, isAdmin);

            await _schedulingRepository.UpdateAsync(scheduling);
            await _availabilityRepository.UpdateBaseAsync(availabilities);
        }
    }
}*/