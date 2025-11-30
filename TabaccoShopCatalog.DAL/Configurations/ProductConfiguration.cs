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
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasData(
                new Product { Id = 1, Name = "Сигарети \"Premium Red\" (пачка)", Description = "Класичні червоні сигарети", Price = 85.50m },
                new Product { Id = 2, Name = "Тютюн \"Mint Freeze\" (50г)", Description = "М'ятний тютюн для кальяну", Price = 423.00m },
                new Product { Id = 3, Name = "Одноразка \"Mango Bomb\" (800 тяг)", Description = "Солодкий манговий смак", Price = 200.00m }
            );
        }
    }
}
