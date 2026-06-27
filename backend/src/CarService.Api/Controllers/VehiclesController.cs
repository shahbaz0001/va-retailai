using CarService.Application.Abstractions.Services;
using CarService.Application.Vehicles.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarService.Api.Controllers;

[ApiController]
[Route("vehicles")]
[Authorize]
public class VehiclesController : ControllerBase
{
    private readonly IVehicleService _service;

    public VehiclesController(IVehicleService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<object>> Get([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null, CancellationToken ct = default)
        => Ok(await _service.GetVehiclesAsync(page, pageSize, search, ct));

    [HttpGet("{vehicleNumber}")]
    public async Task<ActionResult<VehicleDto>> GetByVehicleNumber([FromRoute] string vehicleNumber, CancellationToken ct)
    {
        var item = await _service.GetByVehicleNumberAsync(vehicleNumber, ct);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    [Authorize(Policy = "ServiceManager")]
    public async Task<ActionResult<VehicleDto>> Create([FromBody] CreateVehicleDto dto, CancellationToken ct)
        => Ok(await _service.CreateAsync(dto, ct));

    [HttpPut("{id:guid}")]
    [Authorize(Policy = "ServiceManager")]
    public async Task<ActionResult<VehicleDto>> Update([FromRoute] Guid id, [FromBody] UpdateVehicleDto dto, CancellationToken ct)
    {
        var item = await _service.UpdateAsync(id, dto, ct);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "Admin")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken ct)
        => await _service.DeleteAsync(id, ct) ? NoContent() : NotFound();
}

