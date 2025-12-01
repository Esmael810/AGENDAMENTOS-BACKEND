using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.Validators.Collaborators;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using AGENDAMENTOS.BACKEND.DOMAIN.Repositories;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Collaborators
{
    public class IdentifyCollaboratorUseCase
    {
        private readonly ICollaboratorsRepository _collaboratorsRepository;

        public IdentifyCollaboratorUseCase(ICollaboratorsRepository collaboratorsRepository)
        {
            _collaboratorsRepository = collaboratorsRepository;
        }

        public async Task<IdentifyCollaboratorResponse> ExecuteAsync(IdentifyCollaboratorRequest request)
        {
            string standardizedCode = IdentificationCodeValidator.Standardize(request.IdentificationCode);

            if (!IdentificationCodeValidator.IsCodeFormatValid(standardizedCode))
            {
                throw new BussinessException("Código de identificação invalido. Não atende ao formato de 8 caracteres.");
            }

            var collaborator = await _collaboratorsRepository.GetByIdentificationCodeAsync(standardizedCode);
            if (collaborator == null)
            {
                throw new BussinessException("Código de Identificação do acesso inválido.");
            }
            return new IdentifyCollaboratorResponse
            {
                CollaboratorId = collaborator.Id,
                CollaboratorName = collaborator.Name
            };
        }
    }
}