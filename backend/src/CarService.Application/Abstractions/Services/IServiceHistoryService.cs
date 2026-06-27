using CarService.Application.Common;
using CarService.Application.Services.Dtos;

namespace CarService.Application.Abstractions.Services;

public interface IServiceHistoryService
{
    Task<PagedResult<ServiceHistoryDto>> GetByVehicleNumberAsync(string vehicleNumber, int page, int pageSize, CancellationToken ct);
    Task<ServiceHistoryDto?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<ServiceHistoryDto> CreateAsync(CreateServiceHistoryDto dto, CancellationToken ct);
}

