using StockApi.Application.Dtos.Request;
using StockApi.Application.Dtos.Response;

namespace StockApi.Application.Interfaces
{
    public interface IVehicleService
    {
        Task<IEnumerable<VehicleResponseDto>> GetAllVehiclesAsync(VehicleFromQueryRequestDto dto, CancellationToken cancellationToken);
        Task<VehicleResponseDto?> GetVehicleByIdAsync(long id, CancellationToken cancellationToken);
        Task<VehicleResponseDto> AddVehicleAsync(VehicleRequestDto dto, CancellationToken cancellationToken);
        Task<VehicleResponseDto> UpdateVehicleAsync(VehicleRequestDto dto, CancellationToken cancellationToken);
        Task<VehicleResponseDto> RemoveVehicleAsync(long id, CancellationToken cancellationToken);
    }
}
