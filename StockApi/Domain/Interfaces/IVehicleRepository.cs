using StockApi.Application.Dtos.Request;
using StockApi.Domain.Entities;

namespace StockApi.Domain.Interfaces
{
    public interface IVehicleRepository
    {
        Task<IEnumerable<Vehicle>> GetAllAsync(VehicleFromQueryRequestDto dto, CancellationToken cancellationToken);
        Task<Vehicle?> GetByIdAsync(long id, CancellationToken cancellationToken);
        Task<Vehicle> AddAsync(Vehicle vehicle, CancellationToken cancellationToken);
        Task<Vehicle> UpdateAsync(Vehicle vehicle, CancellationToken cancellationToken);
        Task<Vehicle> RemoveAsync(long id, CancellationToken cancellationToken);
    }
}
