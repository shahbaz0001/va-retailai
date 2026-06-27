using CarService.Application.Common;
using CarService.Application.Vehicles.Dtos;

namespace CarService.Application.Abstractions.Services;

public interface IVehicleService
{
    Task<PagedResult<VehicleDto>> GetVehiclesAsync(int page, int pageSize, string? search, CancellationToken ct);
    Task<VehicleDto?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<VehicleDto?> GetByVehicleNumberAsync(string vehicleNumber, CancellationToken ct);
    Task<VehicleDto> CreateAsync(CreateVehicleDto dto, CancellationToken ct);
    Task<VehicleDto?> UpdateAsync(Guid id, UpdateVehicleDto dto, CancellationToken ct);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct);
}

