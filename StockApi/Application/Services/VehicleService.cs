using StockApi.Application.Dtos.Request;
using StockApi.Application.Dtos.Response;
using StockApi.Application.Interfaces;
using StockApi.Domain.Entities;
using StockApi.Domain.Interfaces;
using AutoMapper;

namespace StockApi.Application.Services
{
    public class VehicleService : IVehicleService
    {
        private readonly IVehicleRepository _vehicleRepository;
        private readonly IMapper _mapper;

        public VehicleService(IVehicleRepository vehicleRepository, IMapper mapper)
        {
            _vehicleRepository = vehicleRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<VehicleResponseDto>> GetAllVehiclesAsync(VehicleFromQueryRequestDto dto, CancellationToken cancellationToken)
        {
            var response = await _vehicleRepository.GetAllAsync(dto, cancellationToken);

            return _mapper.Map<IEnumerable<VehicleResponseDto>>(response);
        }

        public async Task<VehicleResponseDto?> GetVehicleByIdAsync(long id, CancellationToken cancellationToken)
        {
            var response = await _vehicleRepository.GetByIdAsync(id, cancellationToken);

            return response == null ? null : _mapper.Map<VehicleResponseDto>(response);
        }
        public async Task<VehicleResponseDto> AddVehicleAsync(VehicleRequestDto dto, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<Vehicle>(dto);

            var response = await _vehicleRepository.AddAsync(entity, cancellationToken);

            return _mapper.Map<VehicleResponseDto>(response);
        }

        public async Task<VehicleResponseDto> UpdateVehicleAsync(VehicleRequestDto dto, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<Vehicle>(dto);

            var response = await _vehicleRepository.UpdateAsync(entity, cancellationToken);

            return _mapper.Map<VehicleResponseDto>(response);
        }

        public async Task<VehicleResponseDto> RemoveVehicleAsync(long id, CancellationToken cancellationToken)
        {
            var response = await _vehicleRepository.RemoveAsync(id, cancellationToken);

            return _mapper.Map<VehicleResponseDto>(response); throw new NotImplementedException();
        }
      
    }
}
