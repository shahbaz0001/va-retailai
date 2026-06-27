using CarService.Domain.Common;

namespace CarService.Domain.Entities;

public class Vehicle : SoftDeletableEntity
{
    public Guid Id { get; set; }

    public Guid CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public string VehicleNumber { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string? FuelType { get; set; }
    public int? Year { get; set; }
    public string? ChassisNumber { get; set; }
    public string? EngineNumber { get; set; }

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public ICollection<ServiceHistory> ServiceHistories { get; set; } = new List<ServiceHistory>();
}

