using CarService.Domain.Common;
using CarService.Domain.Enums;

namespace CarService.Domain.Entities;

public class Booking : SoftDeletableEntity
{
    public Guid Id { get; set; }

    public Guid VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }

    public DateTime BookingDate { get; set; }
    public ServiceType ServiceType { get; set; }
    public BookingStatus Status { get; set; }
    public string? Notes { get; set; }

    public Guid? ConvertedServiceHistoryId { get; set; }
}

