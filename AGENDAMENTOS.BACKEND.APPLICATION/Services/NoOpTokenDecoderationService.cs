using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Services
{
    public class NoOpTokenDecoderationService : ITokenDecoderationService
    {
        public (string Jti, TimeSpan RemainingLifeTime) GetTokenIdentification(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return (Jti: string.Empty, RemainingLifeTime: TimeSpan.Zero);
            }

            // Retorna o próprio token como "Jti" e zero como RemainingLifeTime
            return (Jti: token, RemainingLifeTime: TimeSpan.Zero);
        }
    }
}