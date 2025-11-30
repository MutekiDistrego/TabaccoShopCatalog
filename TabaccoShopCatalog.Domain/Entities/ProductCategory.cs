using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TabaccoShopCatalog.Domain.Entities
{
    public class ProductCategory
    {
        public long ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public long CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }
}
