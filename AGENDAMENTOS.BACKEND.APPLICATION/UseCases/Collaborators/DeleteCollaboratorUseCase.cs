using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Collaborators;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using AGENDAMENTOS.BACKEND.DOMAIN.Repositories;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Collaborators
{
    public class DeleteCollaboratorUseCase
    {
        private readonly ICollaboratorsRepository _repository;

        public DeleteCollaboratorUseCase(ICollaboratorsRepository repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Deleta um Colaborador existente pelo ID. 
        /// </summary>
        /// <param name="id">O ID do Colaborador a ser deletado.</param>
        /// <returns> Uma tarefa assincrona que representa a operação de deleção.</returns>
        /// <exception cref="KeyNotFoundException"> Lançado quando o colaborador não é encontrado.</exception>
        public async Task<bool> ExecuteAsync(int id)
        {
            var existingCollaborator = await _repository.GetByIdAsync(id);
            if (existingCollaborator == null)
            {
                throw new DomainNotFoundException<Collaborator>(id);
            }
            await _repository.DeleteAsync(id);
            return true;
        }
         
        

    }
}