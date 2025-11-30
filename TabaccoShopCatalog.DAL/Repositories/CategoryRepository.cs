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
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        private readonly CatalogDbContext _context;

        public CategoryRepository(CatalogDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllWithProductsAsync()
        {
            return await _context.Categories
                .Include(c => c.ProductCategories)
                    .ThenInclude(pc => pc.Product)
                .ToListAsync();
        }

        public async Task<Category?> GetByIdWithProductsExplicitAsync(long categoryId)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == categoryId);

            if (category != null)
            {
                await _context.Entry(category)
                    .Collection(c => c.ProductCategories)
                    .Query()
                    .Include(pc => pc.Product)
                    .LoadAsync();
            }

            return category;
        }

        public async Task<IEnumerable<(Category Category, int ProductCount)>> GetCategoriesWithProductCountAsync()
        {
            var query = await _context.Categories
                .Select(c => new
                {
                    Category = c,
                    ProductCount = c.ProductCategories.Count()
                })
                .ToListAsync();

            return query.Select(q => (q.Category, q.ProductCount));
        }
    }
}
