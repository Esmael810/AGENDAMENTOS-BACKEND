using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Enums;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.TolerancePoints
{
    public class ToleranceResponseDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public ToleranceType Type { get; set; }
        public int? IslandId { get; set; }
        public int? MunicipalityId { get; set; }


    } 
      
}