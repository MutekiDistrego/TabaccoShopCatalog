using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TabaccoShopCatalog.Domain.Entities;

namespace TabaccoShopCatalog.DAL.Configurations
{
    public class ProductDetailConfiguration : IEntityTypeConfiguration<ProductDetail>
    {
        public void Configure(EntityTypeBuilder<ProductDetail> builder)
        {
            builder.HasData(
                new ProductDetail { Id = 1, ProductId = 1, DetailKey = "Nicotine", DetailValue = "12mg" },
                new ProductDetail { Id = 2, ProductId = 1, DetailKey = "PackSize", DetailValue = "20 pcs" },
                new ProductDetail { Id = 3, ProductId = 2, DetailKey = "Weight", DetailValue = "50g" },
                new ProductDetail { Id = 4, ProductId = 2, DetailKey = "Flavor", DetailValue = "Mint" },
                new ProductDetail { Id = 5, ProductId = 3, DetailKey = "Battery", DetailValue = "400mAh" },
                new ProductDetail { Id = 6, ProductId = 3, DetailKey = "Puffs", DetailValue = "800" }
            );
        }
    }
}
