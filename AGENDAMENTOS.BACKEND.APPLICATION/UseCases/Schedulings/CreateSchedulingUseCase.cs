using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Enums;
using AGENDAMENTOS.BACKEND.DOMAIN.Availabilities;
using AGENDAMENTOS.BACKEND.DOMAIN.Categories;
using AGENDAMENTOS.BACKEND.DOMAIN.Repositories;
using AGENDAMENTOS.BACKEND.DOMAIN.Schedulings;
using AGENDAMENTOS.BACKEND.APPLICATION.Services;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using AGENDAMENTOS.BACKEND.DOMAIN.Collaborators;
using AGENDAMENTOS.BACKEND.APPLICATION.Helpers;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Schedulings
{
    public class CreateSchedulingUseCase
    {
        private readonly ISchedulingRepository _schedulingrepository;
        private readonly IAvailabilityRepository _availabilityRepository;
        private readonly ICollaboratorsRepository _collaboratorRepository;
        private readonly IValueCalculatorService _valueCalculatorService;

        public CreateSchedulingUseCase(ISchedulingRepository schedulingRepository, IAvailabilityRepository availabilityRepository, ICollaboratorsRepository collaboratorsRepository, IValueCalculatorService valueCalculatorService)
        {
            _schedulingrepository = schedulingRepository;
            _availabilityRepository = availabilityRepository;
            _collaboratorRepository = collaboratorsRepository;
            _valueCalculatorService = valueCalculatorService;
        }

        public async Task<SchedulingResponseDTO> ExecuteAsync(CreateSchedulingDTO createSchedulingDTO)
        {
            var collaborator = await _collaboratorRepository.GetByIdAsync(createSchedulingDTO.CollaboratorId);
            if (collaborator == null)
            {
                throw new DomainNotFoundException<Collaborator>(createSchedulingDTO.CollaboratorId);
            }

            if (collaborator.Category == null)
            {
                throw new BussinessException("Categoria do colaborador não encontrada.");
            }

            var durationHours = (decimal)(createSchedulingDTO.End - createSchedulingDTO.Start).TotalHours;
            if (durationHours <= 0)
            {
                throw new BussinessException("A data de término deve ser maior que a de início.");
            }
            var municipalityId = collaborator.MunicipalityId;

            var value = await _valueCalculatorService.CalculateAsync(
            collaborator.Category, durationHours, createSchedulingDTO.Start, createSchedulingDTO.End, municipalityId);


            var scheduling = new Scheduling(collaborator.Id, createSchedulingDTO.Start, createSchedulingDTO.End, value);

            var availabilities = new List<Availability>();
            foreach (var id in createSchedulingDTO.AvailabilityId)
            {

                var availability = await _availabilityRepository.GetByIdAsync(id)
                ?? throw new BussinessException("Disponibilidade não encontrada.");

                availability.IsAvailability = false;
                availabilities.Add(availability);

                scheduling.SchedulingAvailabilities.Add(new SchedulingAvailability
                {
                    Scheduling = scheduling,
                    Availability = availability
                });

            }
            await _availabilityRepository.UpdateBaseAsync(availabilities);
            await _schedulingrepository.AddAsync(scheduling);
            
            return new SchedulingResponseDTO
            {

                Id = scheduling.Id,
                CollaboratorId = collaborator.Id,
                CollaboratorName = collaborator.Name,
                CategoryName = collaborator.Category.Name,
                AvailabilityId = availabilities.Select(a => a.Id).ToList(),
                Start = createSchedulingDTO.Start,
                End = createSchedulingDTO.End,
                CalculatedValue = value
            };
        }
    }
}