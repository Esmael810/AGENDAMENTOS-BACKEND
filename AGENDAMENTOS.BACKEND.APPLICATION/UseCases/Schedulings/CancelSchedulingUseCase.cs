using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Availabilities;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using AGENDAMENTOS.BACKEND.DOMAIN.Schedulings;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Schedulings
{
    public class CancelSchedulingUseCase
    {
        private readonly ISchedulingRepository _schedulingRepository;
        private readonly IAvailabilityRepository _availabilityRepository;


        public CancelSchedulingUseCase(ISchedulingRepository schedulingRepository, IAvailabilityRepository availabilityRepository)
        {
            _schedulingRepository = schedulingRepository;
            _availabilityRepository = availabilityRepository;
        }

        public async Task<SchedulingResponseDTO> ExecuteAsync(int schedulingId, bool isAdmin)
        {
            var scheduling = await _schedulingRepository.GetByIdAsync(schedulingId);
            if (scheduling == null)
            {
                throw new DomainNotFoundException<Scheduling>(schedulingId);
            }
            var availabilities = await _availabilityRepository.GetBySchedulingIdAsync(schedulingId);

            scheduling.Cancel(availabilities, isAdmin);

            await _schedulingRepository.UpdateAsync(scheduling);
            await _availabilityRepository.UpdateBaseAsync(availabilities);

            return new SchedulingResponseDTO
            {
                Id = scheduling.Id,
                CollaboratorId = scheduling.CollaboratorId,
                CollaboratorName = scheduling.Collaborator.Name,
                CategoryName = scheduling.Collaborator.Category.Name,
                AvailabilityId = availabilities.Select(a => a.Id).ToList(),
                // Start = availabilities.Any() ? availabilities.Min(a => a.Date + a.StartTime) : (DateTime?)null,
                //End = availabilities.Any() ? availabilities.Max(a => a.Date + a.EndTime) : (DateTime?)null,
                Start = scheduling.Start,
                End = scheduling.End,
                CalculatedValue = scheduling.CalculatedValue,
                Status = scheduling.Status
            };

        }
    }
}