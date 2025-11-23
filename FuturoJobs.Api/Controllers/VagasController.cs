using FuturoJobs.Api.DTOs;
using FuturoJobs.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace FuturoJobs.Api.Controllers
{
    [ApiController]
    [Route("api/v1/vagas")]
    public class VagasController : ControllerBase
    {
        private readonly VagaService _service;

        public VagasController(VagaService service)
        {
            _service = service;
        }

        // =========================================================
        // 1. Criar vaga
        // =========================================================
        [HttpPost]
        [SwaggerOperation(Summary = "Cadastra uma nova vaga.")]
        [ProducesResponseType(typeof(VagaDTO), StatusCodes.Status201Created)]
        public async Task<ActionResult<VagaDTO>> Create([FromBody] CreateVagaDTO dto)
        {
            var vaga = await _service.CreateAsync(dto);

            if (vaga == null)
                return NotFound(new ErrorResponse("Empresa vinculada não existe"));

            var url = Url.Action(nameof(GetById), new { id = vaga.Id });

            return Created(url!, vaga);
        }

        // =========================================================
        // 2. Obter vaga por ID
        // =========================================================
        [HttpGet("{id}")]
        [SwaggerOperation(Summary = "Obtém uma vaga pelo ID.")]
        [ProducesResponseType(typeof(VagaDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<VagaDTO>> GetById(int id)
        {
            var vaga = await _service.GetByIdAsync(id);

            if (vaga == null)
                return NotFound(new ErrorResponse("Vaga não encontrada"));

            return Ok(vaga);
        }

        // =========================================================
        // 3. Listar vagas (paginação + filtros + HATEOAS)
        // =========================================================
        [HttpGet]
        [SwaggerOperation(Summary = "Lista vagas com paginação e filtros opcionais.")]
        [ProducesResponseType(typeof(PagedResponse<VagaDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResponse<VagaDTO>>> GetPaged(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? modelo = null,
            [FromQuery] string? status = null,
            [FromQuery] int? empresaId = null)
        {
            var (items, totalCount) = await _service.GetPagedAsync(pageNumber, pageSize, modelo, status, empresaId);

            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var response = new PagedResponse<VagaDTO>(
                items, pageNumber, pageSize, totalCount, totalPages
            );

            // HATEOAS links
            response.Links.Add(new LinkDTO(
                Url.Action(nameof(GetPaged), new { pageNumber, pageSize, modelo, status, empresaId })!,
                "self",
                "GET"
            ));

            if (pageNumber < totalPages)
            {
                response.Links.Add(new LinkDTO(
                    Url.Action(nameof(GetPaged), new { pageNumber = pageNumber + 1, pageSize, modelo, status, empresaId })!,
                    "next-page",
                    "GET"
                ));
            }

            if (pageNumber > 1)
            {
                response.Links.Add(new LinkDTO(
                    Url.Action(nameof(GetPaged), new { pageNumber = pageNumber - 1, pageSize, modelo, status, empresaId })!,
                    "prev-page",
                    "GET"
                ));
            }

            return Ok(response);
        }

        // =========================================================
        // 4. Atualizar vaga
        // =========================================================
        [HttpPut("{id}")]
        [SwaggerOperation(Summary = "Atualiza uma vaga.")]
        [ProducesResponseType(typeof(VagaDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<VagaDTO>> Update(int id, [FromBody] UpdateVagaDTO dto)
        {
            dto.Id = id;

            var vaga = await _service.UpdateAsync(dto);

            if (vaga == null)
                return NotFound(new ErrorResponse("Vaga não encontrada"));

            return Ok(vaga);
        }

        // =========================================================
        // 5. Excluir vaga
        // =========================================================
        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Remove uma vaga.")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var removed = await _service.DeleteAsync(id);

            if (!removed)
                return NotFound(new ErrorResponse("Vaga não encontrada"));

            return NoContent();
        }
    }
}
