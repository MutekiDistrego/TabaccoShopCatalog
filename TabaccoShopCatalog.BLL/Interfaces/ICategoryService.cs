using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TabaccoShopCatalog.BLL.DTOs;

namespace TabaccoShopCatalog.BLL.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDto>> GetAllAsync();
        Task<CategoryDto?> GetByIdAsync(long id);
        Task<CategoryDto> CreateAsync(CategoryCreateDto dto);
        Task<bool> DeleteAsync(long id);
        Task<PagedResponse<CategoryDto>> GetPagedAsync(
           int page, int pageSize, string sortBy, string sortDir, string? name);

    }
}
