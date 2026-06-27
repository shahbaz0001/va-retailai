using CarService.Domain.Enums;

namespace CarService.Application.Invoices.Dtos;

public record InvoiceDto(
    Guid Id,
    string InvoiceNo,
    Guid ServiceHistoryId,
    string VehicleNumber,
    decimal Subtotal,
    decimal TaxRatePercent,
    decimal TaxAmount,
    decimal TotalAmount,
    PaymentStatus PaymentStatus
);

public record CreateInvoiceFromServiceDto(
    decimal TaxRatePercent
);

