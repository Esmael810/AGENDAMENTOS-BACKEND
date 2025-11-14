
using AGENDAMENTOS.BACKEND.APPLICATION.Services;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Categories;
using AGENDAMENTOS.BACKEND.DOMAIN.Categories;
using Microsoft.AspNetCore.Mvc;

namespace AGENDAMENTOS.BACKEND.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }


        /// <summary>
        /// Cria uma nova categoria.
        /// </summary>
        /// <param name="createCategoryDTO"> Dados da nova categoria</param>
        /// <returns> Categoria criada</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<CategoryResponseDTO>> CreateAsync([FromBody] CreateCategoryDTO createCategoryDTO)
        {
            var category = await _categoryService.CreateAsync(createCategoryDTO);
            return Ok(category);
        }

        /// <summary>
        /// Retorna todas as categorias disponíveis.
        /// </summary>
        /// <returns>Lista de todas as categorias.</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Category>>> GetAllAsync()
        {
            var Categories = await _categoryService.GetAllAsync();
            return Ok(Categories);
        }


        /// <summary>
        /// Retorna uma categoria com base no ID fornecido.
        /// </summary>
        /// <param name="id">ID da categoria.</param>
        /// <returns>Objeto Categoria (DTO).</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);

            return Ok(category);
        }

        /// <summary>
        /// Atualiza uma Categoria existente
        /// </summary>
        /// <param name="id">ID da categoria a ser atulizada</param>
        /// <param name="updateCategoryDTO">Nvos dados da categoria</param>
        /// <returns>Resposta sem conteúdo</returns>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] UpdateCategoryDTO updateCategoryDTO)
        {
            await _categoryService.UpdateAsync(id, updateCategoryDTO);

            return NoContent();
        }
    }
}