using CarService.Domain.Enums;

namespace CarService.Application.Services.Dtos;

public record ServicePartItemDto(
    Guid Id,
    string PartName,
    decimal Quantity,
    decimal UnitPrice,
    decimal LineTotal
);

public record ServiceHistoryDto(
    Guid Id,
    Guid VehicleId,
    string VehicleNumber,
    DateTime ServiceDate,
    int? OdometerKm,
    ServiceType ServiceType,
    string? WorkDescription,
    decimal LaborCost,
    decimal PartsCost,
    decimal TotalCost,
    DateTime? NextServiceDate,
    int? NextServiceKm,
    string? TechnicianName,
    IReadOnlyList<ServicePartItemDto> PartsUsed
);

public record CreateServicePartItemDto(
    string PartName,
    decimal Quantity,
    decimal UnitPrice
);

public record CreateServiceHistoryDto(
    Guid VehicleId,
    DateTime ServiceDate,
    int? OdometerKm,
    ServiceType ServiceType,
    string? WorkDescription,
    decimal LaborCost,
    DateTime? NextServiceDate,
    int? NextServiceKm,
    string? TechnicianName,
    IReadOnlyList<CreateServicePartItemDto> PartsUsed
);

