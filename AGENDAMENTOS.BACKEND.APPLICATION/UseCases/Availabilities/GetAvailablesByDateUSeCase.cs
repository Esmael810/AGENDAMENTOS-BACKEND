using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.Helpers;
using AGENDAMENTOS.BACKEND.DOMAIN.Availabilities;
using AGENDAMENTOS.BACKEND.DOMAIN.Collaborators;
using AGENDAMENTOS.BACKEND.DOMAIN.Enums;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using AGENDAMENTOS.BACKEND.DOMAIN.Repositories;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Availabilities
{
    public class GetAvailablesByDateUSeCase
    {
        private readonly IAvailabilityRepository _availabilityRepository;
        private readonly ICollaboratorsRepository _collaboratorsRepository;

        private const int BLOCK_DURATION_HOURS = 2;

        public GetAvailablesByDateUSeCase(
            IAvailabilityRepository availabilityRepository,
            ICollaboratorsRepository collaboratorsRepository)
        {
            _availabilityRepository = availabilityRepository;
            _collaboratorsRepository = collaboratorsRepository;
        }

        public async Task<IEnumerable<AvailabilityResponseDTO>> ExecuteAsync(DateTime date, int collaboratorId)
        {
            var collaborator = await _collaboratorsRepository.GetByIdAsync(collaboratorId);
            if (collaborator == null)
            {
                throw new DomainNotFoundException<Collaborator>(collaboratorId);
            }

            DateTime selectedDate = date.Date;

            var sameCategoryAvailabilities = await _availabilityRepository
           .GetByCategoryAndDateAsync(collaborator.CategoryId, selectedDate);

            var workPeriods = TurnoHelper.WorkPeriods;

            var allPossiblePeriod = new List<AvailabilityResponseDTO>();

            foreach (var workPeriod in workPeriods)
            {
                DateTime currentStart = selectedDate.Add(workPeriod.Start);
                DateTime workPeriodEnd = selectedDate.Add(workPeriod.End);


                if (workPeriod.End <= workPeriod.Start)
                {
                    workPeriodEnd = workPeriodEnd.AddDays(1);
                }

                while (currentStart < workPeriodEnd)
                {

                    DateTime currentEnd = currentStart.AddHours(BLOCK_DURATION_HOURS);

                    if (currentEnd <= workPeriodEnd)
                    {

                        bool isBlocked = sameCategoryAvailabilities.Any(a =>
                        a.StartTime == currentStart.TimeOfDay &&
                        a.EndTime == currentEnd.TimeOfDay &&
                        a.Status == AvailabilityStatus.CONFIRMADO);


                        allPossiblePeriod.Add(new AvailabilityResponseDTO
                        {


                            Date = currentStart.Date,
                            StartTime = currentStart.TimeOfDay,
                            EndTime = currentEnd.TimeOfDay,

                            CollaboratorId = collaboratorId,
                            Status = isBlocked ? AvailabilityStatus.CONFIRMADO : AvailabilityStatus.PENDENTE,
                            IsAvailability = !isBlocked,
                            Description = workPeriod.Description

                        });

                    }
                    currentStart = currentEnd;
                }
            }
            var existingAvailabilities = await _availabilityRepository.GetByCollaboratorAndDateAsync(collaboratorId, selectedDate);


            foreach (var allPosiblePeriod in allPossiblePeriod)
            {
                var matchingAvailability = existingAvailabilities.FirstOrDefault(
                    a => a.Date == allPosiblePeriod.Date &&
                         a.StartTime == allPosiblePeriod.StartTime &&
                         a.EndTime == allPosiblePeriod.EndTime);

                if (matchingAvailability != null)
                {

                    allPosiblePeriod.Id = matchingAvailability.Id;
                    allPosiblePeriod.IsAvailability = matchingAvailability.IsAvailability;
                    allPosiblePeriod.Status = matchingAvailability.Status;
                }
            }

            return allPossiblePeriod;
        }
    }
}