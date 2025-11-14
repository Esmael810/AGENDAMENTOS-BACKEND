using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Categories;
using AGENDAMENTOS.BACKEND.DOMAIN.Categories;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Services
{

    public interface ICategoryService
    {
        Task<IEnumerable<CategoryResponseDTO?>> GetAllAsync();

        Task<CategoryResponseDTO?> GetByIdAsync(int id);

        Task<CategoryResponseDTO> CreateAsync(CreateCategoryDTO createCategoryDTO);

        Task UpdateAsync(int id, UpdateCategoryDTO updateCategoryDTO);
    }
}
