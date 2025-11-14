using AGENDAMENTOS.BACKEND.DOMAIN.Collaborators;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using AGENDAMENTOS.BACKEND.DOMAIN.Repositories;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Collaborators
{
    public class UpdateCollaboratorUseCase
    {
        private readonly ICollaboratorsRepository _repository;

        public UpdateCollaboratorUseCase(ICollaboratorsRepository repository)
        {
            _repository = repository;
        }
        /// <summary>
        /// Atualiza um Colaborador existente pelo ID.
        /// </summary>
        /// <param name="id">O ID do Colaborador a ser atualizado</param>
        /// <param name="updatedCollaborator">Os dados atualizados do Colaborador</param>
        /// <returns>Uma tarefa assincrona que representa a operação de atualização.</returns>
        /// <exception cref="KeyNotFoundException">Lançado quando o Colaborador não é encontrado.</exception>

        public async Task ExecuteAsync(UpdateCollaboratorDTO updatedCollaborator)
        {
            var existingCollaborator = await _repository.GetByIdAsync(updatedCollaborator.Id);
            if (existingCollaborator == null)
            {
                throw new DomainNotFoundException<Collaborator>(updatedCollaborator.Id);
            }
            existingCollaborator.Name = updatedCollaborator.Name;
            existingCollaborator.CategoryId = updatedCollaborator.CategoryId;
            existingCollaborator.Email = updatedCollaborator.Email;
            existingCollaborator.Contact = updatedCollaborator.Contact;
            existingCollaborator.Nif = updatedCollaborator.Nif;
            existingCollaborator.MunicipalityId = updatedCollaborator.MunicipalityId;

            await _repository.UpdateAsync(existingCollaborator);
        
        }
        

    }
}