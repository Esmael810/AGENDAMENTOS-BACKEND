using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Collaborators;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Services
{
    public interface ICollaboratorService
    {

        Task<CollaboratorResponseDTO> CreateAsync(CreateCollaboratorDTO dto);
        Task<IEnumerable<CollaboratorResponseDTO>> GetAllAsync();
        Task<CollaboratorResponseDTO> GetByIdAsync(int id);
        Task UpdateAsync(UpdateCollaboratorDTO dto);
        Task<bool> DeleteAsync(int id);
        Task<IdentifyCollaboratorResponse> IdentifyAsync(IdentifyCollaboratorRequest request);
        Task ChangeIdentificationCode(int collaboratorId, string newCode);
        //Task<CollaboratorAccessResponseDTO> AccessCalendar(string code);
        Task<CollaboratorSummaryResponse> GetCollaboratorSummaryAsync(string collaboratorId);
        Task LogoutAsync(string token);

        Task<(int? islandId, int? municipalityId)> GetLocationAsync(int collaboratorId);


    }
}