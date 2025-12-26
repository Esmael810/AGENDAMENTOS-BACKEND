using System.Data.Common;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Collaborators;
using AGENDAMENTOS.BACKEND.DOMAIN.Categories;
using AGENDAMENTOS.BACKEND.DOMAIN.Collaborators;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using AGENDAMENTOS.BACKEND.DOMAIN.Repositories;


namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases
{
    public class CreateCollaboratorUseCase
    {
        private readonly ICollaboratorsRepository _collaboratorRepository;
        private readonly ICategoryRepository _categoryRepository;
        public CreateCollaboratorUseCase(ICollaboratorsRepository collaboratorsRepository, ICategoryRepository categoryRepository)
        {
            _collaboratorRepository = collaboratorsRepository;
            _categoryRepository = categoryRepository;
        }
        public async Task<CollaboratorResponseDTO> ExecuteAsync(CreateCollaboratorDTO collaboratorDTO)
        {
            collaboratorDTO.IdentificationCode = collaboratorDTO.IdentificationCode.ToUpper();


            var isDuplicad = await _collaboratorRepository.IsIdentificationCodeUniqueAsync(collaboratorDTO.IdentificationCode);
            if (isDuplicad)
            {
                throw new BussinessException("Este codigo já esta em uso por um outro colaborador.");
            }

            var category = await _categoryRepository.GetByIdAsync(collaboratorDTO.CategoryId);
            if (category == null)
            {
                throw new DomainNotFoundException<Collaborator>(collaboratorDTO.CategoryId);
            }

            var collaborator = new Collaborator
            {
                Name = collaboratorDTO.Name,
                CategoryId = category.Id,
                Category = category,
                Email = collaboratorDTO.Email,
                Contact = collaboratorDTO.Contact,
                Nif = collaboratorDTO.Nif,
                MunicipalityId = collaboratorDTO.MunicipalityId,
                IslandId = collaboratorDTO.IslandId,

            };
            collaborator.UpdateIdentificationCode(collaboratorDTO.IdentificationCode);

            await _collaboratorRepository.AddAsync(collaborator);

            return new CollaboratorResponseDTO
            {
                Id = collaborator.Id,
                Name = collaborator.Name,
                Category = collaborator.Category.Name,
                Email = collaborator.Email,
                Contact = collaborator.Contact,
                Nif = collaborator.Nif,
                MunicipalityId = collaborator.MunicipalityId,
                IslandId = collaborator.IslandId,
                IdentificationCode = collaborator.IdentificationCode

            };
        }
    }
}