using StockApi.Application.Dtos.Request;
using StockApi.Application.Dtos.Response;

namespace StockApi.Application.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductResponseDto>> GetAllProductsAsync(ProductFromQueryRequestDto dto, CancellationToken cancellationToken);
        Task<ProductResponseDto?> GetProductByIdAsync(long id, CancellationToken cancellationToken);
        Task<ProductResponseDto> AddProductAsync(ProductRequestDto dto, CancellationToken cancellationToken);
        Task<ProductResponseDto> UpdateProductAsync(ProductRequestDto dto, CancellationToken cancellationToken);
        Task<ProductResponseDto> RemoveProductAsync(long id, CancellationToken cancellationToken);
    }
}
