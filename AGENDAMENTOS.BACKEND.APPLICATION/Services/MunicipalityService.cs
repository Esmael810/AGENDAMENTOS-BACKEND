using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Municipalities;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Services
{
    public class MunicipalityService : IMunicipalityService
    {
        private readonly GetAllMunicipalitiesUseCase _useCase;
        private readonly GetMunicipalitiesByIslandUseCase _getMunicipalitiesByIslandUseCase;

        public MunicipalityService(GetAllMunicipalitiesUseCase useCase, GetMunicipalitiesByIslandUseCase getMunicipalitiesByIslandUseCase)
        {
            _useCase = useCase;
            _getMunicipalitiesByIslandUseCase = getMunicipalitiesByIslandUseCase;
        }
        public async Task<List<MunicipalityResponseDTO>> GetAllAsync()
        {
            return await _useCase.ExecuteAsync();
        }

        public async Task<List<MunicipalityResponseDTO>> GetByIslandIdAsync(int islandId)
        {
            return await _getMunicipalitiesByIslandUseCase.ExecuteAsync(islandId);
        }
    }
}