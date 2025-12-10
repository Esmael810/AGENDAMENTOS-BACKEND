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
        private readonly ChangeIdentificationCodeUseCase _changeUseCase;
        private readonly IdentifyCollaboratorUseCase _identifyCollaboratorUseCase;
        private readonly CollaboratorSummaryUseCase _collaboratorSummaryUseCase;
        private readonly IdentificationCodeLogoutUseCase _logoutUseCase;
        private readonly GetCollaboratorLocationUseCase _locationUseCase;


        // private readonly AccessCalendarUseCase _calendarUseCase;


        public CollaboratorService(
            CreateCollaboratorUseCase createUseCase,
            GetAllCollaboratorUseCase getAllUseCase,
            GetCollaboratorByIdUseCase getByIdUseCase,
            UpdateCollaboratorUseCase updateUseCase,
            DeleteCollaboratorUseCase deleteUseCase,
            ChangeIdentificationCodeUseCase changeUseCase,
            // AccessCalendarUseCase calendarUseCase,
            IdentifyCollaboratorUseCase identifyCollaboratorUseCase,
            CollaboratorSummaryUseCase collaboratorSummaryUseCase, IdentificationCodeLogoutUseCase logoutUseCase,
            GetCollaboratorLocationUseCase locationUseCase
            )
        {
            _createUseCase = createUseCase;
            _getAllUseCase = getAllUseCase;
            _getByIdUseCase = getByIdUseCase;
            _updateUseCase = updateUseCase;
            _deleteUseCase = deleteUseCase;
            _changeUseCase = changeUseCase;
            // _calendarUseCase = calendarUseCase;
            _identifyCollaboratorUseCase = identifyCollaboratorUseCase;
            _collaboratorSummaryUseCase = collaboratorSummaryUseCase;
            _logoutUseCase = logoutUseCase;
            _locationUseCase = locationUseCase;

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
            if (collaborator == null)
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

        public async Task ChangeIdentificationCode(int collaboratorId, string newCode)
        {
            await _changeUseCase.ExecuteAsync(collaboratorId, newCode);
        }

        public async Task<IdentifyCollaboratorResponse> IdentifyAsync(IdentifyCollaboratorRequest request)
        {
            return await _identifyCollaboratorUseCase.ExecuteAsync(request);
        }

        public async Task<CollaboratorSummaryResponse> GetCollaboratorSummaryAsync(string collaboratorIdString)
        {
            if (!int.TryParse(collaboratorIdString, out int collaboratorId))
            {
                throw new BussinessException("O identificador do colaborador é inválido.");
            }
            return await _collaboratorSummaryUseCase.ExecuteAsync(collaboratorId);
        }

        public async Task LogoutAsync(string token)
        {
            await _logoutUseCase.ExecuteAsync(token);
        }

        public async Task<(int? islandId, int? municipalityId)> GetLocationAsync(int collaboratorId)
        {
            return await _locationUseCase.ExecuteAsync(collaboratorId);
        }




        /*  public async Task<CollaboratorAccessResponseDTO> AccessCalendar(string code)
       {
           return await _calendarUseCase.ExecuteAsync(code);
       }*/
    }
}