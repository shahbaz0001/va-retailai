using CarService.Domain.Enums;

namespace CarService.Application.Dashboard.Dtos;

public record DashboardKpisDto(
    int TotalVehiclesServiced,
    decimal RevenueToday,
    decimal RevenueThisMonth,
    decimal RevenueThisYear,
    int PendingServices,
    int UpcomingServices
);

public record RevenuePointDto(DateOnly Date, decimal Revenue);

public record ServiceTypeDistributionDto(ServiceType ServiceType, int Count);

public record RecentBookingDto(
    Guid BookingId,
    string VehicleNumber,
    DateTime BookingDate,
    ServiceType ServiceType,
    BookingStatus Status
);

public record UpcomingServiceDto(
    Guid ServiceHistoryId,
    string VehicleNumber,
    DateTime? NextServiceDate,
    int? NextServiceKm
);

public record DashboardSummaryDto(
    DashboardKpisDto Kpis,
    IReadOnlyList<RevenuePointDto> RevenueSeries,
    IReadOnlyList<ServiceTypeDistributionDto> ServiceTypeDistribution,
    IReadOnlyList<RecentBookingDto> RecentBookings,
    IReadOnlyList<UpcomingServiceDto> UpcomingServices
);

