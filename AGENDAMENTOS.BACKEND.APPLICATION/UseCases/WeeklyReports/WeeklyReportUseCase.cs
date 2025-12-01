using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.DOMAIN.WeeklyReport;

using AGENDAMENTOS.BACKEND.DOMAIN.WeeklyReport;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.WeeklyReports
{
    public class WeeklyReportUseCase
    {
        private IWeeklyRepository _weeklyRepository;

        public WeeklyReportUseCase(IWeeklyRepository weeklyRepository)
        {
            _weeklyRepository = weeklyRepository;
        }

        public async Task<IEnumerable<WeeklyReportDTO>> ExecuteAsync()
        {
            var today = DateTime.Today;

            int daysToLastMonday = (int)today.DayOfWeek - (int)DayOfWeek.Monday;
            if (daysToLastMonday < 0)
            {
                daysToLastMonday += 7;
            }

            var starWeeks = today.AddDays(-daysToLastMonday).AddDays(-7).Date;
            var endWeeks = starWeeks.AddDays(7).AddSeconds(-1);

            return await _weeklyRepository.GetReportAsync(starWeeks, endWeeks);
        }
    }

}