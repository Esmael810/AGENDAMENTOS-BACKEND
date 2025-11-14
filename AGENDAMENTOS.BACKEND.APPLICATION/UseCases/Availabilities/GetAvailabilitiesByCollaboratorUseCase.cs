using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Availabilities;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Availabilities
{
    public class GetAvailabilitiesByCollaboratorUseCase
    {
        private readonly IAvailabilityRepository _availabilityRepository;

        public GetAvailabilitiesByCollaboratorUseCase(IAvailabilityRepository availabilityRepository)
        {
            _availabilityRepository = availabilityRepository;
        }

        public async Task<IEnumerable<AvailabilityResponseDTO>> GetByCollaboratorAsync(int collaboratorId)
        {
            var availabilities = await _availabilityRepository.GetByCollaboratorAsync(collaboratorId);


            return availabilities.Select(a => new AvailabilityResponseDTO
            {
                Id = a.Id,
                CollaboratorId = a.CollaboratorId,
                Date = a.Date,
                StartTime = a.StartTime,
                EndTime = a.EndTime,
                IsAvailability = a.IsAvailability,
                Status = a.Status,
                Description = a.Description
            });
        }
    }
}