using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.DOMAIN.WeeklyReport
{
    public class SchedulingsDetailsDTO
    {
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal CalculatedValue { get; set; }
        public string Observations { get; set; } = string.Empty;

    }
}