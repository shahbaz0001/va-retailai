using CarService.Application.Abstractions.Services;
using CarService.Application.Customers.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace CarService.Api.Controllers;

public record GetByNameRequest([property: JsonPropertyName("customer_name")] string Name);
public record GetByMobileRequest([property: JsonPropertyName("customer_mobile")] string Mobile);

[ApiController]
[Route("customers")]
[Authorize]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _service;

    public CustomersController(ICustomerService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<object>> Get([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null, CancellationToken ct = default)
        => Ok(await _service.GetCustomersAsync(page, pageSize, search, ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CustomerDto>> GetById([FromRoute] Guid id, CancellationToken ct)
    {
        var item = await _service.GetByIdAsync(id, ct);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost("get-by-name")]
    public async Task<ActionResult<CustomerDto>> GetByName([FromBody] GetByNameRequest request, CancellationToken ct)
    {
        var item = await _service.GetByNameAsync(request.Name, ct);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost("get-by-mobile")]
    public async Task<ActionResult<CustomerDto>> GetByMobile([FromBody] GetByMobileRequest request, CancellationToken ct)
    {
        var item = await _service.GetByMobileAsync(request.Mobile, ct);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    [Authorize(Policy = "ServiceManager")]
    public async Task<ActionResult<CustomerDto>> Create([FromBody] CreateCustomerDto dto, CancellationToken ct)
        => Ok(await _service.CreateAsync(dto, ct));

    [HttpPut("{id:guid}")]
    [Authorize(Policy = "ServiceManager")]
    public async Task<ActionResult<CustomerDto>> Update([FromRoute] Guid id, [FromBody] UpdateCustomerDto dto, CancellationToken ct)
    {
        var item = await _service.UpdateAsync(id, dto, ct);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "Admin")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken ct)
        => await _service.DeleteAsync(id, ct) ? NoContent() : NotFound();

    [HttpGet("{id:guid}/vehicles")]
    public async Task<ActionResult<object>> Vehicles([FromRoute] Guid id, CancellationToken ct)
        => Ok(await _service.GetCustomerVehiclesAsync(id, ct));
}

