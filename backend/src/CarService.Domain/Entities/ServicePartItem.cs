using CarService.Domain.Common;

namespace CarService.Domain.Entities;

public class ServicePartItem : SoftDeletableEntity
{
    public Guid Id { get; set; }

    public Guid ServiceHistoryId { get; set; }
    public ServiceHistory? ServiceHistory { get; set; }

    public string PartName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}

