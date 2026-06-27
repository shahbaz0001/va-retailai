using CarService.Domain.Common;

namespace CarService.Domain.Entities;

public class Customer : SoftDeletableEntity
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Address { get; set; }

    public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}

