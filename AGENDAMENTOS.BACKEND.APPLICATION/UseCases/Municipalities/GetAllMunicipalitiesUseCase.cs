using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Municipalities;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Municipalities
{
    public class GetAllMunicipalitiesUseCase
    {
        private readonly IMunicipalityRepository _municipalityRepository;

        public GetAllMunicipalitiesUseCase(IMunicipalityRepository municipalityRepository)
        {
            _municipalityRepository = municipalityRepository;
        }

        public async Task<List<MunicipalityResponseDTO>> ExecuteAsync()
        {
            var municipalities = await _municipalityRepository.GetAllAsync();

            return municipalities.Select(m => new MunicipalityResponseDTO
            {
                Id = m.Id,
                Name = m.Name
            }).ToList();
        }
    }
}