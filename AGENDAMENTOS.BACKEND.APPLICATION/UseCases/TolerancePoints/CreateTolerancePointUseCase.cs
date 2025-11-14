using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using AGENDAMENTOS.BACKEND.DOMAIN.Islands;
using AGENDAMENTOS.BACKEND.DOMAIN.Municipalities;
using AGENDAMENTOS.BACKEND.DOMAIN.ToleracePoints;
using AGENDAMENTOS.BACKEND.DOMAIN.TolerecePoints;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.TolerancePoints
{
    public class CreateTolerancePointUseCase
    {
        private readonly ITolerancePointRepository
        _tolerancePointRepository;

        private readonly IIslandRepository _islandRepository;
        private readonly IMunicipalityRepository _municipalityRepository;
        public CreateTolerancePointUseCase(ITolerancePointRepository tolerancePointRepository, IIslandRepository islandRepository, IMunicipalityRepository municipalityRepository)
        {
            _tolerancePointRepository = tolerancePointRepository;
            _islandRepository = islandRepository;
            _municipalityRepository = municipalityRepository;
        }
        public async Task<ToleranceResponseDTO> ExecuteAsync(CreateTolerancePointDTO createTolerancePointUseCaseDTO)
        {
            if (createTolerancePointUseCaseDTO.IslandId.HasValue)
            {
                var islandExist = await _islandRepository.GetByIdAsync(createTolerancePointUseCaseDTO.IslandId.Value);

                if (islandExist == null)
                {
                    throw new BussinessException("ID Inválido");
                }

            }

            if (createTolerancePointUseCaseDTO.MunicipalityId.HasValue)
            {
                var municipalExits = await _municipalityRepository.GetByIdAsync(createTolerancePointUseCaseDTO.MunicipalityId.Value);

                if (municipalExits == null)
                {
                    throw new BussinessException("ID Invalido.");
                }
            }

            var tolerance = new TolerancePoint(

            createTolerancePointUseCaseDTO.Name,
            createTolerancePointUseCaseDTO.Date,
            createTolerancePointUseCaseDTO.StartTime,
            createTolerancePointUseCaseDTO.EndTime,
            createTolerancePointUseCaseDTO.Type!.Value,
            createTolerancePointUseCaseDTO.IslandId,
            createTolerancePointUseCaseDTO.MunicipalityId

            );
            await _tolerancePointRepository.AddAsync(tolerance);

            return new ToleranceResponseDTO
            {
                Id = tolerance.Id,
                Name = tolerance.Name,
                Date = tolerance.Date,
                StartTime = tolerance.StartTime,
                EndTime = tolerance.EndTime,
                Type = tolerance.Type,
                IslandId = tolerance.IslandId,
                MunicipalityId = tolerance.MunicipalityId
            };
        }

    }
}