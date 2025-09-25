using StockApi.Application.Dtos.Request;
using StockApi.Domain.Entities;
using StockApi.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace StockApi.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetAllAsync(ProductFromQueryRequestDto dto, CancellationToken cancellationToken)
        {
            var products = await _context.Products
                                    .AsNoTracking()
                                    .Where(x =>
                                        (dto.AccountId == null || x.AccountId == dto.AccountId)
                                        && (dto.ManufacturerId == null || x.ManufacturerId == dto.ManufacturerId)
                                        && (dto.ModelId == null || x.ModelId == dto.ModelId)
                                        && (dto.VersionId == null || x.VersionId == dto.VersionId)
                                        && (dto.ColorId == null || x.ColorId == dto.ColorId)
                                    )
                                    .ToListAsync(cancellationToken);

            if (dto.Page.HasValue && dto.RowsPerPage.HasValue)
            {
                products = products
                               .Skip((dto.Page.Value - 1) * dto.RowsPerPage.Value)
                               .Take(dto.RowsPerPage.Value)
                               .ToList();
            }

            return products;
        }

        public async Task<Product?> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            return await _context.Products
                            .AsNoTracking()
                            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task<Product> AddAsync(Product product, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _context.Products.AddAsync(product, cancellationToken);

                _context.SaveChanges();

                return entity.Entity;
            }catch (Exception ex)
            {
                throw new Exception("Erro ao adicionar o produto: " + ex.InnerException?.Message, ex);
            }
        }

        public async Task<Product> UpdateAsync(Product product, CancellationToken cancellationToken)
        {
            var entity = _context.Products.Update(product);

            await _context.SaveChangesAsync(cancellationToken);

            return entity.Entity;
        }

        public async Task<Product> RemoveAsync(long id, CancellationToken cancellationToken)
        {
            var entity = await _context.Products.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (entity == null)
            {
                return null!;
            }

            _context.Products.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return entity;
        }
    }
}
