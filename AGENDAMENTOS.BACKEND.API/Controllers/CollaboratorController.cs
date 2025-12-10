using Microsoft.AspNetCore.Mvc;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Collaborators;
using AGENDAMENTOS.BACKEND.DOMAIN.Collaborators;
using AGENDAMENTOS.BACKEND.APPLICATION.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;


namespace AGENDAMENTOS.BACKEND.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
   // [Authorize]
    public class CollaboratorController : ControllerBase
    {
        private readonly ICollaboratorService _service;

        public CollaboratorController(ICollaboratorService service)
        {
            _service = service;
        }

        /// <summary>
        /// Cria um novo colaborador.
        /// </summary>
        /// <param name="createCollaboratorDTO">Dados para criar o colaborador.</param>
        /// <returns>Objeto de resposta do colaborador criado.</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateAsync([FromBody] CreateCollaboratorDTO createCollaboratorDTO)
        {
            var collaborator = await _service.CreateAsync(createCollaboratorDTO);
            return Ok(collaborator);
        }

        /// <summary>
        /// Retorna todos os colaboradores.
        /// </summary>
        /// <returns>Lista de todos os colaboradores.</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllAsync()
        {
            var collaborator = await _service.GetAllAsync();
            return Ok(collaborator);
        }

        /// <summary>
        /// Retorna um colaborador com base no ID fornecido.
        /// </summary>
        /// <param name="id">ID do colaborador.</param>
        /// <returns>Objeto Colaborador (DTO).</returns>
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var collaborator = await _service.GetByIdAsync(id);
            return Ok(collaborator);
        }

        /// <summary>
        /// Atualiza um colaborador existente.
        /// </summary>
        /// <param name="id">ID do colaborador a ser atualizado.</param>
        /// <param name="updateCollaborator">Novos dados do colaborador.</param>
        /// <returns>Resposta sem conteúdo (204 No Content).</returns>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] UpdateCollaboratorDTO updateCollaborator)
        {

            updateCollaborator.Id = id;
            await _service.UpdateAsync(updateCollaborator);
            return NoContent();
        }

        /// <summary>
        /// Delata um colaborador
        /// </summary>
        /// <param name="id">ID do colaborador a ser excluído</param>
        /// <returns>Resposta sem conteúdo (204 No Content)</returns>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }

        /// <summary>
        /// Identifica um colaborador com base no codigo Alfanumerico.
        /// </summary>
        [HttpPost("identify")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Identify([FromBody] IdentifyCollaboratorRequest request)
        {
            var response = await _service.IdentifyAsync(request);
            return Ok(response);
        }
        /// <summary>
        /// Altera o código de identificação de um colaborador.
        /// </summary>
       
        [HttpPut("{collaboratorId:int}/change-identification-code")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ChangeIdentificationCode(int collaboratorId, [FromBody] ChangeIdentificationCodeRequest request)
        {
            await _service.ChangeIdentificationCode(collaboratorId, request.NewIdentificationCode);
            return NoContent();
        }
        /// <summary>
        /// Obtém o resumo do colaborador autenticado.
        /// </summary>
        /// <returns> Resumo do colaborador autenticado.</returns>
        [HttpGet("summary")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<CollaboratorSummaryResponse>> GetSummary()
        {
            var collaboratorIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(collaboratorIdString))
            {
                return Unauthorized("Identificador do colaborador não encontrado na sessão.");
            }

            var summary = await _service.GetCollaboratorSummaryAsync(collaboratorIdString);

            return Ok(summary);
        }

        /// <summary>
        /// Realiza o logout do colaborador, invalidando o token fornecido.
        /// </summary>
        [HttpPost("logout")]
        //[Authorize] 
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> Logout()
        {
            var authorizationHeader = Request.Headers["Authorization"].ToString();

            if (string.IsNullOrEmpty(authorizationHeader) || !authorizationHeader.StartsWith("Bearer "))
            {
                throw new BussinessException("Cabeçalho de autorização inválido ou ausente.");
            }

            var token = authorizationHeader.Substring("Bearer ".Length).Trim();

            await _service.LogoutAsync(token);

            return Ok("Logout realizado com sucesso.");
        }

    }
}