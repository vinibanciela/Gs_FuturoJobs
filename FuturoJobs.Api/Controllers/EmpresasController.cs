using FuturoJobs.Api.DTOs;
using FuturoJobs.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace FuturoJobs.Api.Controllers
{
    [ApiController]
    [Route("api/v1/empresas")]
    public class EmpresasController : ControllerBase
    {
        private readonly EmpresaService _service;

        public EmpresasController(EmpresaService service)
        {
            _service = service;
        }

        // =========================================================
        // 1. Criar Empresa
        // =========================================================
        [HttpPost]
        [SwaggerOperation(Summary = "Cadastra uma nova empresa.")]
        [ProducesResponseType(typeof(EmpresaDTO), StatusCodes.Status201Created)]
        public async Task<ActionResult<EmpresaDTO>> Create([FromBody] CreateEmpresaDTO dto)
        {
            var empresa = await _service.CreateAsync(dto);

            var url = Url.Action(nameof(GetById), new { id = empresa.Id });

            return Created(url!, empresa);
        }

        // =========================================================
        // 2. Obter Empresa por ID (detalhes + vagas)
        // =========================================================
        [HttpGet("{id}")]
        [SwaggerOperation(Summary = "Obtém uma empresa pelo ID.")]
        [ProducesResponseType(typeof(EmpresaDetailDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EmpresaDetailDTO>> GetById(int id)
        {
            var empresa = await _service.GetByIdAsync(id);

            if (empresa == null)
                return NotFound(new ErrorResponse("Empresa não encontrada"));

            return Ok(empresa);
        }

        // =========================================================
        // 3. Listar Empresas (paginação + HATEOAS)
        // =========================================================
        [HttpGet]
        [SwaggerOperation(Summary = "Retorna uma lista paginada de empresas.")]
        [ProducesResponseType(typeof(PagedResponse<EmpresaDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResponse<EmpresaDTO>>> GetPaged(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var (items, totalCount) = await _service.GetPagedAsync(pageNumber, pageSize);

            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var response = new PagedResponse<EmpresaDTO>(
                items, pageNumber, pageSize, totalCount, totalPages
            );

            // HATEOAS links
            response.Links.Add(new LinkDTO(
                Url.Action(nameof(GetPaged), new { pageNumber, pageSize })!,
                "self",
                "GET"
            ));

            if (pageNumber < totalPages)
            {
                response.Links.Add(new LinkDTO(
                    Url.Action(nameof(GetPaged), new { pageNumber = pageNumber + 1, pageSize })!,
                    "next-page",
                    "GET"
                ));
            }

            if (pageNumber > 1)
            {
                response.Links.Add(new LinkDTO(
                    Url.Action(nameof(GetPaged), new { pageNumber = pageNumber - 1, pageSize })!,
                    "prev-page",
                    "GET"
                ));
            }

            return Ok(response);
        }

        // =========================================================
        // 4. Atualizar Empresa
        // =========================================================
        [HttpPut("{id}")]
        [SwaggerOperation(Summary = "Atualiza uma empresa.")]
        [ProducesResponseType(typeof(EmpresaDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EmpresaDTO>> Update(int id, [FromBody] UpdateEmpresaDTO dto)
        {
            dto.Id = id;

            var empresa = await _service.UpdateAsync(dto);

            if (empresa == null)
                return NotFound(new ErrorResponse("Empresa não encontrada"));

            return Ok(empresa);
        }

        // =========================================================
        // 5. Excluir Empresa
        // =========================================================
        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Remove uma empresa.")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var removed = await _service.DeleteAsync(id);

            if (!removed)
                return NotFound(new ErrorResponse("Empresa não encontrada"));

            return NoContent();
        }
    }
}
