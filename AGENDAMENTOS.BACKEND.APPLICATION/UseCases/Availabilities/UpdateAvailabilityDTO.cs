using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Availabilities
{
    public class UpdateAvailabilityDTO
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public bool IsAvailability { get; set; }
    }
}