using StockApi.Application.Dtos.Request;
using StockApi.Domain.Entities;
using StockApi.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace StockApi.Infrastructure.Repositories
{
    public class VehicleRepository : IVehicleRepository
    {
        private readonly AppDbContext _context;

        public VehicleRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Vehicle>> GetAllAsync(VehicleFromQueryRequestDto dto, CancellationToken cancellationToken)
        {
            var vehicle = await _context.Vehicles
                                    .AsNoTracking()
                                     .Where(x =>
                                        (dto.ProductId == null || x.ProductId == dto.ProductId) &&
                                        (dto.EspecieTypeId == null || x.EspecieTypeId == dto.EspecieTypeId) &&
                                        (dto.FuelId == null || x.FuelId == dto.FuelId) &&
                                        (dto.CategoryId == null || x.CategoryId == dto.CategoryId) &&
                                        (dto.CityId == null || x.CityId == dto.CityId) &&
                                        (string.IsNullOrEmpty(dto.RenavNumber) || x.RenavNumber == dto.RenavNumber) &&
                                        (dto.YearManufacture == null || x.YearManufacture == dto.YearManufacture) &&
                                        (dto.YearModel == null || x.YearModel == dto.YearModel) &&
                                        (string.IsNullOrEmpty(dto.Plate) || x.Plate == dto.Plate) &&
                                        (string.IsNullOrEmpty(dto.PreviousPlate) || x.PreviousPlate == dto.PreviousPlate) &&
                                        (string.IsNullOrEmpty(dto.ProvincePreviousPlate) || x.ProvincePreviousPlate == dto.ProvincePreviousPlate) &&
                                        (string.IsNullOrEmpty(dto.ChassisNumber) || x.ChassisNumber == dto.ChassisNumber) &&
                                        (dto.Capacity == null || x.Capacity == dto.Capacity) &&
                                        (string.IsNullOrEmpty(dto.Power) || x.Power == dto.Power) &&
                                        (string.IsNullOrEmpty(dto.CylinderCapacity) || x.CylinderCapacity == dto.CylinderCapacity) &&
                                        (dto.TotalWeight == 0 || x.TotalWeight == dto.TotalWeight) &&
                                        (string.IsNullOrEmpty(dto.ChassisMotor) || x.ChassisMotor == dto.ChassisMotor) &&
                                        (dto.Cmt == 0 || x.Cmt == dto.Cmt) &&
                                        (dto.NumberAxles == null || x.NumberAxles == dto.NumberAxles) &&
                                        (dto.CapacityQuantity == null || x.CapacityQuantity == dto.CapacityQuantity) &&
                                        (string.IsNullOrEmpty(dto.VehicleBody) || x.VehicleBody == dto.VehicleBody)
                                    )
                                    .ToListAsync(cancellationToken);

            if (dto.Page.HasValue && dto.RowsPerPage.HasValue)
            {
                vehicle = vehicle
                               .Skip((dto.Page.Value - 1) * dto.RowsPerPage.Value)
                               .Take(dto.RowsPerPage.Value)
                               .ToList();
            }

            return vehicle;
        }

        public async Task<Vehicle?> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            return await _context.Vehicles
                            .AsNoTracking()
                            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task<Vehicle> AddAsync(Vehicle vehicle, CancellationToken cancellationToken)
        {
            var entity = await _context.Vehicles.AddAsync(vehicle, cancellationToken);

            _context.SaveChanges();

            return entity.Entity;
        }

        public async Task<Vehicle> UpdateAsync(Vehicle vehicle, CancellationToken cancellationToken)
        {
            var entity = _context.Vehicles.Update(vehicle);

            await _context.SaveChangesAsync(cancellationToken);

            return entity.Entity;
        }

        public async Task<Vehicle> RemoveAsync(long id, CancellationToken cancellationToken)
        {
            var entity = await _context.Vehicles.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (entity == null)
            {
                return null!;
            }

            _context.Vehicles.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return entity;
        }
    }
}
