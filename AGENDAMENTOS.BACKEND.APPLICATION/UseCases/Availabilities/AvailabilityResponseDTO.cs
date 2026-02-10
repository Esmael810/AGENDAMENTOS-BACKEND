using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Enums;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Availabilities
{
    public class AvailabilityResponseDTO
    {
        public int Id { get; set; }
        public int CollaboratorId { get; set; }
        public string CollaboratorName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
        public bool IsAvailability { get; set; }
        public AvailabilityStatus Status { get; set; }
        public string Description { get; set; } = string.Empty;

    }
}