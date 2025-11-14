/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Holidays;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Holidays
{
    public class GetAllHolidayUseCase
    {
        private readonly IHolidayRepository _holidayRepository;

        public GetAllHolidayUseCase(IHolidayRepository holidayRepository)
        {
            _holidayRepository = holidayRepository;
        }
        public async Task<IEnumerable<HolidayResponseDTO>> ExecuteAsync()
        {
            var holidays = await _holidayRepository.GetAllAsync();
            return holidays.Select(h => new HolidayResponseDTO
            {
                Id = h.Id,
                Date = h.Date,
                HolidayName = h.HolidayName
            });
        }
    }
}*/