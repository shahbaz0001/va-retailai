using AutoMapper;
using AutoMapper.QueryableExtensions;
using CarService.Application.Abstractions.Services;
using CarService.Application.Common;
using CarService.Application.Vehicles.Dtos;
using CarService.Domain.Entities;
using CarService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CarService.Infrastructure.Services;

public class VehicleService : IVehicleService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;

    public VehicleService(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<PagedResult<VehicleDto>> GetVehiclesAsync(int page, int pageSize, string? search, CancellationToken ct)
    {
        page = Pagination.NormalizePage(page);
        pageSize = Pagination.NormalizePageSize(pageSize);

        var q = _db.Vehicles
            .AsNoTracking()
            .Include(v => v.Customer)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            q = q.Where(v =>
                v.VehicleNumber.Contains(search) ||
                v.Brand.Contains(search) ||
                v.Model.Contains(search) ||
                (v.Customer != null && (v.Customer.Name.Contains(search) || v.Customer.MobileNumber.Contains(search))));
        }

        var total = await q.CountAsync(ct);
        var items = await q
            .OrderBy(v => v.VehicleNumber)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ProjectTo<VehicleDto>(_mapper.ConfigurationProvider)
            .ToListAsync(ct);

        return new PagedResult<VehicleDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    public async Task<VehicleDto?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return await _db.Vehicles
            .AsNoTracking()
            .Include(v => v.Customer)
            .Where(v => v.Id == id)
            .ProjectTo<VehicleDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<VehicleDto?> GetByVehicleNumberAsync(string vehicleNumber, CancellationToken ct)
    {
        vehicleNumber = vehicleNumber.Trim();
        return await _db.Vehicles
            .AsNoTracking()
            .Include(v => v.Customer)
            .Where(v => v.VehicleNumber == vehicleNumber)
            .ProjectTo<VehicleDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<VehicleDto> CreateAsync(CreateVehicleDto dto, CancellationToken ct)
    {
        var entity = _mapper.Map<Vehicle>(dto);
        entity.Id = Guid.NewGuid();

        _db.Vehicles.Add(entity);
        await _db.SaveChangesAsync(ct);

        await _db.Entry(entity).Reference(x => x.Customer).LoadAsync(ct);
        return _mapper.Map<VehicleDto>(entity);
    }

    public async Task<VehicleDto?> UpdateAsync(Guid id, UpdateVehicleDto dto, CancellationToken ct)
    {
        var entity = await _db.Vehicles.Include(v => v.Customer).FirstOrDefaultAsync(v => v.Id == id, ct);
        if (entity is null) return null;

        entity.CustomerId = dto.CustomerId;
        entity.VehicleNumber = dto.VehicleNumber;
        entity.Brand = dto.Brand;
        entity.Model = dto.Model;
        entity.FuelType = dto.FuelType;
        entity.Year = dto.Year;
        entity.ChassisNumber = dto.ChassisNumber;
        entity.EngineNumber = dto.EngineNumber;

        await _db.SaveChangesAsync(ct);

        await _db.Entry(entity).Reference(x => x.Customer).LoadAsync(ct);
        return _mapper.Map<VehicleDto>(entity);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
    {
        var entity = await _db.Vehicles.FirstOrDefaultAsync(v => v.Id == id, ct);
        if (entity is null) return false;

        _db.Vehicles.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}

