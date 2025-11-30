using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TabaccoShopCatalog.Domain.Entities;
using TabaccoShopCatalog.DAL.Interfaces;

namespace TabaccoShopCatalog.DAL.Interfaces
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<Product?> GetProductWithDetailsExplicitAsync(long productId);

        Task<IEnumerable<Product>> GetAllWithDetailsAndCategoriesAsync();

        Task<IEnumerable<Product>> GetProductsByCategoryNameAsync(string categoryName);
    }
}
