using AutoMapper;
using AutoMapper.QueryableExtensions;
using CarService.Application.Abstractions.Services;
using CarService.Application.Bookings.Dtos;
using CarService.Application.Common;
using CarService.Domain.Entities;
using CarService.Domain.Enums;
using CarService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CarService.Infrastructure.Services;

public class BookingService : IBookingService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;

    public BookingService(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<PagedResult<BookingDto>> GetBookingsAsync(
        int page,
        int pageSize,
        DateTime? from,
        DateTime? to,
        BookingStatus? status,
        string? vehicleNumber,
        CancellationToken ct)
    {
        page = Pagination.NormalizePage(page);
        pageSize = Pagination.NormalizePageSize(pageSize);

        var q = _db.Bookings
            .AsNoTracking()
            .Include(b => b.Vehicle)
            .AsQueryable();

        if (from.HasValue) q = q.Where(b => b.BookingDate >= from.Value);
        if (to.HasValue) q = q.Where(b => b.BookingDate <= to.Value);
        if (status.HasValue) q = q.Where(b => b.Status == status.Value);
        if (!string.IsNullOrWhiteSpace(vehicleNumber))
        {
            vehicleNumber = vehicleNumber.Trim();
            q = q.Where(b => b.Vehicle != null && b.Vehicle.VehicleNumber.Contains(vehicleNumber));
        }

        var total = await q.CountAsync(ct);
        var items = await q
            .OrderByDescending(b => b.BookingDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ProjectTo<BookingDto>(_mapper.ConfigurationProvider)
            .ToListAsync(ct);

        return new PagedResult<BookingDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    public async Task<BookingDto?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return await _db.Bookings
            .AsNoTracking()
            .Include(b => b.Vehicle)
            .Where(b => b.Id == id)
            .ProjectTo<BookingDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<BookingDto> CreateAsync(CreateBookingDto dto, CancellationToken ct)
    {
        var entity = _mapper.Map<Booking>(dto);
        entity.Id = Guid.NewGuid();

        _db.Bookings.Add(entity);
        await _db.SaveChangesAsync(ct);

        await _db.Entry(entity).Reference(x => x.Vehicle).LoadAsync(ct);
        return _mapper.Map<BookingDto>(entity);
    }

    public async Task<BookingDto?> UpdateAsync(Guid id, UpdateBookingDto dto, CancellationToken ct)
    {
        var entity = await _db.Bookings.Include(b => b.Vehicle).FirstOrDefaultAsync(b => b.Id == id, ct);
        if (entity is null) return null;

        entity.VehicleId = dto.VehicleId;
        entity.BookingDate = dto.BookingDate;
        entity.ServiceType = dto.ServiceType;
        entity.Status = dto.Status;
        entity.Notes = dto.Notes;

        await _db.SaveChangesAsync(ct);

        await _db.Entry(entity).Reference(x => x.Vehicle).LoadAsync(ct);
        return _mapper.Map<BookingDto>(entity);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
    {
        var entity = await _db.Bookings.FirstOrDefaultAsync(b => b.Id == id, ct);
        if (entity is null) return false;

        _db.Bookings.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<Guid?> ConvertToServiceAsync(Guid bookingId, CancellationToken ct)
    {
        var booking = await _db.Bookings.FirstOrDefaultAsync(b => b.Id == bookingId, ct);
        if (booking is null) return null;
        if (booking.ConvertedServiceHistoryId.HasValue) return booking.ConvertedServiceHistoryId;

        var service = new ServiceHistory
        {
            Id = Guid.NewGuid(),
            VehicleId = booking.VehicleId,
            ServiceDate = DateTime.UtcNow,
            ServiceType = booking.ServiceType,
            WorkDescription = booking.Notes,
            LaborCost = 0,
            PartsCost = 0,
            TotalCost = 0
        };

        _db.ServiceHistories.Add(service);

        booking.ConvertedServiceHistoryId = service.Id;
        booking.Status = BookingStatus.InProgress;

        await _db.SaveChangesAsync(ct);
        return service.Id;
    }
}

