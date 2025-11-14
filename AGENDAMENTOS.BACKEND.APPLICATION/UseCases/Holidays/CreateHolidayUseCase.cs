/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Enums;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using AGENDAMENTOS.BACKEND.DOMAIN.Holidays;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Holidays
{
    public class CreateHolidayUseCase
    {
        private readonly IHolidayRepository _holidayRepository;

        public CreateHolidayUseCase(IHolidayRepository holidayRepository)
        {
            _holidayRepository = holidayRepository;
        }

        public async Task<HolidayResponseDTO> ExecuteAsync(CreateHolidayDTO createHolidayDTO)
        {
            var exist = await _holidayRepository.ExistsAsync(createHolidayDTO.Date);
            if (exist)
            {
                throw new BussinessException("Este feriado ja está registrado.");
            }

            HolidayType type = createHolidayDTO.MunicipalityId.HasValue
            ? HolidayType.Municipal
            : HolidayType.Nacional;


            var holiday = new Holiday(createHolidayDTO.Date, createHolidayDTO.HolidayName, type, createHolidayDTO.MunicipalityId);

            await _holidayRepository.Addasync(holiday);

            return new HolidayResponseDTO
            {
                Id = holiday.Id,
                Date = holiday.Date,
                HolidayName = holiday.HolidayName
            };
        }
    }
}*/