using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.Helpers;
using AGENDAMENTOS.BACKEND.APPLICATION.Services;
using AGENDAMENTOS.BACKEND.DOMAIN.Availabilities;
using AGENDAMENTOS.BACKEND.DOMAIN.Collaborators;
using AGENDAMENTOS.BACKEND.DOMAIN.Constants;
using AGENDAMENTOS.BACKEND.DOMAIN.Enums;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using AGENDAMENTOS.BACKEND.DOMAIN.Repositories;
using AGENDAMENTOS.BACKEND.DOMAIN.Schedulings;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Availabilities
{
    public class ConfirmAvailabilityUseCase
    {
        private readonly IAvailabilityRepository _availabilityRepository;
        private readonly ISchedulingRepository _schedulingRepository;
        private readonly ICollaboratorsRepository _collaboratorsRepository;
        //private readonly ValueCalculatorService _valueCalculatorService;

        public ConfirmAvailabilityUseCase(IAvailabilityRepository availabilityRepository, ISchedulingRepository schedulingRepository, ICollaboratorsRepository collaboratorsRepository /*ValueCalculatorService valueCalculatorService*/)
        {
            _availabilityRepository = availabilityRepository;
            _schedulingRepository = schedulingRepository;
            _collaboratorsRepository = collaboratorsRepository;
            //  _valueCalculatorService = valueCalculatorService;
        }

        public async Task<AvailabilityResponseDTO> ExecuteAsync(int availabilityId, bool isAdmin)
        {
            if (!isAdmin)
            {
                throw new UnauthorizedAccessException("Apenas Administradores podem confirmar");
            }

            var availability = await _availabilityRepository.GetByIdAsync(availabilityId);
            if (availability == null)
            {
                throw new DomainNotFoundException<Availability>(availabilityId);
            }

            if (availability.Status != AvailabilityStatus.PENDENTE)
            {
                throw new BussinessException($"A Dispoibilidade já esta com status {availability.Status} e não pode ser confirmada. ");
            }

            var collaborator = await _collaboratorsRepository.GetByIdAsync(availability.CollaboratorId);
            if (collaborator == null)
            {
                throw new DomainNotFoundException<Collaborator>(availability.CollaboratorId);

            }

            var localstart = availability.Date.Add(availability.StartTime);
            var localend = availability.Date.Add(availability.EndTime);

            var start = DateTime.SpecifyKind(localstart, DateTimeKind.Unspecified);
            var end = DateTime.SpecifyKind(localend, DateTimeKind.Unspecified);


            //teste para ver difrenca de horas
            //Console.WriteLine($"Now UTC: {DateTime.UtcNow}, Start UTC: {start}, Diff: {(start - DateTime.UtcNow).TotalHours}");


            // if ((start - DateTime.Now).TotalHours < SchedulingConstants.MinimumHoursForCreationScheduling)
            // {
            //     throw new BussinessException($"Só é possivel confirmar agendamento com {SchedulingConstants.MinimumHoursForCreationScheduling} horas de antecedência.");
            // }

            bool isCategoryBlockReserved = await _schedulingRepository.ExistsAsync(s =>
                s.Start < end && s.End > start &&
                s.CollaboratorId != availability.CollaboratorId &&
                s.Collaborator.CategoryId == collaborator.Category.Id);

            if (isCategoryBlockReserved)
            {
                throw new BussinessException("Já existe um agendamento confirmado para esta categoria nesse período.");
            }

            var availabilityDescription = availability.Description;

            bool hasScheduledInTurn = await _schedulingRepository.ExistsAsync(s =>
               s.CollaboratorId == collaborator.Id &&
               s.Start.Date == start.Date &&
               s.Description == availabilityDescription);

            if (hasScheduledInTurn)
            {
                throw new BussinessException("O colaborador já possui uma reserva nesse turno.");
            }

            availability.AsUsed();
            await _availabilityRepository.UpdateAsync(availability.Id, availability);

            var scheduling = new Scheduling(availability, 0.0m);

            await _schedulingRepository.AddAsync(scheduling);
            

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