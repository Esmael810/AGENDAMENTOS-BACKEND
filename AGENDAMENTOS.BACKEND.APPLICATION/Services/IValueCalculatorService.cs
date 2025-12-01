using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.Services.ResumTable;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.TolerancePoints;
using AGENDAMENTOS.BACKEND.DOMAIN.Categories;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Services
{
    public interface IValueCalculatorService
    {
        Task<decimal> CalculateAsync(Category category, decimal durationHours, DateTime start, DateTime end, int municipalityId, IEnumerable<ToleranceResponseDTO> activeTolerances);

        Task<CalculationDetailResponse> CalculateDetailAsync(Category category, decimal durationHours, DateTime start, DateTime end, int municipalityId, IEnumerable<ToleranceResponseDTO> activeTolerances);

    }
}