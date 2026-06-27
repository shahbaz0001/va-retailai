using CarService.Application.Bookings.Dtos;
using CarService.Application.Common;
using CarService.Domain.Enums;

namespace CarService.Application.Abstractions.Services;

public interface IBookingService
{
    Task<PagedResult<BookingDto>> GetBookingsAsync(
        int page,
        int pageSize,
        DateTime? from,
        DateTime? to,
        BookingStatus? status,
        string? vehicleNumber,
        CancellationToken ct);

    Task<BookingDto?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<BookingDto> CreateAsync(CreateBookingDto dto, CancellationToken ct);
    Task<BookingDto?> UpdateAsync(Guid id, UpdateBookingDto dto, CancellationToken ct);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct);

    Task<Guid?> ConvertToServiceAsync(Guid bookingId, CancellationToken ct);
}

