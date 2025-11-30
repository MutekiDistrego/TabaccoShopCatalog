using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TabaccoShopCatalog.DAL.Context;
using TabaccoShopCatalog.DAL.Interfaces;
using TabaccoShopCatalog.Domain.Entities;
using TabaccoShopCatalog.DAL.Repositories;

namespace TabaccoShopCatalog.DAL.Repositories
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        private readonly CatalogDbContext _context;

        public ProductRepository(CatalogDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Product?> GetProductWithDetailsExplicitAsync(long productId)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == productId);

            if (product != null)
            {
                await _context.Entry(product)
                    .Collection(p => p.ProductDetails)
                    .LoadAsync();

                await _context.Entry(product)
                    .Collection(p => p.ProductCategories)
                    .Query()
                    .Include(pc => pc.Category)
                    .LoadAsync();
            }

            return product;
        }

        public async Task<IEnumerable<Product>> GetAllWithDetailsAndCategoriesAsync()
        {
            return await _context.Products
                .Include(p => p.ProductDetails)
                .Include(p => p.ProductCategories)
                    .ThenInclude(pc => pc.Category)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetProductsByCategoryNameAsync(string categoryName)
        {
            return await _context.Products
                .Where(p => p.ProductCategories.Any(pc => EF.Functions.ILike(pc.Category.Name, categoryName)))
                .Include(p => p.ProductDetails) 
                .ToListAsync();
        }
    }
}
