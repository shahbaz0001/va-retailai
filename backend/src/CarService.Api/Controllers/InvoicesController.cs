using CarService.Application.Abstractions.Services;
using CarService.Application.Invoices.Dtos;
using CarService.Api.Pdf;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;

namespace CarService.Api.Controllers;

[ApiController]
[Route("invoices")]
[Authorize]
public class InvoicesController : ControllerBase
{
    private readonly IInvoiceService _service;

    public InvoicesController(IInvoiceService service)
    {
        _service = service;
    }

    [HttpPost("from-service/{serviceId:guid}")]
    [Authorize(Policy = "ServiceManager")]
    public async Task<ActionResult<InvoiceDto>> CreateFromService([FromRoute] Guid serviceId, [FromBody] CreateInvoiceFromServiceDto dto, CancellationToken ct)
        => Ok(await _service.CreateFromServiceAsync(serviceId, dto, ct));

    [HttpGet("{invoiceNo}")]
    public async Task<ActionResult<InvoiceDto>> GetByInvoiceNo([FromRoute] string invoiceNo, CancellationToken ct)
    {
        var item = await _service.GetByInvoiceNoAsync(invoiceNo, ct);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpGet("{id:guid}/pdf")]
    public async Task<IActionResult> Pdf([FromRoute] Guid id, CancellationToken ct)
    {
        var invoice = await _service.GetByIdAsync(id, ct);
        if (invoice is null) return NotFound();

        var doc = new InvoicePdfDocument(invoice);
        var bytes = doc.GeneratePdf();
        return File(bytes, "application/pdf", $"{invoice.InvoiceNo}.pdf");
    }
}

