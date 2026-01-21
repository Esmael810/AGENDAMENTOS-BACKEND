using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Islands;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Services
{
    public interface IIslandService
    {
        Task<List<IslandResponseDTO>> GetAllAsync();    
    }
}