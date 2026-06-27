using AutoMapper;
using AutoMapper.QueryableExtensions;
using CarService.Application.Abstractions.Services;
using CarService.Application.Invoices.Dtos;
using CarService.Domain.Entities;
using CarService.Domain.Enums;
using CarService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CarService.Infrastructure.Services;

public class InvoiceService : IInvoiceService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;

    public InvoiceService(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public Task<InvoiceDto?> GetByInvoiceNoAsync(string invoiceNo, CancellationToken ct)
    {
        invoiceNo = invoiceNo.Trim();
        return _db.Invoices
            .AsNoTracking()
            .Include(i => i.ServiceHistory)
            .ThenInclude(s => s!.Vehicle)
            .Where(i => i.InvoiceNo == invoiceNo)
            .ProjectTo<InvoiceDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(ct);
    }

    public Task<InvoiceDto?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return _db.Invoices
            .AsNoTracking()
            .Include(i => i.ServiceHistory)
            .ThenInclude(s => s!.Vehicle)
            .Where(i => i.Id == id)
            .ProjectTo<InvoiceDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<InvoiceDto> CreateFromServiceAsync(Guid serviceId, CreateInvoiceFromServiceDto dto, CancellationToken ct)
    {
        var service = await _db.ServiceHistories
            .Include(s => s.Vehicle)
            .FirstOrDefaultAsync(s => s.Id == serviceId, ct)
            ?? throw new InvalidOperationException("Service not found.");

        var existing = await _db.Invoices.FirstOrDefaultAsync(i => i.ServiceHistoryId == serviceId, ct);
        if (existing is not null)
        {
            await _db.Entry(existing).Reference(x => x.ServiceHistory).LoadAsync(ct);
            await _db.Entry(existing.ServiceHistory!).Reference(x => x.Vehicle).LoadAsync(ct);
            return _mapper.Map<InvoiceDto>(existing);
        }

        var subtotal = service.TotalCost;
        var taxRate = dto.TaxRatePercent;
        var taxAmount = Math.Round(subtotal * (taxRate / 100m), 2, MidpointRounding.AwayFromZero);
        var total = subtotal + taxAmount;

        var invoice = new Invoice
        {
            Id = Guid.NewGuid(),
            InvoiceNo = GenerateInvoiceNo(),
            ServiceHistoryId = serviceId,
            Subtotal = subtotal,
            TaxRatePercent = taxRate,
            TaxAmount = taxAmount,
            TotalAmount = total,
            PaymentStatus = PaymentStatus.Unpaid
        };

        _db.Invoices.Add(invoice);
        await _db.SaveChangesAsync(ct);

        invoice.ServiceHistory = service;
        return _mapper.Map<InvoiceDto>(invoice);
    }

    private static string GenerateInvoiceNo()
        => $"INV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
}

