using AutoMapper;
using AutoMapper.QueryableExtensions;
using CarService.Application.Abstractions.Services;
using CarService.Application.Common;
using CarService.Application.Services.Dtos;
using CarService.Domain.Entities;
using CarService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CarService.Infrastructure.Services;

public class ServiceHistoryService : IServiceHistoryService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;

    public ServiceHistoryService(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<PagedResult<ServiceHistoryDto>> GetByVehicleNumberAsync(string vehicleNumber, int page, int pageSize, CancellationToken ct)
    {
        page = Pagination.NormalizePage(page);
        pageSize = Pagination.NormalizePageSize(pageSize);

        vehicleNumber = vehicleNumber.Trim();

        var q = _db.ServiceHistories
            .AsNoTracking()
            .Include(s => s.Vehicle)
            .Include(s => s.PartsUsed)
            .Where(s => s.Vehicle != null && s.Vehicle.VehicleNumber == vehicleNumber);

        var total = await q.CountAsync(ct);
        var items = await q
            .OrderByDescending(s => s.ServiceDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ProjectTo<ServiceHistoryDto>(_mapper.ConfigurationProvider)
            .ToListAsync(ct);

        return new PagedResult<ServiceHistoryDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    public async Task<ServiceHistoryDto?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return await _db.ServiceHistories
            .AsNoTracking()
            .Include(s => s.Vehicle)
            .Include(s => s.PartsUsed)
            .Where(s => s.Id == id)
            .ProjectTo<ServiceHistoryDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<ServiceHistoryDto> CreateAsync(CreateServiceHistoryDto dto, CancellationToken ct)
    {
        var vehicle = await _db.Vehicles.FirstOrDefaultAsync(v => v.Id == dto.VehicleId, ct)
            ?? throw new InvalidOperationException("Vehicle not found.");

        var entity = new ServiceHistory
        {
            Id = Guid.NewGuid(),
            VehicleId = dto.VehicleId,
            ServiceDate = dto.ServiceDate,
            OdometerKm = dto.OdometerKm,
            ServiceType = dto.ServiceType,
            WorkDescription = dto.WorkDescription,
            LaborCost = dto.LaborCost,
            NextServiceDate = dto.NextServiceDate,
            NextServiceKm = dto.NextServiceKm,
            TechnicianName = dto.TechnicianName
        };

        var parts = new List<ServicePartItem>();
        foreach (var p in dto.PartsUsed ?? Array.Empty<CreateServicePartItemDto>())
        {
            var lineTotal = Math.Round(p.Quantity * p.UnitPrice, 2, MidpointRounding.AwayFromZero);
            parts.Add(new ServicePartItem
            {
                Id = Guid.NewGuid(),
                ServiceHistoryId = entity.Id,
                PartName = p.PartName,
                Quantity = p.Quantity,
                UnitPrice = p.UnitPrice,
                LineTotal = lineTotal
            });
        }

        entity.PartsCost = parts.Sum(x => x.LineTotal);
        entity.TotalCost = entity.LaborCost + entity.PartsCost;

        entity.PartsUsed = parts;

        _db.ServiceHistories.Add(entity);
        await _db.SaveChangesAsync(ct);

        // Ensure navs for mapping
        entity.Vehicle = vehicle;

        return _mapper.Map<ServiceHistoryDto>(entity);
    }
}

