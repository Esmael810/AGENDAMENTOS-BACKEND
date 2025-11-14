using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Schedulings
{
    public class UpdateSchedulingDTO
    {
        public int Id { get; set; }
        public int SchedulingId { get; set; }
        public int CollaboratorId { get; set; }
        public int AvailabilityId { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public string Status { get; set; } = string.Empty;


    }
}