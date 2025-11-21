using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.Services;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.CalculeteRules;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace AGENDAMENTOS.BACKEND.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class CalculateRuleController : ControllerBase
    {
        private readonly ICalculateRuleService _calculateRuleService;

        public CalculateRuleController(ICalculateRuleService calculateRuleService)
        {
            _calculateRuleService = calculateRuleService;
        }

        /// <summary>
        /// Cria uma nova regra de cálculo.
        /// </summary>
        /// <param name="dto">Dados para criação da regra.</param>
        /// <returns>A regra criada.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(CalculateRuleResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateAsync([FromBody] CreateCalculeteRuleDTO dto)
        {
            var response = await _calculateRuleService.CreateAsync(dto);
            return Ok(response);
        }

        /// <summary>
        /// Retorna todas as regras de cálculo.
        /// </summary>
        /// <returns>Lista de todas as regras de cálculo.</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllAsync()
        {
            var rules = await _calculateRuleService.GetAllAsync();
            return Ok(rules);
        }

        /// <summary>
        /// Retorna uma regra de cálculo com base no ID fornecido.
        /// </summary>
        /// <param name="id">ID da regra de cálculo.</param>
        /// <returns>Objeto CalculateRuleResponseDTO.</returns>
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var rule = await _calculateRuleService.GetByIdAsync(id);
            return Ok(rule);
        }

        /// <summary>
        /// Atualiza uma regra de cálculo existente.
        /// </summary>
        /// <param name="id">ID da regra a ser atualizada.</param>
        /// <param name="dto">Novos dados da regra.</param>
        /// <returns>A regra atualizada (200 OK).</returns>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] UpdateCalculateRuleDTO dto)
        {
            if (id != dto.Id)
            {
                throw new BussinessException("O ID da rota não coincide com o ID do corpo da requisição."); 
            }
            var response = await _calculateRuleService.UpdateAsync(dto);

            return Ok(response);
        }




    }
}