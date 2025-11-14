/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.Services;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Holidays;
using Microsoft.AspNetCore.Mvc;

namespace AGENDAMENTOS.BACKEND.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class HolidayController : ControllerBase
    {
        private readonly IHolidayService _holidayService;

        public HolidayController(IHolidayService holidayService)
        {
            _holidayService = holidayService;
        }

       [HttpPost]
        public async Task<IActionResult> CreateHoliday([FromBody] CreateHolidayDTO createHolidayDTO)
        {
            var result = await _holidayService.CreateHolidayAsync(createHolidayDTO);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllHolidaysAsync()
        {
            var holidays = await _holidayService.GetAllHolidayAsync();
            return Ok(holidays);
        }
    }
}*/