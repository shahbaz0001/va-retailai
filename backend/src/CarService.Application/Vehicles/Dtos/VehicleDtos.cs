namespace CarService.Application.Vehicles.Dtos;

public record VehicleDto(
    Guid Id,
    Guid CustomerId,
    string VehicleNumber,
    string Brand,
    string Model,
    string? FuelType,
    int? Year,
    string? ChassisNumber,
    string? EngineNumber,
    string CustomerName,
    string CustomerMobileNumber
);

public record CreateVehicleDto(
    Guid CustomerId,
    string VehicleNumber,
    string Brand,
    string Model,
    string? FuelType,
    int? Year,
    string? ChassisNumber,
    string? EngineNumber
);

public record UpdateVehicleDto(
    Guid CustomerId,
    string VehicleNumber,
    string Brand,
    string Model,
    string? FuelType,
    int? Year,
    string? ChassisNumber,
    string? EngineNumber
);

