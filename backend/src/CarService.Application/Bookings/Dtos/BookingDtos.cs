using CarService.Domain.Enums;
using System.Text.Json.Serialization;

namespace CarService.Application.Bookings.Dtos;

public record BookingDto(
    Guid Id,
    Guid VehicleId,
    string VehicleNumber,
    DateTime BookingDate,
    ServiceType ServiceType,
    BookingStatus Status,
    string? Notes,
    Guid? ConvertedServiceHistoryId
);

public record CreateBookingDto(
    Guid VehicleId,
    DateTime BookingDate,
    ServiceType ServiceType,
    BookingStatus Status,
    string? Notes
);

public record CreateBookingRetellDto(
    [property: JsonPropertyName("vehicle_id")] Guid VehicleId,
    [property: JsonPropertyName("booking_date")] DateTime BookingDate,
    [property: JsonPropertyName("notes")] string? Notes
);

public record UpdateBookingDto(
    Guid VehicleId,
    DateTime BookingDate,
    ServiceType ServiceType,
    BookingStatus Status,
    string? Notes
);

