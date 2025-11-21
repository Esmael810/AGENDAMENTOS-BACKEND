using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Availabilities;
using AGENDAMENTOS.BACKEND.DOMAIN.Enums;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Availabilities
{
    public class CancelAvailabilityUseCase
    {
        private readonly IAvailabilityRepository _availabilityRepository;

        public CancelAvailabilityUseCase(IAvailabilityRepository availabilityRepository)
        {
            _availabilityRepository = availabilityRepository;
        }

        public async Task<AvailabilityResponseDTO> ExecuteAsync(int availabilityId, bool isAdmin)
        {
            /*if (!isAdmin)
            {
                throw new BussinessException("Apenas administradores podem cancelar");
            }*/

            var availability = await _availabilityRepository.GetByIdAsync(availabilityId);

            if (availability == null)
            {
                throw new DomainNotFoundException<Availability>(availabilityId);
            }

            if (availability.Status != AvailabilityStatus.PENDENTE)
            {
                throw new BussinessException("Apenas disponibilidades com status Pendente podem ser canceladas.");
            }
            availability.Cancel();
            await _availabilityRepository.UpdateAsync(availability.Id, availability);

            return new AvailabilityResponseDTO
            {
                Id = availability.Id,
                CollaboratorId = availability.CollaboratorId,
                Status = availability.Status, 
                Date = availability.Date,
                StartTime = availability.StartTime,
                EndTime = availability.EndTime,
                Description = availability.Description
            };
        }
    }
}