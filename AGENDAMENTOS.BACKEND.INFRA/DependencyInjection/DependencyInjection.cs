using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Availabilities;
using AGENDAMENTOS.BACKEND.DOMAIN.CalculateRules;
using AGENDAMENTOS.BACKEND.DOMAIN.Categories;
using AGENDAMENTOS.BACKEND.DOMAIN.Holidays;
using AGENDAMENTOS.BACKEND.DOMAIN.Islands;
using AGENDAMENTOS.BACKEND.DOMAIN.Municipalities;
using AGENDAMENTOS.BACKEND.DOMAIN.Repositories;
using AGENDAMENTOS.BACKEND.DOMAIN.Schedulings;
using AGENDAMENTOS.BACKEND.DOMAIN.ToleracePoints;
using AGENDAMENTOS.BACKEND.INFRA.Database.Contexts;
using AGENDAMENTOS.BACKEND.INFRA.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace AGENDAMENTOS.BACKEND.INFRA.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<AgendamentoContext>(options => options.UseNpgsql(connectionString));

            services.AddScoped<ICollaboratorsRepository, CollaboratorsRepository>();
            services.AddScoped<IAvailabilityRepository, AvailabilityRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<ISchedulingRepository, SchedulingRepositry>();
            services.AddScoped<IHolidayRepository, HolidayRepository>();
            services.AddScoped<ICalculateRuleRepository, CalculateRuleRepository>();
            services.AddScoped<ITolerancePointRepository, TolerancePointRepository>();
            services.AddScoped<IIslandRepository, IslandRepository>();
            services.AddScoped<IMunicipalityRepository, MunicipalityRepository>();


            return services;
        }
    }
}