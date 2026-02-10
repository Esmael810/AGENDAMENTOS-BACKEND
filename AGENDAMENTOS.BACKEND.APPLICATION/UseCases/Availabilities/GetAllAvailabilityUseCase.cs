using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Availabilities;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Availabilities
{
    public class GetAllAvailabilityUseCase
    {
        private readonly IAvailabilityRepository _availabilityRepository;
        public GetAllAvailabilityUseCase(IAvailabilityRepository availabilityRepository)
        {
            _availabilityRepository = availabilityRepository;
        }
        public async Task<IEnumerable<AvailabilityResponseDTO>> ExecuteAsync()
        {
            var availabilities = await _availabilityRepository.GetAllAsync();

            return availabilities.Select(a => new AvailabilityResponseDTO
            {
                Id = a.Id,
                CollaboratorId = a.CollaboratorId,
                CollaboratorName = a.Collaborator.Name,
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