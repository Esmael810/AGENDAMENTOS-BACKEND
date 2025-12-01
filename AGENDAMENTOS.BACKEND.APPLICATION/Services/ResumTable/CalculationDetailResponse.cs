using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.TolerancePoints;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Services.ResumTable
{
    public class CalculationDetailResponse
    {
        public decimal FinalValue { get; set; }
        public decimal BaseDurationHours { get; set; }
        public decimal NightHours { get; set; }
        public decimal Sub_15_Day_CVE { get; set; }
        public decimal Sub_20_Night_CVE { get; set; }
        public decimal Sub_200_HolidayDay_CVE { get; set; }
        public decimal Sub_220_HolidayNight_CVE { get; set; }
    }
}