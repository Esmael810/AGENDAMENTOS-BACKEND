using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Categories;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Categories
{
    public class CreateCategoryUseCase
    {
        private readonly ICategoryRepository _categoryRepository;

        public CreateCategoryUseCase(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<CategoryResponseDTO> ExecuteAsync(CreateCategoryDTO createCategoryDTO)
        {
            var category = new Category
            {
                Name = createCategoryDTO.Name
            };
            var saved = await _categoryRepository.AddAsync(category);

            return new CategoryResponseDTO
            {
                Id = saved.Id,
                Name = saved.Name
            };
        }

    }
}