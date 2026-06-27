using CarService.Domain.Common;
using CarService.Domain.Enums;

namespace CarService.Domain.Entities;

public class Invoice : SoftDeletableEntity
{
    public Guid Id { get; set; }

    public string InvoiceNo { get; set; } = string.Empty;

    public Guid ServiceHistoryId { get; set; }
    public ServiceHistory? ServiceHistory { get; set; }

    public decimal Subtotal { get; set; }
    public decimal TaxRatePercent { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }

    public PaymentStatus PaymentStatus { get; set; }
}

