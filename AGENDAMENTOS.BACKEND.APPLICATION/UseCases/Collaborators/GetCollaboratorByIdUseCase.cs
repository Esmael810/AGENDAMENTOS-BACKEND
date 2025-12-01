using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Collaborators;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using AGENDAMENTOS.BACKEND.DOMAIN.Repositories;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Collaborators
{
    public class GetCollaboratorByIdUseCase
    {
        private readonly ICollaboratorsRepository _repository;

        public GetCollaboratorByIdUseCase(ICollaboratorsRepository repository)
        {
            _repository = repository;
        }
        /// <summary>
        /// Obetém um Colaborador pelo ID.
        /// </summary>
        /// <param name="id"> O ID do Colaborador a ser obtido</param>
        /// <returns> Um DTO de Colaboradores</returns>
        public async Task<CollaboratorResponseDTO?> GetByIdAsync(int id)
        {
            var collaborator = await _repository.GetByIdAsync(id);
            if (collaborator == null)
            {
                throw new DomainNotFoundException<Collaborator>(id);
            }
            return new CollaboratorResponseDTO
            {
                Id = collaborator.Id,
                Name = collaborator.Name,
                Category = collaborator.Category.Name,
                Contact = collaborator.Contact,
                Nif = collaborator.Nif,
                Email = collaborator.Email,
                MunicipalityId = collaborator.MunicipalityId,
                IslandId = collaborator.IslandId,
                IdentificationCode = collaborator.IdentificationCode

            };
        }

    }
}