using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TabaccoShopCatalog.BLL.DTOs;
using TabaccoShopCatalog.BLL.Interfaces;
using TabaccoShopCatalog.DAL.Interfaces;
using TabaccoShopCatalog.DAL.UnitOfWork;
using TabaccoShopCatalog.Domain.Entities;

namespace TabaccoShopCatalog.BLL.Services
{
    public class ProductCategoryService : IProductCategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductCategoryService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductCategoryDto>> GetAllAsync()
        {
            var items = await _unitOfWork.ProductCategories.GetAllAsync();
            return _mapper.Map<IEnumerable<ProductCategoryDto>>(items);
        }

        public async Task<ProductCategoryDto?> GetByIdAsync(int id)
        {
            var item = await _unitOfWork.ProductCategories.GetByIdAsync(id);
            return _mapper.Map<ProductCategoryDto?>(item);
        }

        public async Task<ProductCategoryDto> CreateAsync(ProductCategoryDto dto)
        {
            var entity = _mapper.Map<ProductCategory>(dto);
            await _unitOfWork.ProductCategories.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<ProductCategoryDto>(entity);
        }

        public async Task<ProductCategoryDto> UpdateAsync(int id, ProductCategoryDto dto)
        {
            var existing = await _unitOfWork.ProductCategories.GetByIdAsync(id);
            if (existing == null)
                throw new KeyNotFoundException($"ProductCategory with id {id} not found");

            _mapper.Map(dto, existing);
            await _unitOfWork.ProductCategories.UpdateAsync(existing);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<ProductCategoryDto>(existing);
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _unitOfWork.ProductCategories.GetByIdAsync(id);
            if (existing == null)
                throw new KeyNotFoundException($"ProductCategory with id {id} not found");

            await _unitOfWork.ProductCategories.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
