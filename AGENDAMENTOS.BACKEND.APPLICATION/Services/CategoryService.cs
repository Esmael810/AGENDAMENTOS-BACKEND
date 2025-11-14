using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Categories;
using AGENDAMENTOS.BACKEND.DOMAIN.Categories;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly GetAllCategoriesUseCase _getAllCategoriesUseCase;
        private readonly GetCategoryByIdUseCase _getCategoryByIdUseCase;
        private readonly CreateCategoryUseCase _createCategoryUseCase;
        private readonly UpdateCategoryUseCase _updateCategoryUseCase;

        public CategoryService(GetAllCategoriesUseCase getAllCategoriesUseCase, GetCategoryByIdUseCase getCategoryByIdUseCase, CreateCategoryUseCase createCategoryUseCase, UpdateCategoryUseCase updateCategoryUseCase)
        {
            _getAllCategoriesUseCase = getAllCategoriesUseCase;
            _getCategoryByIdUseCase = getCategoryByIdUseCase;
            _createCategoryUseCase = createCategoryUseCase;
            _updateCategoryUseCase = updateCategoryUseCase;
        }
        public async Task<IEnumerable<CategoryResponseDTO?>> GetAllAsync()
        {
            return await _getAllCategoriesUseCase.GetAllAsync();
        }

        public async Task<CategoryResponseDTO?> GetByIdAsync(int id)
        {
            return await _getCategoryByIdUseCase.GetByIdAsync(id);
        }

        public async Task<CategoryResponseDTO> CreateAsync(CreateCategoryDTO createCategoryDTO)
        {
            return await _createCategoryUseCase.ExecuteAsync(createCategoryDTO);
        }

        public async Task UpdateAsync(int id, UpdateCategoryDTO updateCategoryDTO)
        {
            await _updateCategoryUseCase.ExecuteAsync(id, updateCategoryDTO);
        }

        
        
    }
}