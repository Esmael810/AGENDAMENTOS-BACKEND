using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Availabilities;
using AGENDAMENTOS.BACKEND.DOMAIN.Repositories;
using AGENDAMENTOS.BACKEND.DOMAIN.Collaborators;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using AGENDAMENTOS.BACKEND.APPLICATION.Helpers;
using AGENDAMENTOS.BACKEND.DOMAIN.Constants;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Availabilities
{
    public class CreateAvailabilityUseCase
    {
        private readonly IAvailabilityRepository _availabilityRepository;
        private readonly ICollaboratorsRepository _collaboratorsRepository;

        public CreateAvailabilityUseCase(IAvailabilityRepository availabilityRepository, ICollaboratorsRepository collaboratorsRepository)
        {
            _availabilityRepository = availabilityRepository;
            _collaboratorsRepository = collaboratorsRepository;
        }

        public async Task<AvailabilityResponseDTO> ExecuteAsync(CreateAvailabilityDTO availabilityDTO)
        {

            var collaborator = await _collaboratorsRepository.GetByIdAsync(availabilityDTO.CollaboratorId);
            if (collaborator == null)
            {
                throw new DomainNotFoundException<Collaborator>(availabilityDTO.CollaboratorId);
            }

            const int MAX_PEDING = 5;

            var pedingCounter = await _availabilityRepository.CountPedingAvailabilityByCollaborator(availabilityDTO.CollaboratorId);

            if(pedingCounter >= MAX_PEDING)
            {
                throw new BussinessException("Limite de Disponibilidades Pendentes atingida.");
            }

            var startDateTime = availabilityDTO.Date.Add(availabilityDTO.StartTime);
            
            if ((startDateTime - DateTime.UtcNow).TotalHours < SchedulingConstants.MinimumHoursForCreationScheduling)
            {
                throw new BussinessException($"Disponibilidade deve ser marcada com {SchedulingConstants.MinimumHoursForCreationScheduling} horas de antecidencia.");
            }

            DateTime endDateTime = availabilityDTO.Date.Add(availabilityDTO.EndTime);

            if (endDateTime <= startDateTime)
            {
                endDateTime = endDateTime.AddDays(1);
            }

            var duration = endDateTime - startDateTime;

            if (duration.TotalHours <= 0)
            {
                throw new BussinessException("A Duração do Agendamento deve ser maior que Zero.");
            }

            const int MAX_HOURS = 8;
             if(duration.TotalHours > MAX_HOURS)
            {
                throw new BussinessException("Duração de Disponnibilidade Invalida.");
            }

          
            var periodOfTime = DateTime.Today.Add(availabilityDTO.StartTime);

            var description = TurnoHelper.DetermineShift(periodOfTime);


            var availability = new Availability(
                availabilityDTO.CollaboratorId,
                availabilityDTO.Date.Date,
                availabilityDTO.StartTime,
                availabilityDTO.EndTime
            );

            availability.Description = description;
            
            var created = await _availabilityRepository.AddAsync(availability);

            return new AvailabilityResponseDTO
            {
                Id = created.Id,
                CollaboratorId = created.CollaboratorId,
                Date = created.Date,
                StartTime = created.StartTime,
                EndTime = created.EndTime,
                IsAvailability = created.IsAvailability,
                Status = created.Status,
                Description = created.Description
            };
        }
    }
}