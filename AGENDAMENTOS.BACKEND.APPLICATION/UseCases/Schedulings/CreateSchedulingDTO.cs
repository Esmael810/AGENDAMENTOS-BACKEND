using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Schedulings
{
    public class CreateSchedulingDTO
    {
        public int CollaboratorId { get; set; }
        public List<int> AvailabilityId { get; set; } = new List<int>();
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
       
    }
}