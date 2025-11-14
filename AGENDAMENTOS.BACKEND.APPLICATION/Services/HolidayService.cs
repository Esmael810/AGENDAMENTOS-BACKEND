/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Holidays;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Services
{
    public class HolidayService
    {
        private readonly CreateHolidayUseCase _createHolidayUseCase;
        private readonly GetAllHolidayUseCase _getAllHolidayUseCase;

        public HolidayService(CreateHolidayUseCase createHolidayUseCase, GetAllHolidayUseCase getAllHolidayUseCase)
        {
            _createHolidayUseCase = createHolidayUseCase;
            _getAllHolidayUseCase = getAllHolidayUseCase;
        }

        public async Task<HolidayResponseDTO> CreateHolidayAsync(CreateHolidayDTO createHolidayDTO)
        {
            return await _createHolidayUseCase.ExecuteAsync(createHolidayDTO);
        }
        public async Task<IEnumerable<HolidayResponseDTO>> GetHolidaysAsync()
        {
            return await _getAllHolidayUseCase.ExecuteAsync();
        }
    }
}*/