using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.Services;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Availabilities;
using AGENDAMENTOS.BACKEND.DOMAIN.Collaborators;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AGENDAMENTOS.BACKEND.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]

    public class AvailabilityController : ControllerBase
    {
        private readonly IAvailabilityService _service;

        public AvailabilityController(IAvailabilityService service)
        {
            _service = service;
        }
        /// <summary>
        /// Cria uma ou mais disponibilidades para um colaborador.
        /// </summary>
        /// <param name="createAvailabilityDTO">Dados para criar a disponibilidade.</param>
        /// <returns>Objeto de resposta da disponibilidade criada.</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateAsync([FromBody] CreateAvailabilityDTO createAvailabilityDTO)
        {

            var result = await _service.CreateAsync(createAvailabilityDTO);
            return Ok(result);
        }

        /// <summary>
        /// Atualiza uma disponibilidade existente.
        /// </summary>
        /// <param name="id">ID da disponibilidade a ser atualizada.</param>
        /// <param name="updateAvailabilityDTO">Novos dados da disponibilidade.</param>
        /// <returns>Objeto de resposta da disponibilidade atualizada.</returns>
        [HttpPut]
        [Route("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] UpdateAvailabilityDTO updateAvailabilityDTO)
        {
            updateAvailabilityDTO.Id = id;
            var result = await _service.UpdateAsync(updateAvailabilityDTO);
            return Ok(result);
        }

        /// <summary>
        /// Retorna todas as disponibilidades de um colaborador.
        /// </summary>
        /// <param name="collaboratorId">ID do colaborador.</param>
        /// <returns>Lista de disponibilidades.</returns>
        [HttpGet("collaborator/{collaboratorId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByCollaboratorAsync(int collaboratorId)
        {
            var result = await _service.GetByCollaboratorAsync(collaboratorId);
            if (result == null || !result.Any())
            {
                return NotFound("Nenhuma disponibilidade encontrada.");
            }
            return Ok(result);
        }


        /// <summary>
        /// Retorna os horários disponíveis (slots) para uma data e colaborador específicos.
        /// </summary>
        /// <param name="date">Data a ser verificada.</param>
        /// <param name="collaboratorId">ID do colaborador.</param>
        /// <returns>Lista de slots disponíveis.</returns>
        [HttpGet("workPeriod")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAvailableSlots([FromQuery] DateTime date, [FromQuery] int collaboratorId)
        {
            var result = await _service.GetAvailableByDateAsync(date, collaboratorId);

            return Ok(result);
        }

        /// <summary>
        /// Exclui (deleta) uma disponibilidade.
        /// </summary>
        /// <param name="id">ID da disponibilidade a ser excluída.</param>
        /// <returns>Resposta sem conteúdo (204 No Content).</returns>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            await _service.DeleteAsync(id);

            return NoContent();
        }

        /// <summary>
        /// Confirma uma disponibilidade, transformando-a num agendamento.
        /// (Apenas administradores podem executar esta ação).
        /// </summary>
        /// <param name="id">ID da disponibilidade a ser confirmada.</param>
        /// <returns>Objeto de resposta com a mensagem de sucesso e o agendamento criado.</returns>
       // [Authorize(Roles = "Admin")]
        [HttpPatch("{id:int}/confirm")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ConfirmAvailabilityAsync(int id)
        {
            var result = await _service.ConfirmAsync(id, isAdmin: true);
            return Ok(new
            {
                message = "Disponibilidade confirmada e agendamento criado com sucesso.",
                availability = result
            });
        }
        /// <summary>
        /// Cancela uma disponibilidade existente.
        /// (Apenas administradores podem executar esta ação).
        /// </summary>
        /// <param name="id">ID da disponibilidade a ser cancelada.</param>
        /// <returns>Objeto de resposta com a mensagem de sucesso e a disponibilidade atualizada.</returns>
        //[Authorize(Roles = "Admin")]
        [HttpPatch("{id:int}/cancel")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CancelAvailabilityAsync(int id)
        {
            var result = await _service.CancelAsync(id, isAdmin: true);
            return Ok(new
            {
                message = "Disponibilidade cancelada com sucesso.",
                availability = result
            });
        }

        /// <summary>
        /// Retorna todas as disponibilidades.
        /// </summary>
        /// <returns>Lista de todas as disponibilidades.</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)] 
        public async Task<IActionResult> GetAllAsync()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }
    }
}