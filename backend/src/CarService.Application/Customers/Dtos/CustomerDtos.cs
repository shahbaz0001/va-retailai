namespace CarService.Application.Customers.Dtos;

public record CustomerDto(
    Guid Id,
    string Name,
    string MobileNumber,
    string? Email,
    string? Address,
    DateTime CreatedAt
);

public record CustomerRetellDto(
    Guid Id,
    string Name,
    string MobileNumber,
    string? Email,
    string? Address,
    DateTime CreatedAt,
    List<VehicleRetellDto> Vehicles
);

public record BookingRetellDto(Guid Id, Guid VehicleId, DateTime BookingDate);
public record ServiceHistoryRetellDto(Guid Id,
    Guid VehicleId,
    DateTime ServiceDate,
    int? OdometerKm,
    string WorkDescription,
    decimal LaborCost,
    decimal PartsCost,
    decimal TotalCost,
    DateTime? NextServiceDate,
    int? NextServiceKm,
    string TechnicianName);

public record VehicleRetellDto(Guid Id,
    Guid CustomerId,
    string VehicleNumber,
    string Brand,
    string Model,
    string FuelType,
    int? Year,
    List<BookingRetellDto> Bookings,
    List<ServiceHistoryRetellDto> ServiceHistories);

public record CreateCustomerDto(
    string Name,
    string MobileNumber,
    string? Email,
    string? Address
);

public record UpdateCustomerDto(
    string Name,
    string MobileNumber,
    string? Email,
    string? Address
);

