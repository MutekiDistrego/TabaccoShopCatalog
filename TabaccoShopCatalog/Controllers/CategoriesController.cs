using Microsoft.AspNetCore.Mvc;
using TabaccoShopCatalog.BLL.DTOs;
using TabaccoShopCatalog.BLL.Interfaces;

namespace TabaccoShopCatalog.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _service;

        public CategoriesController(ICategoryService service)
        {
            _service = service;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResponse<CategoryDto>>> GetPaged(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? sortBy = "Id",
            [FromQuery] string? sortDir = "asc",
            [FromQuery] string? name = null)
        {
            var result = await _service.GetPagedAsync(page, pageSize, sortBy, sortDir, name);

            Response.Headers.Add("TotalCount", result.TotalCount.ToString());
            Response.Headers.Add("TotalPages", result.TotalPages.ToString());
            Response.Headers.Add("Page", result.Page.ToString());
            Response.Headers.Add("PageSize", result.PageSize.ToString());

            return Ok(result);
        }

        [HttpGet("{id:long}", Name = nameof(GetByCategoryId))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CategoryDto>> GetByCategoryId(long id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CategoryDto>> Create([FromBody] CategoryCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var created = await _service.CreateAsync(dto);
            return CreatedAtRoute(nameof(GetByCategoryId), new { id = created.Id }, created);
        }

        [HttpDelete("{id:long}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(long id)
        {
            var ok = await _service.DeleteAsync(id);
            if (!ok) return NotFound();
            return NoContent();
        }
    }
}
