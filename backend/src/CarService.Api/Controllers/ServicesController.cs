using CarService.Application.Abstractions.Services;
using CarService.Application.Services.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarService.Api.Controllers;

[ApiController]
[Route("services")]
[Authorize]
public class ServicesController : ControllerBase
{
    private readonly IServiceHistoryService _service;
    private readonly IDashboardService _dashboard;

    public ServicesController(IServiceHistoryService service, IDashboardService dashboard)
    {
        _service = service;
        _dashboard = dashboard;
    }

    [HttpGet("by-vehicle/{vehicleNumber}")]
    public async Task<ActionResult<object>> ByVehicle(
        [FromRoute] string vehicleNumber,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
        => Ok(await _service.GetByVehicleNumberAsync(vehicleNumber, page, pageSize, ct));

    [HttpPost]
    [Authorize(Policy = "ServiceManager")]
    public async Task<ActionResult<ServiceHistoryDto>> Create([FromBody] CreateServiceHistoryDto dto, CancellationToken ct)
        => Ok(await _service.CreateAsync(dto, ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ServiceHistoryDto>> GetById([FromRoute] Guid id, CancellationToken ct)
    {
        var item = await _service.GetByIdAsync(id, ct);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpGet("dashboard-summary")]
    public async Task<ActionResult<object>> DashboardSummary(CancellationToken ct)
        => Ok(await _dashboard.GetSummaryAsync(ct));
}

