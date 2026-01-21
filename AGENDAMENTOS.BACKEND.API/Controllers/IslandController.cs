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
    public class IslandController : ControllerBase
    {
        private readonly IIslandService _islandService;

        public IslandController(IIslandService islandService)
        {
            _islandService = islandService;
        }
        /// <summary>
        /// Retorna uma lista com todas as ilhas
        /// </summary>
        /// <returns> Uma lista de ilhas</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var islands = await _islandService.GetAllAsync();
            return Ok(islands);
        }
    }
}