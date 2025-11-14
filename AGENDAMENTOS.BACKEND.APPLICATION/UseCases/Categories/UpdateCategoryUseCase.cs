using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Categories;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Categories
{
    public class UpdateCategoryUseCase
    {
        private readonly ICategoryRepository _categoryRepository;

        public UpdateCategoryUseCase(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task ExecuteAsync(int id, UpdateCategoryDTO updateCategoryDTO)
        {
            var existing = await _categoryRepository.GetByIdAsync(id);
            if (existing == null)
            {
                throw new DomainNotFoundException<Category>(id);
            }
            existing.Name = updateCategoryDTO.Name;

            await _categoryRepository.UpdateAsync(existing);  

        }
    }
}