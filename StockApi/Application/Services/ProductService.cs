using StockApi.Application.Dtos.Request;
using StockApi.Application.Dtos.Response;
using StockApi.Application.Interfaces;
using StockApi.Domain.Entities;
using StockApi.Domain.Interfaces;
using AutoMapper;

namespace StockApi.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public ProductService(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductResponseDto>> GetAllProductsAsync(ProductFromQueryRequestDto dto, CancellationToken cancellationToken)
        {
            var response = await _productRepository.GetAllAsync(dto, cancellationToken);

            return _mapper.Map<IEnumerable<ProductResponseDto>>(response);
        }

        public async Task<ProductResponseDto?> GetProductByIdAsync(long id, CancellationToken cancellationToken)
        {
            var response = await _productRepository.GetByIdAsync(id, cancellationToken);

            return response == null ? null : _mapper.Map<ProductResponseDto>(response);
        }

        public async Task<ProductResponseDto> AddProductAsync(ProductRequestDto dto, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<Product>(dto);

            var response = await _productRepository.AddAsync(entity, cancellationToken);

            return _mapper.Map<ProductResponseDto>(response);
        }

        public async Task<ProductResponseDto> UpdateProductAsync(ProductRequestDto dto, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<Product>(dto);

            var response = await _productRepository.UpdateAsync(entity, cancellationToken);

            return _mapper.Map<ProductResponseDto>(response);
        }

        public async Task<ProductResponseDto> RemoveProductAsync(long id, CancellationToken cancellationToken)
        {
            var response = await _productRepository.RemoveAsync(id, cancellationToken);

            return _mapper.Map<ProductResponseDto>(response); throw new NotImplementedException();
        }
    }
}
