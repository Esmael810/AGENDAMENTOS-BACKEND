using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.Services;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using AGENDAMENTOS.BACKEND.DOMAIN.Token;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Collaborators
{
    public class IdentificationCodeLogoutUseCase
    {
        private readonly ITokenRepository _tokenRepository;
        private readonly ITokenDecoderationService _tokenDecoderationService;

        public IdentificationCodeLogoutUseCase(ITokenRepository tokenRepository, ITokenDecoderationService tokenDecoderationService)
        {
            _tokenRepository = tokenRepository;
            _tokenDecoderationService = tokenDecoderationService;
        }
        public async Task ExecuteAsync(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                throw new BussinessException("Token não fornecido");
            }

            var (jti, remainingLifeTime) = _tokenDecoderationService.GetTokenIdentification(token);

            if (string.IsNullOrEmpty(jti))
            {
                throw new BussinessException("Token Invalido");
            }

            if (remainingLifeTime <= TimeSpan.Zero) 
            {
                return;
            }

            await _tokenRepository.AddToBlackListAsync(jti, remainingLifeTime);

        }
    }
}