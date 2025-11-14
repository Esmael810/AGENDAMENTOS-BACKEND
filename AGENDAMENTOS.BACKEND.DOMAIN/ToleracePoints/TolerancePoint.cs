using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Enums;
using AGENDAMENTOS.BACKEND.DOMAIN.Islands;
using AGENDAMENTOS.BACKEND.DOMAIN.Municipalities;

namespace AGENDAMENTOS.BACKEND.DOMAIN.TolerecePoints
{
    public class TolerancePoint
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public ToleranceType Type { get; set; }

        public int? IslandId { get; set; }
        public Island? Island { get; set; }
        public int? MunicipalityId { get; set; }
        public Municipality? Municipality { get; set; }

        public TolerancePoint() { }

        public TolerancePoint(string name, DateTime date, TimeSpan start, TimeSpan end, ToleranceType type, int? islandId = null, int? municipalityId = null)
        {
            Name = name;
            Date = date;
            StartTime = start;
            EndTime = end;
            Type = type;
            IslandId = islandId;
            MunicipalityId = municipalityId;
        }
    }
}