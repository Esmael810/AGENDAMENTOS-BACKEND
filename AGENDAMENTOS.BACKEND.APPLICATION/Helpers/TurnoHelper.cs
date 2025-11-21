using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Constants;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Helpers
{
    public static class TurnoHelper
    {
        public static readonly List<(TimeSpan Start, TimeSpan End, string Description)> WorkPeriods = new()
        {
            (new TimeSpan(SchedulingConstants.NightShiftStartHour,0, 0), new TimeSpan(SchedulingConstants.NightShiftEndHour,0, 0), "Turno Noturno"),

            (new TimeSpan(SchedulingConstants.NightShiftStartHour, 0, 0), new TimeSpan(SchedulingConstants.NightShiftStartHour, 0, 0), "Turno Diurno")
         };

        public static string DetermineShift(DateTime dateTime)
        {
            var hours = dateTime.TimeOfDay;

            foreach (var period in WorkPeriods)
            {
                var end = period.End <= period.Start ? period.End.Add(new TimeSpan(24, 0, 0)) : period.End;
                var adjustedHora = hours < period.Start ? hours.Add(new TimeSpan(24, 0, 0)) : hours;

                if (adjustedHora >= period.Start && adjustedHora < end)
                {
                    return period.Description;
                }
            }
            return "Turno desconhecido";
        }
    }
}
