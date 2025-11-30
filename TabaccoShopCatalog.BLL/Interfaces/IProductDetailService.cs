using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TabaccoShopCatalog.BLL.DTOs;

namespace TabaccoShopCatalog.BLL.Interfaces
{
    public interface IProductDetailService
    {
        Task<IEnumerable<ProductDetailDto>> GetAllAsync();
        Task<ProductDetailDto?> GetByIdAsync(int id);
        Task<ProductDetailDto> CreateAsync(ProductDetailDto dto);
        Task<ProductDetailDto> UpdateAsync(int id, ProductDetailDto dto);
        Task DeleteAsync(int id);
    }
}
