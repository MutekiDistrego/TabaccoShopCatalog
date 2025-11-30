using System;
using System.Threading.Tasks;
using TabaccoShopCatalog.Domain.Entities;

namespace TabaccoShopCatalog.DAL.Interfaces
{
    public interface IUnitOfWork : IAsyncDisposable
    {
        IGenericRepository<Category> Categories { get; }
        IGenericRepository<Product> Products { get; }
        IGenericRepository<ProductDetail> ProductDetail { get; }
        IGenericRepository<ProductCategory> ProductCategories { get; }

        ICategoryRepository CategoryRepository { get; }
        IProductRepository ProductRepository { get; }

        Task<int> SaveChangesAsync();
    }
}
