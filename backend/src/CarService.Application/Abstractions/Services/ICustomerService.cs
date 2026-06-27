using CarService.Application.Common;
using CarService.Application.Customers.Dtos;

namespace CarService.Application.Abstractions.Services;

public interface ICustomerService
{
    Task<PagedResult<CustomerDto>> GetCustomersAsync(int page, int pageSize, string? search, CancellationToken ct);
    Task<CustomerDto?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<CustomerDto> CreateAsync(CreateCustomerDto dto, CancellationToken ct);
    Task<CustomerDto?> UpdateAsync(Guid id, UpdateCustomerDto dto, CancellationToken ct);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<CustomerVehicleDto>> GetCustomerVehiclesAsync(Guid customerId, CancellationToken ct);
    Task<CustomerDto?> GetByNameAsync(string name, CancellationToken ct);
    Task<CustomerRetellDto?> GetByMobileAsync(string mobile, CancellationToken ct);
}

public record CustomerVehicleDto(
    Guid VehicleId,
    string VehicleNumber,
    string Brand,
    string Model
);

