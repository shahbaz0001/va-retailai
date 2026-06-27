using CarService.Domain.Common;
using CarService.Domain.Enums;

namespace CarService.Domain.Entities;

public class ServiceHistory : SoftDeletableEntity
{
    public Guid Id { get; set; }

    public Guid VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }

    public DateTime ServiceDate { get; set; }
    public int? OdometerKm { get; set; }
    public ServiceType ServiceType { get; set; }

    public string? WorkDescription { get; set; }

    public decimal LaborCost { get; set; }
    public decimal PartsCost { get; set; }
    public decimal TotalCost { get; set; }

    public DateTime? NextServiceDate { get; set; }
    public int? NextServiceKm { get; set; }

    public string? TechnicianName { get; set; }

    public ICollection<ServicePartItem> PartsUsed { get; set; } = new List<ServicePartItem>();

    public Invoice? Invoice { get; set; }
}

