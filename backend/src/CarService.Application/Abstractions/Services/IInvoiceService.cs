using CarService.Application.Invoices.Dtos;

namespace CarService.Application.Abstractions.Services;

public interface IInvoiceService
{
    Task<InvoiceDto?> GetByInvoiceNoAsync(string invoiceNo, CancellationToken ct);
    Task<InvoiceDto?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<InvoiceDto> CreateFromServiceAsync(Guid serviceId, CreateInvoiceFromServiceDto dto, CancellationToken ct);
}

