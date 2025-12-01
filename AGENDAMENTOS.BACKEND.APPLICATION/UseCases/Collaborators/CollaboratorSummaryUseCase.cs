using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.Services;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.TolerancePoints;
using AGENDAMENTOS.BACKEND.DOMAIN.Availabilities;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using AGENDAMENTOS.BACKEND.DOMAIN.Repositories;
using AGENDAMENTOS.BACKEND.DOMAIN.Schedulings;
using AGENDAMENTOS.BACKEND.DOMAIN.ToleracePoints;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Collaborators
{
    public class CollaboratorSummaryUseCase
    {
        private readonly IAvailabilityRepository _availabilityRepository;
        private readonly ISchedulingRepository _schedulingRepository;
        private readonly ICollaboratorsRepository _collaboratorsRepository;
        private readonly IValueCalculatorService _valueCalculatorService;
        private readonly ITolerancePointRepository _tolerancePointRepository;

        public CollaboratorSummaryUseCase(IAvailabilityRepository availabilityRepository, ISchedulingRepository schedulingRepository, ICollaboratorsRepository collaboratorsRepository, IValueCalculatorService valueCalculatorService, ITolerancePointRepository tolerancePointRepository)
        {
            _availabilityRepository = availabilityRepository;
            _schedulingRepository = schedulingRepository;
            _collaboratorsRepository = collaboratorsRepository;
            _valueCalculatorService = valueCalculatorService;
            _tolerancePointRepository = tolerancePointRepository;
        }

        private static int CalulationHours(DateTime start, DateTime end)
        {
            return (int)Math.Round((end - start).TotalHours);
        }

        public async Task<CollaboratorSummaryResponse> ExecuteAsync(int collaboratorId)
        {
            var summary = new CollaboratorSummaryResponse();

            var collaborator = await _collaboratorsRepository.GetByIdAsync(collaboratorId);

            if (collaborator == null || collaborator.Category == null)
            {
                throw new BussinessException($"Colaborador com id {collaboratorId} não encontrado, ou sem Categoria definida.");
            }
            var collaboratorCategory = collaborator.Category;
            var collaboratorMunicipalityId = collaborator.MunicipalityId;
            var colaboradorIslandId = collaborator.IslandId;

            var confirmedAvailabilities = await _availabilityRepository.GetConfirmedByCollaboratorAsync(collaboratorId);
            summary.ReservedShiftsCount = confirmedAvailabilities.Count();

            IEnumerable<ToleranceResponseDTO> activeTolerances = Enumerable.Empty<ToleranceResponseDTO>();

            if(confirmedAvailabilities.Any())
            {
                var minDate = confirmedAvailabilities.Min(a => a.Date.Date);
                var maxDate = confirmedAvailabilities.Max(a => a.Date.Date);

                var tolerancePoint = await _tolerancePointRepository.GetActivePeriodAsync(minDate, maxDate, collaboratorMunicipalityId, colaboradorIslandId);

                activeTolerances = tolerancePoint.Select(tp => new ToleranceResponseDTO
                {
                    Date = tp.Date,
                    StartTime = tp.StartTime,
                    EndTime = tp.EndTime
                });
            }

            decimal totalReserveValue = 0.0m;
            //var ignoreTolerance = Enumerable.Empty<ToleranceResponseDTO>();

            foreach (var availablity in confirmedAvailabilities)
            {
                var endDateTime = availablity.Date.Add(availablity.EndTime);
                var startDateTime = availablity.Date.Add(availablity.StartTime);

                if (availablity.EndTime < availablity.StartTime)
                {
                    endDateTime = endDateTime.AddDays(1);
                }

                decimal durationHours = (decimal)(endDateTime - startDateTime).TotalHours;
                var calculationResult = await _valueCalculatorService.CalculateDetailAsync(collaboratorCategory, durationHours, startDateTime, endDateTime, collaboratorMunicipalityId, activeTolerances);

                totalReserveValue += calculationResult.FinalValue;
            }
            summary.ResevedShiftsTotalValue = Math.Round(totalReserveValue, 2) ;

            var completedScheduling = await _schedulingRepository.GetCompletedByCollaboratorIdAsync(collaboratorId);
            summary.CompletedShiftsCount = completedScheduling.Count();

            summary.CompletedShiftsTotalvalue = completedScheduling.Sum(s => s.CalculatedValue);

            summary.Sub15DayTotal = completedScheduling.Sum(s => s.Sub15DayValue);
            summary.Sub20NightTotal = completedScheduling.Sum(s => s.Sub20NightValue);
            summary.Sub200HolidayDayTimeTotal = completedScheduling.Sum(s => s.Holiday200DayTimeValue);
            summary.Sub220HolidayNightTotal = completedScheduling.Sum(s => s.Holiday220NightValue);

            foreach (var scheduling in completedScheduling)
            {
                // summary.CompletedShiftsTotalvalue += scheduling.CalculatedValue;

                decimal durationHours = (decimal)(scheduling.End - scheduling.Start).TotalHours;

                if (durationHours == 8) summary.Turno8hCount++;
                else if (durationHours == 6) summary.Turno6hCount++;
                else if (durationHours == 4) summary.Turno4hCount++;
                else if (durationHours == 2) summary.Turno2hCount++;
            }
            summary.Sub15DayTotal = Math.Round(summary.Sub15DayTotal, 2);
            summary.Sub20NightTotal = Math.Round(summary.Sub20NightTotal, 2);
            summary.Sub200HolidayDayTimeTotal = Math.Round(summary.Sub200HolidayDayTimeTotal);
            summary.Sub220HolidayNightTotal = Math.Round(summary.Sub220HolidayNightTotal);

            return summary;
        }
    }

}