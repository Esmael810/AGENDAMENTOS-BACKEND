using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.Services;
using Microsoft.AspNetCore.Mvc;

namespace AGENDAMENTOS.BACKEND.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class MunicipalityController : ControllerBase
    {
        private readonly IMunicipalityService _service;

        public MunicipalityController(IMunicipalityService service)
        {
            _service = service;
        }

        /// <summary>
        /// Retorna todos Municípios com ou sem filtros por ilhas.
        /// </summary>
        /// <returns>Lista de todos os Municípios.</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Get([FromQuery]int? islandId)
        {
            if (islandId.HasValue)
            {
                var municipalitiesByIsland = await _service.GetByIslandIdAsync(islandId.Value);
                return Ok(municipalitiesByIsland);
            }

            var allMunicipalities = await _service.GetAllAsync();
            return Ok(allMunicipalities);
        }
    }
}