using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TabaccoShopCatalog.BLL.DTOs;
using TabaccoShopCatalog.BLL.Exceptions;
using TabaccoShopCatalog.BLL.Interfaces;
using TabaccoShopCatalog.DAL.Interfaces;
using TabaccoShopCatalog.DAL.UnitOfWork;
using TabaccoShopCatalog.Domain.Entities;

namespace TabaccoShopCatalog.BLL.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        {
            var products = await _unitOfWork.Products.GetAllAsync();
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<ProductDto?> GetByIdAsync(long id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            return _mapper.Map<ProductDto?>(product);
        }

        public async Task<ProductDto> CreateAsync(ProductCreateDto dto)
        {
            var product = _mapper.Map<Product>(dto);
            await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.SaveChangesAsync();

            if (dto.CategoryIds != null && dto.CategoryIds.Any())
            {
                foreach (var categoryId in dto.CategoryIds)
                {
                    var pc = new ProductCategory { ProductId = product.Id, CategoryId = categoryId };
                    await _unitOfWork.ProductCategories.AddAsync(pc);
                }
                await _unitOfWork.SaveChangesAsync();
            }

            if (dto.Details != null && dto.Details.Any())
            {
                foreach (var detail in dto.Details)
                {
                    var detailEntity = _mapper.Map<ProductDetail>(detail);
                    detailEntity.ProductId = product.Id;
                    await _unitOfWork.ProductDetail.AddAsync(detailEntity);
                }
                await _unitOfWork.SaveChangesAsync();
            }

            return _mapper.Map<ProductDto>(product);
        }

        public async Task<ProductDto?> UpdatePriceAsync(long id, decimal newPrice)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null) return null;

            product.Price = newPrice;
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<ProductDto>(product);
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null)
                throw new EntityNotFoundException($"Category with ID {id} not found.");

            _unitOfWork.Products.Delete(product);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<PagedResponse<ProductDto>> GetPagedAsync(
    int page, int pageSize, string sortBy, string sortDir,
    string? name, decimal? minPrice, decimal? maxPrice)
        {
            var query = _unitOfWork.Products.Query();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(p => p.Name.ToLower().Contains(name.ToLower()));

            if (minPrice.HasValue)
                query = query.Where(p => p.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(p => p.Price <= maxPrice.Value);

            // на цьому пункты я добавляю сортування
            query = sortDir.ToLower() == "desc"
                ? query.OrderByDescending(p => EF.Property<object>(p, sortBy))
                : query.OrderBy(p => EF.Property<object>(p, sortBy));

            var total = await query.CountAsync();

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResponse<ProductDto>
            {
                Items = _mapper.Map<IEnumerable<ProductDto>>(items),
                TotalCount = total,
                Page = page,
                PageSize = pageSize
            };
        }
    }
}
