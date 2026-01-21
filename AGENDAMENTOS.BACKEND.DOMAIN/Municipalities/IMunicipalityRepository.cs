using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.DOMAIN.Municipalities
{
    public interface IMunicipalityRepository
    {
        Task<Municipality?> GetByIdAsync(int id);
        Task<List<Municipality>> GetAllAsync();
        Task<List<Municipality>> GetByIslandIdAsync(int islandId);
    }
}