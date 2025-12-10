using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.DOMAIN.WeeklyReport;


namespace AGENDAMENTOS.BACKEND.DOMAIN.WeeklyReport
{
    public interface IWeeklyRepository
    {
        Task<IEnumerable<WeeklyReportDTO>> GetReportAsync(DateTime start, DateTime end);
    }
}