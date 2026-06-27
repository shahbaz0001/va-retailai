using AutoMapper;
using CarService.Application.Bookings.Dtos;
using CarService.Application.Customers.Dtos;
using CarService.Application.Invoices.Dtos;
using CarService.Application.Services.Dtos;
using CarService.Application.Vehicles.Dtos;
using CarService.Domain.Entities;

namespace CarService.Application.Mapping;

public class AppMappingProfile : Profile
{
    public AppMappingProfile()
    {
        CreateMap<Customer, CustomerDto>()
            .ForCtorParam(nameof(CustomerDto.CreatedAt), opt => opt.MapFrom(s => s.CreatedAt));

        CreateMap<CreateCustomerDto, Customer>();

        CreateMap<Vehicle, VehicleDto>()
            .ForCtorParam(nameof(VehicleDto.CustomerName), opt => opt.MapFrom(s => s.Customer != null ? s.Customer.Name : string.Empty))
            .ForCtorParam(nameof(VehicleDto.CustomerMobileNumber), opt => opt.MapFrom(s => s.Customer != null ? s.Customer.MobileNumber : string.Empty));

        CreateMap<CreateVehicleDto, Vehicle>();

        CreateMap<Booking, BookingDto>()
            .ForCtorParam(nameof(BookingDto.VehicleNumber), opt => opt.MapFrom(s => s.Vehicle != null ? s.Vehicle.VehicleNumber : string.Empty));

        CreateMap<CreateBookingDto, Booking>();

        CreateMap<ServicePartItem, ServicePartItemDto>();

        CreateMap<ServiceHistory, ServiceHistoryDto>()
            .ForCtorParam(nameof(ServiceHistoryDto.VehicleNumber), opt => opt.MapFrom(s => s.Vehicle != null ? s.Vehicle.VehicleNumber : string.Empty))
            .ForCtorParam(nameof(ServiceHistoryDto.PartsUsed), opt => opt.MapFrom(s => s.PartsUsed));

        CreateMap<Invoice, InvoiceDto>()
            .ForCtorParam(nameof(InvoiceDto.VehicleNumber), opt => opt.MapFrom(s => s.ServiceHistory != null && s.ServiceHistory.Vehicle != null ? s.ServiceHistory.Vehicle.VehicleNumber : string.Empty));
    }
}

