using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace AGENDAMENTOS.BACKEND.APPLICATION.Services
{
    public interface IHolidayService
    {
        Task<string> CheckAndGetObservationAsync(DateTime date, int? municipalityId);
    }
}