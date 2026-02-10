using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Availabilities;
using AGENDAMENTOS.BACKEND.DOMAIN.Availabilities;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Services
{
    public interface IAvailabilityService
    {
        Task<AvailabilityResponseDTO> CreateAsync(CreateAvailabilityDTO createDTO);

        Task<IEnumerable<AvailabilityResponseDTO>> GetByCollaboratorAsync(int collaboratorId);
        Task<AvailabilityResponseDTO> UpdateAsync(UpdateAvailabilityDTO updateDTO);
        Task<bool> DeleteAsync(int id);

        Task<AvailabilityResponseDTO> ConfirmAsync(int id, bool isAdmin);
        Task<AvailabilityResponseDTO> CancelAsync(int id, bool isAdmin);

        Task<IEnumerable<AvailabilityResponseDTO>> GetAvailableByDateAsync(DateTime date, int collaboratorId);
        Task<IEnumerable<AvailabilityResponseDTO>> GetAllAsync();

    }
}