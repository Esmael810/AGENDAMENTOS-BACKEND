using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Collaborators;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Finalizes;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Schedulings;
using AGENDAMENTOS.BACKEND.DOMAIN.Availabilities;
using AGENDAMENTOS.BACKEND.DOMAIN.Repositories;
using AGENDAMENTOS.BACKEND.DOMAIN.Schedulings;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Services
{
    public class SchedulingService : ISchedulingService
    {
       // private readonly CreateSchedulingUseCase _createUseCase;
        private readonly GetAllSchedulingUseCase _getAllUseCase;
        private readonly GetSchedulingByIdUseCase _getByIdUseCase;
        private readonly UpdateSchedulingUseCase _updateUseCase;
        private readonly FinalizeSchedulingUseCase _finaliseSchedulingUseCase;
        private readonly DeleteSchedulingUseCase _deleteUseCase;
        //private readonly ConfirmSchedulingUseCase _confirmSchedulingUseCase;
        private readonly CancelSchedulingUseCase _cancelSchedulingUseCase;

        public SchedulingService(
        GetAllSchedulingUseCase getAllUseCase, GetSchedulingByIdUseCase getByIdUseCase, UpdateSchedulingUseCase updateUseCase, FinalizeSchedulingUseCase finalizeSchedulingUseCase, DeleteSchedulingUseCase deleteUseCase, CancelSchedulingUseCase cancelSchedulingUseCase)
        {
    
            _getAllUseCase = getAllUseCase;
            _getByIdUseCase = getByIdUseCase;
            _updateUseCase = updateUseCase;
            _finaliseSchedulingUseCase = finalizeSchedulingUseCase;
            _deleteUseCase = deleteUseCase;
            _cancelSchedulingUseCase = cancelSchedulingUseCase;
        }

       /* public async Task<SchedulingResponseDTO> CreateAsync(CreateSchedulingDTO schedulingDTO)
        {
            return await _createUseCase.ExecuteAsync(schedulingDTO);
        }*/

        public async Task<IEnumerable<SchedulingResponseDTO>> GetAllAsync()
        {
            var schedulings = await _getAllUseCase.GetAllSchedulingAsync();

            return schedulings.Select(s =>
            {
                var availabilities = s.SchedulingAvailabilities?
                .Select(sa => sa.Availability)
                .Where(a => a != null)
                .ToList();

                DateTime? start = (availabilities?.Any() == true )? availabilities.Min(a => a.Date + a.StartTime) : null;
                DateTime? end = (availabilities?.Any() == true) ? availabilities.Max(a => a.Date + a.EndTime) : null;


                return new SchedulingResponseDTO
                {
                    Id = s.Id,
                    CollaboratorId = s.CollaboratorId,
                    CollaboratorName = s.Collaborator.Name,
                    CategoryName = s.Collaborator.Category.Name,
                    AvailabilityId = (availabilities?? Enumerable.Empty<Availability>()).Select(a => a.Id).ToList(),
                    Start = start,
                    End = end,
                    CalculatedValue = s.CalculatedValue,
                    Status = s.Status
                };

            });
        }
        public async Task<SchedulingResponseDTO?> GetByIdAsync(int id)
        {
            var scheduling = await _getByIdUseCase.GetSchedulingByIdAsync(id);
            if (scheduling == null)
            {
                return null;
            }

            var availabilities = scheduling.SchedulingAvailabilities?
            .Select(sa => sa.Availability)
            .Where(a => a != null)
            .ToList() ?? new List<Availability>();

            DateTime? start = (availabilities.Any() == true )? availabilities.Min(a => a.Date + a.StartTime) : null;
            DateTime? end = (availabilities.Any() == true )? availabilities.Max(a => a.Date + a.EndTime) : null;

            return new SchedulingResponseDTO
            {
                Id = scheduling.Id,
                CollaboratorId = scheduling.CollaboratorId,
                CollaboratorName = scheduling.Collaborator.Name,
                CategoryName = scheduling.Collaborator.Category.Name,
                AvailabilityId = availabilities.Select(a => a.Id).ToList(),
                Start = start,
                End = end,
                CalculatedValue = scheduling.CalculatedValue,
                Status = scheduling.Status,

            };
        }
        public Task UpdateAsync(UpdateSchedulingDTO updateSchedulingDTO)
        {

            return _updateUseCase.ExecuteAsync(updateSchedulingDTO, updateSchedulingDTO.Start);
        }

        public async Task<SchedulingResponseDTO> FinalizeScheduling(int schedulingId, bool isAdmin)
        {
            return await _finaliseSchedulingUseCase.ExecuteAsync(schedulingId, isAdmin);
        }


        public Task<bool> DeleteAsync(int id)
        {
            return _deleteUseCase.ExecuteAsync(id);
        }

        /*public async Task ConfirmAsync(int schedulingId, bool isAdmin)
        {
    
            await _confirmSchedulingUseCase.ExecuteAsync(schedulingId, isAdmin);
        }*/

        public async Task<SchedulingResponseDTO> CancelAsync( int schedulingId, bool isAdmin)
        {
           return await _cancelSchedulingUseCase.ExecuteAsync(schedulingId, isAdmin);
        }
    }
}