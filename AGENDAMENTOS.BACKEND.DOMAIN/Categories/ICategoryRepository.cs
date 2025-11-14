using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.DOMAIN.Categories
{
    public interface ICategoryRepository
    {
        //Task<Category?> GetByNameAsync(string name);
        Task<Category?> GetByIdAsync(int id);
        Task<IEnumerable<Category>> GetAllAsync();
        Task<Category> AddAsync(Category category);

        Task<Category> UpdateAsync(Category category);

    }
}