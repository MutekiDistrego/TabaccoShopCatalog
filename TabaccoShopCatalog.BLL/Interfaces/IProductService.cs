using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TabaccoShopCatalog.BLL.DTOs;

namespace TabaccoShopCatalog.BLL.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllAsync();
        Task<ProductDto?> GetByIdAsync(long id);
        Task<ProductDto> CreateAsync(ProductCreateDto dto);
        Task<ProductDto?> UpdatePriceAsync(long id, decimal newPrice);
        Task<bool> DeleteAsync(long id);

        Task<PagedResponse<ProductDto>> GetPagedAsync(
            int page, int pageSize, string sortBy, string sortDir,
            string? name, decimal? minPrice, decimal? maxPrice);
    }
}

