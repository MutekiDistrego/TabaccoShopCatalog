using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TabaccoShopCatalog.Domain.Entities;
using TabaccoShopCatalog.DAL.Interfaces;

namespace TabaccoShopCatalog.DAL.Interfaces
{
    public interface IProductDetailRepository : IGenericRepository<ProductDetail>
    {
        Task<IEnumerable<ProductDetail>> GetDetailsByKeyAsync(string key);
    }
}
