using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Holidays;



namespace AGENDAMENTOS.BACKEND.APPLICATION.Services
{
    public class HolidayService : IHolidayService
    {
        private readonly IHolidayRepository _holidayRepository;

        public HolidayService(IHolidayRepository holidayRepository)
        {
            _holidayRepository = holidayRepository;
        }

        public async Task<string> CheckAndGetObservationAsync(DateTime date, int? municipalityId)
        {
            bool isHoliday = await _holidayRepository.ExistsAsync(date.Date, municipalityId);

            if (isHoliday)
            {
                return $"Trabalho realizado em Feriado ({date.ToShortDateString()}).";
            }

            return string.Empty;
        }
    }
}