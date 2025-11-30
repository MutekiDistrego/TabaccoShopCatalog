using Microsoft.AspNetCore.Mvc;
using TabaccoShopCatalog.BLL.DTOs;
using TabaccoShopCatalog.BLL.Interfaces;

namespace TabaccoShopCatalog.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResponse<ProductDto>>> GetPaged(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string sortBy = "Id",
            [FromQuery] string sortDir = "asc",
            [FromQuery] string? name = null,
            [FromQuery] decimal? minPrice = null,
            [FromQuery] decimal? maxPrice = null)
        {
            var result = await _service.GetPagedAsync(page, pageSize, sortBy, sortDir, name, minPrice, maxPrice);

            Response.Headers.Add("TotalCount", result.TotalCount.ToString());
            Response.Headers.Add("TotalPages", result.TotalPages.ToString());
            Response.Headers.Add("XPage", result.Page.ToString());
            Response.Headers.Add("XPageSize", result.PageSize.ToString());

            return Ok(result);
        }

        [HttpGet("{id:long}", Name = nameof(GetById))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductDto>> GetById(long id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ProductDto>> Create([FromBody] ProductCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var created = await _service.CreateAsync(dto);
            return CreatedAtRoute(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:long}/price")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ProductDto>> UpdatePrice(long id, [FromBody] decimal newPrice)
        {
            if (newPrice < 0) return BadRequest("Price must be non-negative");

            var updated = await _service.UpdatePriceAsync(id, newPrice);
            if (updated == null) return NotFound();

            return Ok(updated);
        }

        [HttpDelete("{id:long}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(long id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
