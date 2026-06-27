using CarService.Application.Abstractions.Services;
using CarService.Application.Bookings.Dtos;
using CarService.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarService.Api.Controllers;

[ApiController]
[Route("bookings")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _service;

    public BookingsController(IBookingService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<object>> Get(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null,
        [FromQuery] BookingStatus? status = null,
        [FromQuery] string? vehicleNumber = null,
        CancellationToken ct = default)
        => Ok(await _service.GetBookingsAsync(page, pageSize, from, to, status, vehicleNumber, ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BookingDto>> GetById([FromRoute] Guid id, CancellationToken ct)
    {
        var item = await _service.GetByIdAsync(id, ct);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    [Authorize(Policy = "ServiceManager")]
    public async Task<ActionResult<BookingDto>> Create([FromBody] CreateBookingDto dto, CancellationToken ct)
        => Ok(await _service.CreateAsync(dto, ct));

    [HttpPost("create-from-retell")]
    [Authorize(Policy = "ServiceManager")]
    public async Task<ActionResult<BookingDto>> CreateFromRetell([FromBody] CreateBookingRetellDto dto, CancellationToken ct)
    {
        var request = new CreateBookingDto(dto.VehicleId, dto.BookingDate, ServiceType.General, BookingStatus.Pending, dto.Notes);
        return Ok(await _service.CreateAsync(request, ct));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = "ServiceManager")]
    public async Task<ActionResult<BookingDto>> Update([FromRoute] Guid id, [FromBody] UpdateBookingDto dto, CancellationToken ct)
    {
        var item = await _service.UpdateAsync(id, dto, ct);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "Admin")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken ct)
        => await _service.DeleteAsync(id, ct) ? NoContent() : NotFound();

    [HttpPost("{id:guid}/convert-to-service")]
    [Authorize(Policy = "ServiceManager")]
    public async Task<ActionResult<object>> ConvertToService([FromRoute] Guid id, CancellationToken ct)
    {
        var serviceId = await _service.ConvertToServiceAsync(id, ct);
        return serviceId is null ? NotFound() : Ok(new { serviceHistoryId = serviceId });
    }
}

