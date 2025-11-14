using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Availabilities;

namespace AGENDAMENTOS.BACKEND.DOMAIN.Schedulings
{
    public class SchedulingAvailability
    {
        public int SchedulingId { get; set; }
        public Scheduling Scheduling { get; set; } = null!;

        public int AvailabilityId { get; set; }
        public Availability Availability { get; set; } = null!;
    }
}