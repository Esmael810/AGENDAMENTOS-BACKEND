using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Repositories;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Collaborators
{
    public class GetAllCollaboratorUseCase
    {
        private readonly ICollaboratorsRepository _repository;

        public GetAllCollaboratorUseCase(ICollaboratorsRepository repository)
        {
            _repository = repository;
        }
        /// <summary>
        /// Obtém todos os colaboradores.
        /// </summary>
        /// <returns> Uma lista de DTOs de Colaboradores.</returns>
        public async Task<IEnumerable<CollaboratorResponseDTO>> GetAllAsync()
        {
            var collaborator = await _repository.GetAllAsync();
            return collaborator.Select(c => new CollaboratorResponseDTO
            {
                Id = c.Id,
                Name = c.Name,
                Category = c.Category.Name,
                Email = c.Email,
                Contact = c.Contact,
                Nif = c.Nif,
                MunicipalityId = c.MunicipalityId,
                Municipality = c.Municipality.Name, 
                IslandId = c.IslandId,
                Island = c.Municipality.Island.Name,
                IdentificationCode = c.IdentificationCode

            });
        }

    }
}