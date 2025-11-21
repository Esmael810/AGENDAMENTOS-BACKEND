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

        /// <summary>
        /// Retorna o ponto de tolerância ativa no periodo especificado.
        /// </summary>
        /// <param name="start">Data e hora de inicio </param>
        /// <param name="end">Data e hora de fim</param>
        /// <param name="islandId">ID da Ilha</param>
        /// <param name="municipalityId">ID do Municipio</param>
        /// <returns> Um ponto de tolerancia ativa</returns>
        [HttpGet("active")]
        public async Task<IActionResult> GetActivePeriod([FromQuery] DateTime start, [FromQuery] DateTime end, [FromQuery] int? islandId = null, [FromQuery] int? municipalityId = null)
        {
            var activePoint = await _tolerancePointService.GetActivePeriodAsync(start, end, islandId, municipalityId);

            return Ok(activePoint);
        }
        /// <summary>
        /// Retorna um ponto de tolerância pelo ID.
        /// </summary>
        /// <param name="id">ID do tolerancia de Ponto</param>
        /// <returns>Um Tolerancia de ponto</returns>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var tolerancePoint = await _tolerancePointService.GetByIdAsync(id);
            return Ok(tolerancePoint);
        }

        /// <summary>
        /// Cria uma nova Tolerância de ponto.
        /// </summary>
        /// <param name="createTolerancePointDTO"> Dados de nova tolerância de ponto</param>
        /// <returns>Dados da nova tolerância de ponto criada</returns>
        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] CreateTolerancePointDTO createTolerancePointDTO)
        {
            var created = await _tolerancePointService.CreateAsync(createTolerancePointDTO);

            return Ok(created);
        }

        /// <summary>
        /// Atualiza um Tolerância de ponto existente.
        /// </summary>
        /// <param name="id">ID do tolerância de ponto</param>
        /// <param name="updateTolerancePointDTO">Dados de atualização do tolerância de ponto</param>
        /// <returns>Resposta sem conteúdo (204 No Content)</returns>
        /// <exception cref="BussinessException"> Exceção do negocio</exception>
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

        /// <summary>
        /// Exclui (deleta) uma tolerância de ponto.
        /// </summary>
        /// <param name="id">ID da tolerância de ponto a ser excluida</param>
        /// <returns>Resposta sem conteúdo (204 No Content).</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            await _tolerancePointService.DeleteAsync(id);
            return NoContent();
        }
    }
}