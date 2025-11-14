using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Collaborators;
using AGENDAMENTOS.BACKEND.DOMAIN.Collaborators;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Services
{
    public class CollaboratorService : ICollaboratorService
    {
        private readonly CreateCollaboratorUseCase _createUseCase;
        private readonly GetAllCollaboratorUseCase _getAllUseCase;
        private readonly GetCollaboratorByIdUseCase _getByIdUseCase;
        private readonly UpdateCollaboratorUseCase _updateUseCase;
        private readonly DeleteCollaboratorUseCase _deleteUseCase;


        public CollaboratorService(
            CreateCollaboratorUseCase createUseCase,
            GetAllCollaboratorUseCase getAllUseCase,
            GetCollaboratorByIdUseCase getByIdUseCase,
            UpdateCollaboratorUseCase updateUseCase,
            DeleteCollaboratorUseCase deleteUseCase)
        {
            _createUseCase = createUseCase;
            _getAllUseCase = getAllUseCase;
            _getByIdUseCase = getByIdUseCase;
            _updateUseCase = updateUseCase;
            _deleteUseCase = deleteUseCase;
        }
        public async Task<CollaboratorResponseDTO> CreateAsync(CreateCollaboratorDTO createCollaboratorDTO)
        {
            
            return await _createUseCase.ExecuteAsync(createCollaboratorDTO);
        }

        public async Task<IEnumerable<CollaboratorResponseDTO>> GetAllAsync()
        {
            return await _getAllUseCase.GetAllAsync();
        }
        
        public async Task<CollaboratorResponseDTO> GetByIdAsync(int id)
        {
            var collaborator = await _getByIdUseCase.GetByIdAsync(id);
            if(collaborator == null)
            {
                throw new DomainNotFoundException<Collaborator>(id);
            }

            return collaborator;
        }

        public async Task UpdateAsync(UpdateCollaboratorDTO updateCollaboratorDTO)
        {
            await _updateUseCase.ExecuteAsync(updateCollaboratorDTO);
        }

        public async Task<bool> DeleteAsync(int id)
        {
           return await _deleteUseCase.ExecuteAsync(id);
        }
    }
}