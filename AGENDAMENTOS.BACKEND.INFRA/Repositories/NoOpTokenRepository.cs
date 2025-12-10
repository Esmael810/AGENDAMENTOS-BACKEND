using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Token;

namespace AGENDAMENTOS.BACKEND.INFRA.Repositories
{
    public class NoOpTokenRepository : ITokenRepository
    {

        public Task AddToBlackListAsync(string tokenId, TimeSpan lifeTime) => Task.CompletedTask;
        public Task<bool> IsBlackListedAsync(string tokenId) => Task.FromResult(false);
    }
}