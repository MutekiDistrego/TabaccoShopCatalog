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
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasData(
                new Category { Id = 1, Name = "Сигарети", Description = "Різні види сигарет" },
                new Category { Id = 2, Name = "Тютюн для кальяну", Description = "Ароматизований тютюн для кальянів" },
                new Category { Id = 3, Name = "Одноразові електронні сигарети", Description = "Disposable vapes" }
            );
        }
    }
}
