using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.Services;
using AGENDAMENTOS.BACKEND.DOMAIN.Municipalities;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Municipalities
{
    public class GetMunicipalitiesByIslandUseCase
    {
        private readonly IMunicipalityRepository _municipalityRepository;

        public GetMunicipalitiesByIslandUseCase(IMunicipalityRepository municipalityRepository)
        {
            _municipalityRepository = municipalityRepository;
        }

        public async Task<List<MunicipalityResponseDTO>> ExecuteAsync(int islandId)
        {
            var municipalities = await _municipalityRepository.GetByIslandIdAsync(islandId);
            return municipalities.Select(m => new MunicipalityResponseDTO
            {
                Id = m.Id,
                Name = m.Name
            }).ToList();
        }
    }
}