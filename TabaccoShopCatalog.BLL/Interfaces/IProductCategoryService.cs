using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TabaccoShopCatalog.BLL.DTOs;

namespace TabaccoShopCatalog.BLL.Interfaces
{
    public interface IProductCategoryService
    {
        Task<IEnumerable<ProductCategoryDto>> GetAllAsync();
        Task<ProductCategoryDto?> GetByIdAsync(int id);
        Task<ProductCategoryDto> CreateAsync(ProductCategoryDto dto);
        Task<ProductCategoryDto> UpdateAsync(int id, ProductCategoryDto dto);
        Task DeleteAsync(int id);
    }
}
