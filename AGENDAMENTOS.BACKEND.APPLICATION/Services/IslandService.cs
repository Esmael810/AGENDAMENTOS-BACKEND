using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Islands;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Services
{
    public class IslandService : IIslandService
    {
        private readonly GetAllIslandsUseCase _useCase;

        public IslandService(GetAllIslandsUseCase useCase)
        {
            _useCase = useCase;
        }

        public async Task<List<IslandResponseDTO>> GetAllAsync()
        {
            return await _useCase.ExecuteAsync();
        }
    }
}