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
   

    public class ProductDetailService : IProductDetailService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductDetailService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductDetailDto>> GetAllAsync()
        {
            var details = await _unitOfWork.ProductDetail.GetAllAsync();
            return _mapper.Map<IEnumerable<ProductDetailDto>>(details);
        }

        public async Task<ProductDetailDto?> GetByIdAsync(int id)
        {
            var detail = await _unitOfWork.ProductDetail.GetByIdAsync(id);
            return _mapper.Map<ProductDetailDto?>(detail);
        }

        public async Task<ProductDetailDto> CreateAsync(ProductDetailDto dto)
        {
            var entity = _mapper.Map<ProductDetail>(dto);
            await _unitOfWork.ProductDetail.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<ProductDetailDto>(entity);
        }

        public async Task<ProductDetailDto> UpdateAsync(int id, ProductDetailDto dto)
        {
            var existing = await _unitOfWork.ProductDetail.GetByIdAsync(id);
            if (existing == null)
                throw new KeyNotFoundException($"ProductDetail with id {id} not found");

            _mapper.Map(dto, existing);
            await _unitOfWork.ProductDetail.UpdateAsync(existing);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<ProductDetailDto>(existing);
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _unitOfWork.ProductDetail.GetByIdAsync(id);
            if (existing == null)
                throw new KeyNotFoundException($"ProductDetail with id {id} not found");

            await _unitOfWork.ProductDetail.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
