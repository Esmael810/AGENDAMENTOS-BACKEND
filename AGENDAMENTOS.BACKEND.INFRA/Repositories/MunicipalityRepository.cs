using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Municipalities;
using AGENDAMENTOS.BACKEND.INFRA.Database.Contexts;

namespace AGENDAMENTOS.BACKEND.INFRA.Repositories
{
    public class MunicipalityRepository : IMunicipalityRepository
    {
        private readonly AgendamentoContext _context;

        public MunicipalityRepository(AgendamentoContext context)
        {
            _context = context;
        }

        public async Task<Municipality?> GetByIdAsync(int id)
        {
            return await _context.Municipalities.FindAsync(id);
        }

    }
}