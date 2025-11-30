using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TabaccoShopCatalog.BLL.DTOs;
using TabaccoShopCatalog.Domain.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TabaccoShopCatalog.BLL.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Category, CategoryDto>()
                .ForMember(dest => dest.ProductCount, opt => opt.MapFrom(src => src.ProductCategories.Count))
                .ReverseMap();

            CreateMap<CategoryCreateDto, Category>();

            CreateMap<Product, ProductDto>()
                .ForMember(dest => dest.Categories, opt => opt.MapFrom(src =>
                    src.ProductCategories.Select(pc => pc.Category)))
                .ReverseMap();

            CreateMap<ProductCreateDto, Product>();

            CreateMap<ProductDetail, ProductDetailDto>().ReverseMap();
            CreateMap<ProductDetailCreateDto, ProductDetail>();

            CreateMap<ProductCategory, ProductCategoryDto>().ReverseMap();
            CreateMap<DateTimeOffset, DateTime>().ConvertUsing(dto => dto.DateTime);
            CreateMap<DateTime, DateTimeOffset>().ConvertUsing(dt => new DateTimeOffset(dt));

        }
    }
}
