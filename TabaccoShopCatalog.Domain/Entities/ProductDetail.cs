using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TabaccoShopCatalog.Domain.Entities
{
    public class ProductDetail
    {
        public long Id { get; set; }

        public long ProductId { get; set; }

        public string DetailKey { get; set; } = null!;

        public string DetailValue { get; set; } = null!;

        public Product Product { get; set; } = null!;
    }
}
