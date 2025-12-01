using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.Validators.Collaborators;
using AGENDAMENTOS.BACKEND.DOMAIN.Enums;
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

            if (!createTolerancePointUseCaseDTO.Type.HasValue)
            {
                throw new BussinessException("O tipo de tolerancia é obrigatorio.");
            }

            var toleranceType = createTolerancePointUseCaseDTO.Type.Value;

            if (createTolerancePointUseCaseDTO.StartTime >= createTolerancePointUseCaseDTO.EndTime)
            {
                throw new BussinessException("A hora de início deve ser anterior à hora de fim.");
            }
            if (toleranceType == ToleranceType.NACIONAL)
            {
                if (createTolerancePointUseCaseDTO.IslandId.HasValue || createTolerancePointUseCaseDTO.MunicipalityId.HasValue)
                {
                    throw new BussinessException("Uma tolerância NACIONAL abrange todo o territorio, não pode ser associada a uma ilha ou nem a um Municipio especifico.");
                }
            }
            if (toleranceType == ToleranceType.ISLAND)
            {
                if (!createTolerancePointUseCaseDTO.IslandId.HasValue)
                {
                    throw new BussinessException("Uma tolerancia que abrange toda a ilha requer a identificação da ilha.");
                }

                if (createTolerancePointUseCaseDTO.MunicipalityId.HasValue)
                {
                    throw new BussinessException("O tipo de tolerancia quando é para uma ilha em espefifico, não necessita de identificar o Municipio.");
                }
            }

            /* if (toleranceType == ToleranceType.ISLAND && !createTolerancePointUseCaseDTO.MunicipalityId.HasValue)
             {
                 throw new BussinessException("O tipo de tolerância para uma ilha requer a idenntificação da Ilha.");
             }

             if (toleranceType == ToleranceType.MUNICIPALITY && !createTolerancePointUseCaseDTO.MunicipalityId.HasValue)
             {
                 throw new BussinessException("O tipo de tolerância para um para um municipio requer a identificação do Municipio.");
             }*/

            if (toleranceType == ToleranceType.MUNICIPALITY)
            {

                if (!createTolerancePointUseCaseDTO.MunicipalityId.HasValue)
                {
                    throw new BussinessException("O tipo de tolerância Municipal requer  a identicificao do Municipio.");
                }

                if (!createTolerancePointUseCaseDTO.IslandId.HasValue)
                {
                    throw new BussinessException("O tipo de tolerância Municipal requer também a identificação da Ilha.");
                }
            }

            if (createTolerancePointUseCaseDTO.IslandId.HasValue)
            {
                var islandExist = await _islandRepository.GetByIdAsync(createTolerancePointUseCaseDTO.IslandId.Value);

                if (islandExist == null)
                {
                    throw new BussinessException("Ilha Inválido, Ilha especificada não existe.");
                }
            }

            if (createTolerancePointUseCaseDTO.MunicipalityId.HasValue)
            {
                var municipalExist = await _municipalityRepository.GetByIdAsync(createTolerancePointUseCaseDTO.MunicipalityId.Value);

                if (municipalExist == null)
                {
                    throw new BussinessException("Municipio Inválido, Municipio não existe.");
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