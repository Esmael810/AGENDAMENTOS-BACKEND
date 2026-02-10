using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using AGENDAMENTOS.BACKEND.APPLICATION.Services;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Collaborators;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Schedulings;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Availabilities;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Categories;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.TolerancePoints;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Finalizes;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.CalculeteRules;
using AGENDAMENTOS.BACKEND.APPLICATION.Services.Security;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Municipalities;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Islands;
//using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Holidays;

namespace AGENDAMENTOS.BACKEND.APPLICATION.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {

            services.AddScoped<ISchedulingService, SchedulingService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IAvailabilityService, AvailabilityService>();
            services.AddScoped<ICollaboratorService, CollaboratorService>();
            services.AddScoped<ITolerancePointService, TolerancePointService>();
            services.AddScoped<IValueCalculatorService, ValueCalculatorService>();
            services.AddScoped<ICalculateRuleService, CalculateRuleService>();
            services.AddScoped<ITokenDecoderationService, NoOpTokenDecoderationService>();
            services.AddScoped<IWeeklyReportService, WeeklyReportService>();
            services.AddScoped<IHolidayService, HolidayService>();
            services.AddScoped<IToleraceGenerateService, ToleraceGenerateService>();
            services.AddScoped<IMunicipalityService, MunicipalityService>();
            services.AddScoped<IIslandService, IslandService>();

            // services.AddScoped<IAuthService, AuthService>();

            services.AddScoped<CreateCollaboratorUseCase>();
            services.AddScoped<UpdateCollaboratorUseCase>();
            services.AddScoped<DeleteCollaboratorUseCase>();
            services.AddScoped<GetAllCollaboratorUseCase>();
            services.AddScoped<GetCollaboratorByIdUseCase>();
            services.AddScoped<CollaboratorSummaryUseCase>();
            services.AddScoped<GetCollaboratorLocationUseCase>();

            //services.AddScoped<CreateSchedulingUseCase>();
            services.AddScoped<UpdateSchedulingUseCase>();
            services.AddScoped<DeleteSchedulingUseCase>();
            services.AddScoped<GetAllSchedulingUseCase>();
            services.AddScoped<GetSchedulingByIdUseCase>();

            services.AddScoped<CreateAvailabilityUseCase>();
            services.AddScoped<UpdateAvailabilityUseCase>();
            services.AddScoped<GetAvailabilitiesByCollaboratorUseCase>();
            services.AddScoped<DeleteAvailabilityUseCase>();

            services.AddScoped<GetAllCategoriesUseCase>();
            services.AddScoped<GetCategoryByIdUseCase>();
            services.AddScoped<CreateCategoryUseCase>();
            services.AddScoped<UpdateCategoryUseCase>();

            services.AddScoped<ValueCalculatorService>();

            services.AddScoped<CancelSchedulingUseCase>();
            services.AddScoped<ConfirmAvailabilityUseCase>();
            services.AddScoped<CancelAvailabilityUseCase>();
            services.AddScoped<GetAllAvailabilityUseCase>();

            services.AddScoped<GetAvailablesByDateUSeCase>();

            services.AddScoped<CreateTolerancePointUseCase>();
            services.AddScoped<UpdateTolerancePointUseCase>();
            services.AddScoped<DeleteTolerancePointUseCase>();
            services.AddScoped<GetActiveToleancePointUseCase>();
            services.AddScoped<GetTolerancePointByIdUseCase>();

            services.AddScoped<FinalizeSchedulingUseCase>();

            services.AddScoped<CreateCalculateRuleUseCase>();
            services.AddScoped<GetAllCalculateRuleUseCase>();
            services.AddScoped<GetCalculateRuleByIdUseCase>();
            services.AddScoped<UpdateCalculateRuleUseCase>();

            services.AddScoped<ChangeIdentificationCodeUseCase>();
            services.AddScoped<IdentifyCollaboratorUseCase>();
            services.AddScoped<IdentificationCodeLogoutUseCase>();

            services.AddScoped<GetAllMunicipalitiesUseCase>();

            services.AddScoped<GetAllIslandsUseCase>();

            services.AddScoped<GetMunicipalitiesByIslandUseCase>();

    
            return services;

        }
    }
}