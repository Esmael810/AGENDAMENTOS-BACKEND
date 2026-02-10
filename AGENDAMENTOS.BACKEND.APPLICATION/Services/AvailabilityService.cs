using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Availabilities;
using AGENDAMENTOS.BACKEND.DOMAIN.Availabilities;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Services
{
    public class AvailabilityService : IAvailabilityService
    {
        private readonly CreateAvailabilityUseCase _createUseCase;
        private readonly UpdateAvailabilityUseCase _updateUseCase;
        private readonly GetAvailabilitiesByCollaboratorUseCase _getCollaboratorUseCase;
        private readonly DeleteAvailabilityUseCase _deleteUseCase;
        private ConfirmAvailabilityUseCase _confirmUseCase;
        private readonly CancelAvailabilityUseCase _cancelUseCase;
        private readonly GetAvailablesByDateUSeCase _getAvailableSlotsByDateUseCase;

        private readonly GetAllAvailabilityUseCase _getAllAvailabilityUseCase;



        public AvailabilityService(CreateAvailabilityUseCase createUseCase, UpdateAvailabilityUseCase updateUseCase, GetAvailabilitiesByCollaboratorUseCase getByCollaboratorUseCase, DeleteAvailabilityUseCase deleteUseCase, ConfirmAvailabilityUseCase confirmUseCase, CancelAvailabilityUseCase cancelUseCase, GetAvailablesByDateUSeCase getAvailableSlotsByDateUseCase, GetAllAvailabilityUseCase getAllAvailabilityUseCase)
        {
            _createUseCase = createUseCase;
            _updateUseCase = updateUseCase;
            _getCollaboratorUseCase = getByCollaboratorUseCase;
            _deleteUseCase = deleteUseCase;
            _confirmUseCase = confirmUseCase;
            _cancelUseCase = cancelUseCase;
            _getAvailableSlotsByDateUseCase = getAvailableSlotsByDateUseCase;
            _getAllAvailabilityUseCase = getAllAvailabilityUseCase;
        }

        public Task<AvailabilityResponseDTO> CreateAsync(CreateAvailabilityDTO createAvailabilityDTO)
        {
            return _createUseCase.ExecuteAsync(createAvailabilityDTO);
        }

        public Task<AvailabilityResponseDTO> UpdateAsync(UpdateAvailabilityDTO updateAvailabilityDTO)
        {
            return _updateUseCase.ExecuteAsync(updateAvailabilityDTO);
        }

        public Task<IEnumerable<AvailabilityResponseDTO>> GetByCollaboratorAsync(int collaboratorId)
        {
            return _getCollaboratorUseCase.GetByCollaboratorAsync(collaboratorId);
        }

        public Task<bool> DeleteAsync(int id)
        {
            return _deleteUseCase.ExecuteAsync(id);
        }

        public Task<AvailabilityResponseDTO> ConfirmAsync(int id, bool isAdmin)
        {
            return _confirmUseCase.ExecuteAsync(id, isAdmin);
        }

        public Task<AvailabilityResponseDTO> CancelAsync(int id, bool isAdmin)
        {
            return _cancelUseCase.ExecuteAsync(id, isAdmin);
        }

        public Task<IEnumerable<AvailabilityResponseDTO>> GetAvailableByDateAsync(DateTime date, int collaboratorId)
        {

            return _getAvailableSlotsByDateUseCase.ExecuteAsync(date, collaboratorId);
        }
        
        public Task<IEnumerable<AvailabilityResponseDTO>> GetAllAsync()
        {
            return _getAllAvailabilityUseCase.ExecuteAsync();
        }
    }
}