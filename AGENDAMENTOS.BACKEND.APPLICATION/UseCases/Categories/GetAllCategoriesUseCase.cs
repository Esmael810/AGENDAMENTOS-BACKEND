using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Collaborators;
using AGENDAMENTOS.BACKEND.DOMAIN.Categories;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Categories
{
    public class GetAllCategoriesUseCase
    {
        private readonly ICategoryRepository _categoryRepository;
        public GetAllCategoriesUseCase(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        public async Task<IEnumerable<CategoryResponseDTO?>> GetAllAsync()
        {
            var category = await _categoryRepository.GetAllAsync();



            return category.Select(c => new CategoryResponseDTO
            {
                Id = c.Id,
                Name = c.Name,
               // DailyBaseValue = c.DailyBaseValue,
                //DayBaseTime = c.DayBaseTime,
               // NightlyBasePrice = c.NightlyBasePrice,
                //HolidayBasePrice = c.HolidayBasePrice,
                //BasePriceHolidayNight = c.BasePriceHolidayNight,
               /* Collaborators = c.Collaborators?.Select(co => new CollaboratorResponseDTO
                {
                    Id = co.Id,
                    Name = co.Name,
                    Category = co.Category.Name,
                    Email = co.Email,
                    Contact = co.Contact
                })
                .ToList(),*/
            });
        }

    }
}