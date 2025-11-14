using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Islands;
using AGENDAMENTOS.BACKEND.INFRA.Database.Contexts;

namespace AGENDAMENTOS.BACKEND.INFRA.Repositories
{
    public class IslandRepository : IIslandRepository
    {
        private readonly AgendamentoContext _context;

        public IslandRepository(AgendamentoContext context)
        {
            _context = context;
        }

        public async Task<Island?> GetByIdAsync(int id)
        {
            return await _context.Islands.FindAsync(id);
        }
    }
}