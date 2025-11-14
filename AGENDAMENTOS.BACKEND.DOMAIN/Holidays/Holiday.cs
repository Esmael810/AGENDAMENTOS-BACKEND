using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Enums;
using AGENDAMENTOS.BACKEND.DOMAIN.Islands;
using AGENDAMENTOS.BACKEND.DOMAIN.Municipalities;

namespace AGENDAMENTOS.BACKEND.DOMAIN.Holidays
{
    public class Holiday
    {
        public int Id { get; set; }
        public int Year { get; set; }
        public string HolidayName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public HolidayType Type { get; set; }

        public int? MunicipalityId{ get; set; }
        public Municipality? Municipality{ get; set; }
        

        public Holiday()
        { }     
        public Holiday(DateTime date, string holidayName, HolidayType type, int? municipalityId = null)
        {
            Date = date.Date;
            HolidayName = holidayName;
            Type = type;
            Year = date.Year;
            MunicipalityId = municipalityId;
        }
      
    }
}