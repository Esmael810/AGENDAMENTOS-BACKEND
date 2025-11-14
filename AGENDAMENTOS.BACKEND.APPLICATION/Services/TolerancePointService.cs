using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.TolerancePoints;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Services
{
    public class TolerancePointService : ITolerancePointService
    {
        private readonly CreateTolerancePointUseCase _createUseCase;
        private readonly UpdateTolerancePointUseCase _updateUseCase;
        private readonly DeleteTolerancePointUseCase _deleteUseCase;
        private readonly GetActiveToleancePointUseCase _getActiveUseCase;
        private readonly GetTolerancePointByIdUseCase _getByIdUseCase;

        public TolerancePointService(CreateTolerancePointUseCase createUseCase, UpdateTolerancePointUseCase updateUseCase, DeleteTolerancePointUseCase deleteUseCase, GetActiveToleancePointUseCase getActiveUseCase, GetTolerancePointByIdUseCase getByIdUseCase)
        {
            _createUseCase = createUseCase;
            _updateUseCase = updateUseCase;
            _deleteUseCase = deleteUseCase;
            _getActiveUseCase = getActiveUseCase;
            _getByIdUseCase = getByIdUseCase;
        }

        public async Task<ToleranceResponseDTO> CreateAsync(CreateTolerancePointDTO createTolerancePointDTO)
        {
           return await _createUseCase.ExecuteAsync(createTolerancePointDTO);
        }

        public async Task<IEnumerable<ToleranceResponseDTO>> GetActivePeriodAsync(DateTime start, DateTime end, int? islandId = null, int? municipalityId = null)
        {
            var result = await _getActiveUseCase.ExecuteAsync(start, end, islandId, municipalityId);
            return result;
        }

        public async Task UpdateAsync(UpdateTolerancePointDTO updateTolerancePointDTO)
        {
            await _updateUseCase.ExecuteAsync(updateTolerancePointDTO);
        }

        public async Task<ToleranceResponseDTO> GetByIdAsync(int id)
        {
            return await _getByIdUseCase.ExecuteAsync(id);
        }


        public async Task<bool> DeleteAsync(int id)
        {
            await _deleteUseCase.ExecuteAsync(id);

            return true;
        }

    }
}