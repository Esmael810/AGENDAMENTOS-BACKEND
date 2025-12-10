using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.Services;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;

namespace AGENDAMENTOS.BACKEND.INFRA.Security
{
    public class JwtTokenDecoderationService : ITokenDecoderationService
    {
        public JwtTokenDecoderationService()
        {

        }
        public (string Jti, TimeSpan RemainingLifeTime) GetTokenIdentification(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                throw new BussinessException("Token não pode ser nulo ou vazio.");
            }

            var handler = new JwtSecurityTokenHandler();

            var jwtToken = handler.ReadJwtToken(token);

            var jti = jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Jti)?.Value;

            if (string.IsNullOrEmpty(jti))
            {
                throw new BussinessException("Token JWT inválido, Claim JTI ausente.");
            }
            var expClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Exp)?.Value;

            TimeSpan remainingLifeTime = TimeSpan.Zero;

            if (long.TryParse(expClaim, out long unixExp))
            {
                var expiration = DateTimeOffset.FromUnixTimeSeconds(unixExp).UtcDateTime;
                var now = DateTime.UtcNow;

                if (expiration > now)
                {
                    remainingLifeTime = expiration - now;

                }
            }
            return (jti, remainingLifeTime);
        }
    }
}