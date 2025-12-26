using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.Services.Security;
using AGENDAMENTOS.BACKEND.DOMAIN.Categories;
using AGENDAMENTOS.BACKEND.INFRA.Database.Contexts;
using AGENDAMENTOS.BACKEND.INFRA.Security;
using Microsoft.EntityFrameworkCore;

namespace AGENDAMENTOS.BACKEND.INFRA.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AgendamentoContext _context;
        private readonly IDataEncryptionService _dataEncryptionService;
        public CategoryRepository(AgendamentoContext context, IDataEncryptionService dataEncryptionService)
        {
            _context = context;
            _dataEncryptionService = dataEncryptionService;
        }

        /* public async Task<Category?> GetByNameAsync(string name)
         {
             return await _context.Categories
             .FirstOrDefaultAsync(c => c.Name == name);
         }*/
        public async Task<Category?> GetByIdAsync(int id)
        {
            var category = await _context.Categories
            .Include(c => c.Collaborators)
            .FirstOrDefaultAsync(c => c.Id == id);

            if (category != null)
            {
                //DecryptCategory(category);
            }

            return category;

        }
        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            var categories = await _context.Categories
            .Include(c => c.Collaborators)
            .ToListAsync();

            foreach (var c in categories)
            {
                //DecryptCategory(c);
            }
            return categories;
        }

        //private void DecryptCategory () { }

        public async Task<Category> AddAsync(Category category)
        {
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return category;
        }

        public async Task<Category> UpdateAsync(Category category)
        {
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
            return category;
        }

    }
}