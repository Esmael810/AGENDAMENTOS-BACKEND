using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Enums;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Schedulings
{
    public class SchedulingResponseDTO
    {
        public int Id { get; set; }
        public int CollaboratorId { get; set; }
        public string CollaboratorName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public List<int> AvailabilityId { get; set; } = new List<int>();
        public DateTime? Start { get; set; }
        public DateTime? End { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal CalculatedValue { get; set; }
        public SchedulingsStatus Status { get; set; } = SchedulingsStatus.CONFIRMADO;
    }
}