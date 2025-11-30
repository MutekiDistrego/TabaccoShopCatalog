using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TabaccoShopCatalog.Domain.Entities;
using TabaccoShopCatalog.DAL.Interfaces;

namespace TabaccoShopCatalog.DAL.Interfaces
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        Task<IEnumerable<Category>> GetAllWithProductsAsync();

        Task<Category?> GetByIdWithProductsExplicitAsync(long categoryId);
        Task<IEnumerable<(Category Category, int ProductCount)>> GetCategoriesWithProductCountAsync();
    }
}
