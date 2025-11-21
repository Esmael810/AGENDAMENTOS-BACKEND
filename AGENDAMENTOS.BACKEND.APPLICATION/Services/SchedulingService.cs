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

        public async Task<IEnumerable<SchedulingResponseDTO>> GetAllAsync()
        {
            return await _getAllUseCase.ExecuteAsync();
        }

        public async Task<SchedulingResponseDTO?> GetByIdAsync(int id)
        {
            return await _getByIdUseCase.ExecuteAsync(id);
        }

        public Task UpdateAsync(UpdateSchedulingDTO updateSchedulingDTO)
        {

            return _updateUseCase.ExecuteAsync(updateSchedulingDTO);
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

        public async Task<SchedulingResponseDTO> CancelAsync(int schedulingId, bool isAdmin)
        {
            return await _cancelSchedulingUseCase.ExecuteAsync(schedulingId, isAdmin);
        }
    }
}