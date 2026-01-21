using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.DOMAIN.Islands
{
    public interface IIslandRepository
    {
        Task<List<Island>> GetAllAsync();
        Task<Island?> GetByIdAsync(int id);
    }
}