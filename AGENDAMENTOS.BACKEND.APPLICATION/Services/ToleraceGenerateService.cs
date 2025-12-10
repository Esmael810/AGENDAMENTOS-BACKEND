using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.ToleracePoints;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Services
{
    public class ToleraceGenerateService : IToleraceGenerateService
    {
        private readonly ITolerancePointRepository _tolerancePointRepository;

        public ToleraceGenerateService(ITolerancePointRepository tolerancePointRepository)
        {
            _tolerancePointRepository = tolerancePointRepository;
        }

        public async Task<string> CheckAndGetObservationAsync(DateTime start, DateTime end, int? islandId, int? municipalityId)
        {
            var toleraces = await _tolerancePointRepository.GetActivePeriodAsync(start.Date, end.Date, municipalityId, islandId);

            if (!toleraces.Any())
            {
                return string.Empty;
            }

            foreach (var tolerance in toleraces)
            {
                DateTime toleranceStart = tolerance.Date.Date.Add(tolerance.StartTime);
                DateTime toleranceEnd = tolerance.Date.Date.Add(tolerance.EndTime);

                if (tolerance.EndTime < tolerance.StartTime)
                {
                    toleranceEnd = toleranceEnd.AddDays(1);
                }

                if (start < toleranceEnd && end > toleranceStart)
                {
                    return $"Trabalho realizado no periodo em que houve tolerância de ponto: {tolerance.Name}";
                }
            }
            return string.Empty;
        }
    }
}