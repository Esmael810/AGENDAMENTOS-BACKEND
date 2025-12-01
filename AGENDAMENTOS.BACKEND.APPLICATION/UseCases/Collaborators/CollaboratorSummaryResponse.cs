using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Collaborators
{
    public class CollaboratorSummaryResponse
    {
        public int ReservedShiftsCount { get; set; }
        public int CompletedShiftsCount { get; set; }
        public decimal ResevedShiftsTotalValue { get; set; } = 0.0m;
        public decimal CompletedShiftsTotalvalue { get; set; } = 0.0m;

        public int Turno8hCount { get; set; }
        public int Turno6hCount { get; set; }
        public int Turno4hCount { get; set; }
        public int Turno2hCount { get; set; }

        public decimal Sub15DayTotal { get; set; }
        public decimal Sub20NightTotal { get; set; }
        public decimal Sub200HolidayDayTimeTotal { get; set; }
        public decimal Sub220HolidayNightTotal { get; set; }
    }
}