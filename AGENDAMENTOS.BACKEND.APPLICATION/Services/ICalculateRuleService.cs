using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.CalculeteRules;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Collaborators;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Services
{
    public interface ICalculateRuleService
    {
        Task<CalculateRuleResponseDTO> CreateAsync(CreateCalculeteRuleDTO createCalculeteRuleDTO);
        Task<IEnumerable<CalculateRuleResponseDTO>> GetAllAsync();
        Task<CalculateRuleResponseDTO> GetByIdAsync(int id);
        Task<CalculateRuleResponseDTO> UpdateAsync(UpdateCalculateRuleDTO updateCalculateRuleDTO);
       // Task<CollaboratorSummaryResponse> GetCollaboratorSummaryAsync(string collaboratorId);

    }
}