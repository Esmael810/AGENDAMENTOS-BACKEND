using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.Services;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Schedulings;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.TolerancePoints;
using AGENDAMENTOS.BACKEND.DOMAIN.Enums;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using AGENDAMENTOS.BACKEND.DOMAIN.Repositories;
using AGENDAMENTOS.BACKEND.DOMAIN.Schedulings;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Finalizes
{
    public class FinalizeSchedulingUseCase
    {
        private readonly ISchedulingRepository _schedulingRepository;
        private ICollaboratorsRepository _collaboratorsRepository;
        private readonly ValueCalculatorService _valueCalculatorService;
        private readonly GetActiveToleancePointUseCase _getActiveToleancePointUseCase;

        public FinalizeSchedulingUseCase(ISchedulingRepository schedulingRepository, ICollaboratorsRepository collaboratorsRepository, ValueCalculatorService valueCalculatorService, GetActiveToleancePointUseCase getActiveToleancePointUseCase)
        {
            _schedulingRepository = schedulingRepository;
            _collaboratorsRepository = collaboratorsRepository;
            _valueCalculatorService = valueCalculatorService;
            _getActiveToleancePointUseCase = getActiveToleancePointUseCase;
            
        }

        public async Task<SchedulingResponseDTO> ExecuteAsync(int schedulingId, bool isAdmin)
        {
            if (!isAdmin)
            {
                throw new UnauthorizedAccessException("Apenas Administradores podem finalizar  um agendamento");
            }
            var scheduling = await _schedulingRepository.GetByIdAsync(schedulingId);
            if (scheduling == null)
            {
                throw new DomainNotFoundException<Scheduling>(schedulingId);
            }

            if (scheduling.Status == SchedulingsStatus.CONCLUIDO || scheduling.Status == SchedulingsStatus.CANCELADO)
            {
                throw new BussinessException($"O agendamento já está no status {scheduling.Status} e não pode ser finalizado.");
            }

            var collaborator = await _collaboratorsRepository.GetByIdAsync(scheduling.CollaboratorId);

            if (collaborator?.Category == null || collaborator.MunicipalityId == 0)
            {
                throw new BussinessException("Dados do colabrador (Categoria) invalidaos para calcular o valor.");
            }

            var hours = (decimal)(scheduling.End - scheduling.Start).TotalHours;

            var municipalityId = collaborator.MunicipalityId;

            var activesTolerance = await _getActiveToleancePointUseCase.ExecuteAsync(scheduling.Start, scheduling.End, collaborator.IslandId, municipalityId);


            var finalValue = await _valueCalculatorService.CalculateAsync(collaborator.Category, hours, scheduling.Start, scheduling.End, municipalityId, activesTolerance);

            scheduling.UpdateValue(finalValue);
            scheduling.MarkAsCompleted();

            await _schedulingRepository.UpdateAsync(scheduling);

            return new SchedulingResponseDTO
            {
                Id = scheduling.Id,
                CollaboratorId = scheduling.CollaboratorId,
                CollaboratorName = collaborator.Name,
                CategoryName = collaborator.Category.Name,
                AvailabilityId = scheduling.SchedulingAvailabilities.Select(sa => sa.AvailabilityId).ToList(),
                Start = scheduling.Start,
                End = scheduling.End,
                CalculatedValue = finalValue,
                Status = scheduling.Status,
                Description = scheduling.Description
            };
        }
    }
}