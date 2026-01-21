using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Islands;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Islands
{
    public class GetAllIslandsUseCase
    {
        private readonly IIslandRepository _islandRepository;

        public GetAllIslandsUseCase(IIslandRepository islandRepository)
        {
            _islandRepository = islandRepository;
        }
        public async Task<List<IslandResponseDTO>> ExecuteAsync()
        {
            var island = await _islandRepository.GetAllAsync();
            return island.Select(i => new IslandResponseDTO
            {
                Id = i.Id,
                Name = i.Name
            }).ToList();
        }
    }
}