using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.DOMAIN.Constants
{
    public static class SchedulingConstants
    {
        public const int NightShiftStartHour = 22;
        public const int NightShiftEndHour = 6;

        public const int MinimumHoursToUpdate = 24;
        public const int MinimumHoursForCreationScheduling = 0;
    }
}