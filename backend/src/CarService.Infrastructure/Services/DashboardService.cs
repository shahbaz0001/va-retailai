using CarService.Application.Abstractions.Services;
using CarService.Application.Dashboard.Dtos;
using CarService.Domain.Enums;
using CarService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CarService.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _db;

    public DashboardService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken ct)
    {
        var todayUtc = DateTime.UtcNow.Date;
        var monthStart = new DateTime(todayUtc.Year, todayUtc.Month, 1);
        var yearStart = new DateTime(todayUtc.Year, 1, 1);

        var servicedCount = await _db.ServiceHistories.AsNoTracking().CountAsync(ct);
        var pendingServices = await _db.Bookings.AsNoTracking().CountAsync(b => b.Status == BookingStatus.Pending, ct);

        var revenueToday = await _db.ServiceHistories.AsNoTracking()
            .Where(s => s.ServiceDate >= todayUtc && s.ServiceDate < todayUtc.AddDays(1))
            .SumAsync(s => (decimal?)s.TotalCost, ct) ?? 0m;

        var revenueMonth = await _db.ServiceHistories.AsNoTracking()
            .Where(s => s.ServiceDate >= monthStart)
            .SumAsync(s => (decimal?)s.TotalCost, ct) ?? 0m;

        var revenueYear = await _db.ServiceHistories.AsNoTracking()
            .Where(s => s.ServiceDate >= yearStart)
            .SumAsync(s => (decimal?)s.TotalCost, ct) ?? 0m;

        var upcomingCount = await _db.ServiceHistories.AsNoTracking()
            .CountAsync(s => s.NextServiceDate != null && s.NextServiceDate <= todayUtc.AddDays(7), ct);

        // Revenue series - last 14 days
        var fromDate = todayUtc.AddDays(-13);
        var revenueRaw = await _db.ServiceHistories.AsNoTracking()
            .Where(s => s.ServiceDate >= fromDate)
            .GroupBy(s => DateOnly.FromDateTime(s.ServiceDate.Date))
            .Select(g => new { Date = g.Key, Revenue = g.Sum(x => x.TotalCost) })
            .ToListAsync(ct);

        var revenueSeries = Enumerable.Range(0, 14)
            .Select(i => DateOnly.FromDateTime(fromDate.AddDays(i)))
            .Select(d =>
            {
                var match = revenueRaw.FirstOrDefault(x => x.Date == d);
                return new RevenuePointDto(d, match?.Revenue ?? 0m);
            })
            .ToList();

        var dist = await _db.ServiceHistories.AsNoTracking()
            .GroupBy(s => s.ServiceType)
            .Select(g => new ServiceTypeDistributionDto(g.Key, g.Count()))
            .ToListAsync(ct);

        var recentBookings = await _db.Bookings.AsNoTracking()
            .Include(b => b.Vehicle)
            .OrderByDescending(b => b.BookingDate)
            .Take(10)
            .Select(b => new RecentBookingDto(
                b.Id,
                b.Vehicle != null ? b.Vehicle.VehicleNumber : string.Empty,
                b.BookingDate,
                b.ServiceType,
                b.Status))
            .ToListAsync(ct);

        var upcoming = await _db.ServiceHistories.AsNoTracking()
            .Include(s => s.Vehicle)
            .Where(s => s.NextServiceDate != null && s.NextServiceDate <= todayUtc.AddDays(30))
            .OrderBy(s => s.NextServiceDate)
            .Take(10)
            .Select(s => new UpcomingServiceDto(
                s.Id,
                s.Vehicle != null ? s.Vehicle.VehicleNumber : string.Empty,
                s.NextServiceDate,
                s.NextServiceKm))
            .ToListAsync(ct);

        return new DashboardSummaryDto(
            Kpis: new DashboardKpisDto(
                TotalVehiclesServiced: servicedCount,
                RevenueToday: revenueToday,
                RevenueThisMonth: revenueMonth,
                RevenueThisYear: revenueYear,
                PendingServices: pendingServices,
                UpcomingServices: upcomingCount
            ),
            RevenueSeries: revenueSeries,
            ServiceTypeDistribution: dist,
            RecentBookings: recentBookings,
            UpcomingServices: upcoming
        );
    }
}

