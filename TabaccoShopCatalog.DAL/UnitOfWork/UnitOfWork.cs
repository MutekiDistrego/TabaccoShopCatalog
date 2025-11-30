using System;
using System.Threading.Tasks;
using TabaccoShopCatalog.DAL.Context;
using TabaccoShopCatalog.DAL.Interfaces;
using TabaccoShopCatalog.DAL.Repositories;
using TabaccoShopCatalog.Domain.Entities;

namespace TabaccoShopCatalog.DAL.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly CatalogDbContext _context;

        public IGenericRepository<Category> Categories { get; }
        public IGenericRepository<Product> Products { get; }
        public IGenericRepository<ProductDetail> ProductDetail { get; }
        public IGenericRepository<ProductCategory> ProductCategories { get; }

        public ICategoryRepository CategoryRepository { get; }
        public IProductRepository ProductRepository { get; }

        public UnitOfWork(CatalogDbContext context)
        {
            _context = context;

            Categories = new GenericRepository<Category>(context);
            Products = new GenericRepository<Product>(context);
            ProductDetail = new GenericRepository<ProductDetail>(context);
            ProductCategories = new GenericRepository<ProductCategory>(context);

            CategoryRepository = new CategoryRepository(context);
            ProductRepository = new ProductRepository(context);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async ValueTask DisposeAsync()
        {
            await _context.DisposeAsync();
        }
    }
}
