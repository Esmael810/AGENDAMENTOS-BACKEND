using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.WeeklyReport;

namespace AGENDAMENTOS.BACKEND.APPLICATION.DOMAIN.WeeklyReport
{
    public class WeeklyReportDTO
    {
        public int CollaboratorId { get; set; }
        public string CollaboratorName { get; set; } = string.Empty;
        public string CollaboratorEmail { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public int CompletedShifts { get; set; }
        public int ReservedShifts { get; set; }
        public double TotalHours { get; set; }
        public decimal TotalValue { get; set; }

        public IEnumerable<SchedulingsDetailsDTO> SchedulingsDetails { get; set; } = new List<SchedulingsDetailsDTO>();
    }
}