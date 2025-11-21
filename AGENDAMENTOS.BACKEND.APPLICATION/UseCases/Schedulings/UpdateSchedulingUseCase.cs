using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.Services;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.TolerancePoints;
using AGENDAMENTOS.BACKEND.DOMAIN.Collaborators;
using AGENDAMENTOS.BACKEND.DOMAIN.Constants;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using AGENDAMENTOS.BACKEND.DOMAIN.Repositories;
using AGENDAMENTOS.BACKEND.DOMAIN.Schedulings;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Schedulings
{
    public class UpdateSchedulingUseCase
    {
        private readonly ISchedulingRepository _schedulingRepository;
        private readonly ICollaboratorsRepository _collaboratorsRepository;
        private readonly IValueCalculatorService _valueCalculatorService;

        private readonly GetActiveToleancePointUseCase _getActiveToleancePointUseCase;

        public UpdateSchedulingUseCase(ISchedulingRepository schedulingRepository, ICollaboratorsRepository collaboratorsRepository, IValueCalculatorService valueCalculatorService, GetActiveToleancePointUseCase getActiveToleancePointUseCase)
        {
            _schedulingRepository = schedulingRepository;
            _collaboratorsRepository = collaboratorsRepository;
            _valueCalculatorService = valueCalculatorService;
            _getActiveToleancePointUseCase = getActiveToleancePointUseCase;
        }

        public async Task<SchedulingResponseDTO> ExecuteAsync(UpdateSchedulingDTO updateSchedulingDTO)
        {
            var scheduling = await _schedulingRepository.GetByIdAsync(updateSchedulingDTO.Id);
            if (scheduling == null)
            {
                throw new DomainNotFoundException<Scheduling>(updateSchedulingDTO.Id);
            }

            if ((scheduling.Start - DateTime.UtcNow).TotalHours < SchedulingConstants.MinimumHoursToUpdate)
            {
                throw new BussinessException($"A modificação só é possivel com {SchedulingConstants.MinimumHoursToUpdate} horas de antecedência.");
            }

            if (scheduling.Start <= DateTime.UtcNow)
            {
                throw new BussinessException("As alterações só podem ser feitas em turnos futuros.");
            }

            var newCollaborator = await _collaboratorsRepository.GetByIdAsync(updateSchedulingDTO.CollaboratorId);
            if (newCollaborator == null)
            {
                throw new DomainNotFoundException<Collaborator>(updateSchedulingDTO.CollaboratorId);
            }

            if (newCollaborator.MunicipalityId <= 0)
            {
                throw new BussinessException($"ID de Município do colaborador {newCollaborator.Name} (ID: {newCollaborator.Id}) inválidos.");
            }

            TimeSpan newDuration = updateSchedulingDTO.End - updateSchedulingDTO.Start;
            if (newDuration.TotalHours <= 0)
            {
                throw new BussinessException("A hora de fim deve ser posterior à hora de inicio.");
            }
            decimal durationHours = (decimal)newDuration.TotalHours;

            var activesTolerance = await _getActiveToleancePointUseCase.ExecuteAsync(updateSchedulingDTO.Start, updateSchedulingDTO.End, newCollaborator.IslandId, newCollaborator.MunicipalityId);

            var recalculatedValue = await _valueCalculatorService.CalculateAsync(
             newCollaborator.Category,
             durationHours,
             updateSchedulingDTO.Start,
             updateSchedulingDTO.End,
             newCollaborator.MunicipalityId,
             activesTolerance

            );

            scheduling.Update(
               updateSchedulingDTO.Start,
               updateSchedulingDTO.End,
               updateSchedulingDTO.CollaboratorId,
               recalculatedValue
            );
            await _schedulingRepository.UpdateAsync(scheduling);

            return new SchedulingResponseDTO
            {
                Id = scheduling.Id,
                CollaboratorId = scheduling.CollaboratorId,
                CollaboratorName = newCollaborator.Name,
                CategoryName = newCollaborator.Category.Name,
                AvailabilityId = scheduling.SchedulingAvailabilities.Select(sa => sa.AvailabilityId).ToList(),
                Start = scheduling.Start,
                End = scheduling.End,
                CalculatedValue = scheduling.CalculatedValue,
                Status = scheduling.Status,
                Description = scheduling.Description

            };
        }
    }
}