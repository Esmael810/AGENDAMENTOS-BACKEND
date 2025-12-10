using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.DOMAIN.Token
{
    public interface ITokenRepository
    {
        Task AddToBlackListAsync(string tokenIdenfication, TimeSpan lifeTime);
        Task<bool> IsBlackListedAsync(string tokenIdenfication);
    }
}