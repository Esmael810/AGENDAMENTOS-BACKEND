using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Municipalities;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Services
{
    public interface IMunicipalityService
    {
        Task<List<MunicipalityResponseDTO>> GetAllAsync();
        Task<List<MunicipalityResponseDTO>> GetByIslandIdAsync(int islandId);
    }
}