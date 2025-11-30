using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TabaccoShopCatalog.BLL.DTOs
{
    public class ProductDetailCreateDto
    {
        public string DetailKey { get; set; } = null!;
        public string DetailValue { get; set; } = null!;
    }
}
