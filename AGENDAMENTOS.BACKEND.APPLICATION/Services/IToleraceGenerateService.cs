using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Services
{
    public interface IToleraceGenerateService
    {
        Task<string> CheckAndGetObservationAsync(DateTime start, DateTime end, int? islalandId, int? municipalityId);
    }
}