using AutoMapper;
using AutoMapper.QueryableExtensions;
using CarService.Application.Abstractions.Services;
using CarService.Application.Common;
using CarService.Application.Customers.Dtos;
using CarService.Domain.Entities;
using CarService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CarService.Infrastructure.Services;

public class CustomerService : ICustomerService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;

    public CustomerService(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<PagedResult<CustomerDto>> GetCustomersAsync(int page, int pageSize, string? search, CancellationToken ct)
    {
        page = Pagination.NormalizePage(page);
        pageSize = Pagination.NormalizePageSize(pageSize);

        var q = _db.Customers.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            q = q.Where(c => c.Name.Contains(search) || c.MobileNumber.Contains(search));
        }

        var total = await q.CountAsync(ct);
        var items = await q
            .OrderByDescending(c => c.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ProjectTo<CustomerDto>(_mapper.ConfigurationProvider)
            .ToListAsync(ct);

        return new PagedResult<CustomerDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    public async Task<CustomerDto?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return await _db.Customers
            .AsNoTracking()
            .Where(c => c.Id == id)
            .ProjectTo<CustomerDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<CustomerDto?> GetByNameAsync(string name, CancellationToken ct)
    {
        return await _db.Customers
            .AsNoTracking()
            .Where(c => c.Name == name)
            .ProjectTo<CustomerDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<CustomerRetellDto?> GetByMobileAsync(string mobile, CancellationToken ct)
    {
        return await _db.Customers
            .AsNoTracking()
            .Where(c => c.MobileNumber == mobile)
            .Select(c => new CustomerRetellDto(
                c.Id,
                c.Name,
                c.MobileNumber,
                c.Email,
                c.Address,
                c.CreatedAt,
                c.Vehicles.Select(v => new VehicleRetellDto(
                    v.Id,
                    v.CustomerId,
                    v.VehicleNumber,
                    v.Brand,
                    v.Model,
                    v.FuelType,
                    v.Year,
                    v.Bookings.Select(b => new BookingRetellDto(
                        b.Id,
                        b.VehicleId,
                        b.BookingDate
                    )).ToList(),
                    v.ServiceHistories.Select(s => new ServiceHistoryRetellDto(
                        s.Id,
                        s.VehicleId,
                        s.ServiceDate,
                        s.OdometerKm,
                        s.WorkDescription,
                        s.LaborCost,
                        s.PartsCost,
                        s.TotalCost,
                        s.NextServiceDate,
                        s.NextServiceKm,
                        s.TechnicianName
                    )).ToList()
                )).ToList()
            ))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<CustomerDto> CreateAsync(CreateCustomerDto dto, CancellationToken ct)
    {
        var entity = _mapper.Map<Customer>(dto);
        entity.Id = Guid.NewGuid();

        _db.Customers.Add(entity);
        await _db.SaveChangesAsync(ct);

        return _mapper.Map<CustomerDto>(entity);
    }

    public async Task<CustomerDto?> UpdateAsync(Guid id, UpdateCustomerDto dto, CancellationToken ct)
    {
        var entity = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (entity is null) return null;

        entity.Name = dto.Name;
        entity.MobileNumber = dto.MobileNumber;
        entity.Email = dto.Email;
        entity.Address = dto.Address;

        await _db.SaveChangesAsync(ct);
        return _mapper.Map<CustomerDto>(entity);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
    {
        var entity = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (entity is null) return false;

        _db.Customers.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<IReadOnlyList<CustomerVehicleDto>> GetCustomerVehiclesAsync(Guid customerId, CancellationToken ct)
    {
        return await _db.Vehicles
            .AsNoTracking()
            .Where(v => v.CustomerId == customerId)
            .OrderBy(v => v.VehicleNumber)
            .Select(v => new CustomerVehicleDto(v.Id, v.VehicleNumber, v.Brand, v.Model))
            .ToListAsync(ct);
    }
}

