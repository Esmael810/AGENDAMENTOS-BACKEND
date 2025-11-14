using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Categories;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using AGENDAMENTOS.BACKEND.DOMAIN.Repositories;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Categories
{
    public class GetCategoryByIdUseCase
    {
        private readonly ICategoryRepository _categoryRepositor;

        public GetCategoryByIdUseCase(ICategoryRepository categoryRepository)
        {
            _categoryRepositor = categoryRepository;
        }

        public async Task<CategoryResponseDTO?> GetByIdAsync(int id)
        {
            var category = await _categoryRepositor.GetByIdAsync(id);
            if (category == null)
            {
                throw new DomainNotFoundException<Category>(id);
            }
            return new CategoryResponseDTO
            {
                Id = category.Id,
                Name = category.Name,
            
            };
        }

    }
}