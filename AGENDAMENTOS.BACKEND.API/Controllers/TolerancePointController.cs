using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.Services;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.TolerancePoints;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;

namespace AGENDAMENTOS.BACKEND.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]

    public class TolerancePointController : ControllerBase
    {
        private readonly ITolerancePointService _tolerancePointService;

        public TolerancePointController(ITolerancePointService tolerancePointService)
        {
            _tolerancePointService = tolerancePointService;
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActivePeriod([FromQuery] DateTime start, [FromQuery] DateTime end, [FromQuery] int? islandId = null, [FromQuery] int? municipalityId = null)
        {
            var activePoint = await _tolerancePointService.GetActivePeriodAsync(start, end, islandId, municipalityId);

            return Ok(activePoint);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var tolerancePoint = await _tolerancePointService.GetByIdAsync(id);
            return Ok(tolerancePoint);
        }


        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] CreateTolerancePointDTO createTolerancePointDTO)
        {
            var created = await _tolerancePointService.CreateAsync(createTolerancePointDTO);

            return Ok(created);
        }


        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] UpdateTolerancePointDTO updateTolerancePointDTO)
        {
            if (id != updateTolerancePointDTO.Id)
            {
                throw new BussinessException("ID do DTO não corresponde ao ID da rota.");
            }

            await _tolerancePointService.UpdateAsync(updateTolerancePointDTO);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            await _tolerancePointService.DeleteAsync(id);
            return NoContent();
        }

    }
}