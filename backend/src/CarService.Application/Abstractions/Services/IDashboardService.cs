using CarService.Application.Dashboard.Dtos;

namespace CarService.Application.Abstractions.Services;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken ct);
}

