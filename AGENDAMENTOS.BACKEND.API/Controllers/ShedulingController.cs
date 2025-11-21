using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.Services;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Schedulings;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using AGENDAMENTOS.BACKEND.DOMAIN.Schedulings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AGENDAMENTOS.BACKEND.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class ShedulingController : ControllerBase
    {
        private readonly ISchedulingService _schedulingService;

        public ShedulingController(ISchedulingService schedulingService)
        {
            _schedulingService = schedulingService;
        }
        /*[HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] CreateSchedulingDTO createSchedulingDTO)
        {
            if (createSchedulingDTO == null)
                throw new BussinessException("Dados do agendamento inválidos.");

            var scheduling = await _schedulingService.CreateAsync(createSchedulingDTO);
            return CreatedAtAction(nameof(GetByIdAsync), new { id = scheduling.Id }, scheduling);
        }*/

        /*[Authorize(Roles = "Admin")]
        [HttpPost("{id}/confirm")]
        public async Task<IActionResult> Confirm(int id)
        {
            if(id <= 0)
            {
                throw new BussinessException("Id Inválido.");
            }
            await _schedulingService.ConfirmAsync(id, isAdmin: true);
            return Ok("Agendamento Confirmado com sucesso.");
        }*/
        /// <summary>
        /// Finaliza um agendamento existente. (Apenas administradores podem executar esta ação).
        /// </summary>
        /// <param name="id">ID do agendamento a ser finalizado.</param>
        /// <returns>Objeto Agendamento finalizado</returns>
        /// 
        /// [Authorize(Roles = "Admin")]
        [HttpPost("{id}/finalize")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Finalize(int id)
        {
            if (id <= 0)
            {
                throw new BussinessException("Id Inválido.");
            }
            var result = await _schedulingService.FinalizeScheduling(id, isAdmin: true);
            return Ok(result);
        }

        /// <summary>
        /// Cancela um agendamento existente. (Apenas administradores podem executar esta ação).
        /// </summary>
        /// <param name="id">ID do agendamento a ser cancelado.</param>
        /// <returns>Resposta de sucesso (200 OK).</returns>
        //[Authorize(Roles = "Admin")]
        [HttpPatch("{id:int}/cancel")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Cancel(int id)
        {
            if (id <= 0)
            {
                throw new BussinessException("Id Inválido.");
            }
            await _schedulingService.CancelAsync(id, isAdmin: true);
            return Ok($"Agendamento {id} cancelado com sucesso.");
        }

        /// <summary>
        /// Retorna todos os agendamentos.
        /// </summary>
        /// <returns>Lista de todos os agendamentos.</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllAsync()
        {
            var schedulings = await _schedulingService.GetAllAsync();
            return Ok(schedulings);
        }

        /// <summary>
        /// Retorna um agendamento com base no ID fornecido.
        /// </summary>
        /// <param name="id">ID do agendamento.</param>
        /// <returns>Objeto Agendamento (DTO).</returns>
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)] // Sucesso
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var scheduling = await _schedulingService.GetByIdAsync(id);
            if (scheduling == null)
            {
                throw new DomainNotFoundException<Scheduling>(id);
            }
            return Ok(scheduling);
        }


        /// <summary>
        /// Atualiza um agendamento (Ex: Alterar a data de início).
        /// </summary>
        /// <param name="id">ID do agendamento a ser atualizado.</param>
        /// <param name="updateSchedulingDTO">Novos dados do agendamento.</param>
        /// <returns>Resposta sem conteúdo (204 No Content).</returns>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] UpdateSchedulingDTO updateSchedulingDTO)
        {
            if (id <= 0)
            {
                throw new BussinessException($"Id {id} Invalido");
            }
            if (updateSchedulingDTO == null)
            {
                throw new BussinessException("Dados inválidos.");
            }
            updateSchedulingDTO.Id = id;

            await _schedulingService.UpdateAsync(updateSchedulingDTO);

            return NoContent();
        }

        /// <summary>
        /// Exclui (deleta) um agendamento.
        /// </summary>
        /// <param name="id">ID do agendamento a ser excluído.</param>
        /// <returns>Resposta sem conteúdo (204 No Content).</returns>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            if (id <= 0)
            {
                throw new BussinessException("Id inválido.");
            }

            await _schedulingService.DeleteAsync(id);
            return NoContent();
        }

    }
}