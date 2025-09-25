using StockApi.Application.Dtos.Request;
using StockApi.Domain.Entities;

namespace StockApi.Domain.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync(ProductFromQueryRequestDto dto, CancellationToken cancellationToken);
        Task<Product?> GetByIdAsync(long id, CancellationToken cancellationToken);
        Task<Product> AddAsync(Product product, CancellationToken cancellationToken);
        Task<Product> UpdateAsync(Product product, CancellationToken cancellationToken);
        Task<Product> RemoveAsync(long id, CancellationToken cancellationToken);
    }
}
