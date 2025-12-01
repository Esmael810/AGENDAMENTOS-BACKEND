using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.Validators.Collaborators;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using AGENDAMENTOS.BACKEND.DOMAIN.Repositories;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Collaborators
{
    public class ChangeIdentificationCodeUseCase
    {
        private readonly ICollaboratorsRepository _collaboratorsRepository;

        public ChangeIdentificationCodeUseCase(ICollaboratorsRepository collaboratorsRepository)
        {
            _collaboratorsRepository = collaboratorsRepository;
        }

        public async Task ExecuteAsync(int collaboratorId, string newCode)
        {
            if (!IdentificationCodeValidator.IsCodeFormatValid(newCode))
            {
                throw new BussinessException("O código não atende ao formato de 8 caracteres.");
            }
            string standardizedNewCode = IdentificationCodeValidator.Standardize(newCode);

            var existCode = await _collaboratorsRepository.IsIdentificationCodeUniqueAsync(standardizedNewCode);
            if (existCode)
            {
                throw new BussinessException("Este código ja esta em uso por outro colaborador. Escolha outro");
            }

            var collaborator = await _collaboratorsRepository.GetByIdAsync(collaboratorId);
            if (collaborator == null)
            {
                throw new BussinessException($"Colaborador com Id {collaboratorId} não encontrado");
            }

            collaborator.UpdateIdentificationCode(standardizedNewCode);

            await _collaboratorsRepository.UpdateAsync(collaborator);
        }
    }
}