using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Repositories;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Collaborators
{
    public class GetCollaboratorLocationUseCase
    {
        private readonly ICollaboratorsRepository _collaboratorsRepository;
        public GetCollaboratorLocationUseCase(ICollaboratorsRepository collaboratorsRepository)
        {
            _collaboratorsRepository = collaboratorsRepository;
        }

        public async Task<(int? islandId, int? municipalityId)> ExecuteAsync(int collaboratorId)
        {
            var locationId = await _collaboratorsRepository.GetLocationByIdAsync(collaboratorId);

            return locationId;
        }
        
    }
}