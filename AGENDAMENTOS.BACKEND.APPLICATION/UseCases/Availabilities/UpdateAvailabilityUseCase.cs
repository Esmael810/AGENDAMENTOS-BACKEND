using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.Helpers;
using AGENDAMENTOS.BACKEND.DOMAIN.Availabilities;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Availabilities
{
    public class UpdateAvailabilityUseCase
    {
        private readonly IAvailabilityRepository _availabilityRepository;

        public UpdateAvailabilityUseCase(IAvailabilityRepository availabilityRepository)
        {
            _availabilityRepository = availabilityRepository;
        }

        public async Task<AvailabilityResponseDTO> ExecuteAsync(UpdateAvailabilityDTO updateDTO)
        {
            var existingAvailability = await _availabilityRepository.GetByIdAsync(updateDTO.Id);
            if (existingAvailability == null)
            {
                throw new DomainNotFoundException<Availability>(updateDTO.Id);
            }
            var availabilityStartTime = existingAvailability.Date.Add(existingAvailability.StartTime);
            if ((availabilityStartTime - DateTime.UtcNow).TotalHours < 24)
            {
                throw new BussinessException("Só é possivel alterar com 24 horas de anticidencia");
            }
            existingAvailability.Date = updateDTO.Date;
            existingAvailability.StartTime = updateDTO.StartTime;
            existingAvailability.EndTime = updateDTO.EndTime;
            existingAvailability.IsAvailability = updateDTO.IsAvailability;


            var updatedStartDateTime = existingAvailability.Date.Add(existingAvailability.StartTime);
            existingAvailability.Description = TurnoHelper.DetermineShift(updatedStartDateTime);

            await _availabilityRepository.UpdateAsync(existingAvailability.Id, existingAvailability);

            return new AvailabilityResponseDTO
            {
                Id = existingAvailability.Id,
                CollaboratorId = existingAvailability.CollaboratorId,
                StartTime = existingAvailability.StartTime,
                EndTime = existingAvailability.EndTime,
                IsAvailability = existingAvailability.IsAvailability,
                Status = existingAvailability.Status,
                Description = existingAvailability.Description,
            };

        }


    }
}