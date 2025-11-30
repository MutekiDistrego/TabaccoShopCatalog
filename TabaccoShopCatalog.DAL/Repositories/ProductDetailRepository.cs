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
    public class ProductDetailRepository : GenericRepository<ProductDetail>, IProductDetailRepository
    {
        private readonly CatalogDbContext _context;

        public ProductDetailRepository(CatalogDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductDetail>> GetDetailsByKeyAsync(string key)
        {
            return await _context.ProductDetails
                .Where(d => d.DetailKey.ToLower() == key.ToLower())
                .Include(d => d.Product) 
                .ToListAsync();
        }
    }
}
