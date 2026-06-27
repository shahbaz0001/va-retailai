using CarService.Infrastructure.Authentication;
using CarService.Infrastructure.Data;
using CarService.Infrastructure.Identity;
using CarService.Infrastructure.Repositories;
using CarService.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace CarService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
        });

        services
            .AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 6;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
                options.User.RequireUniqueEmail = false;
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddSignInManager()
            .AddDefaultTokenProviders();

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        var jwt = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();

        var keyBytes = Encoding.UTF8.GetBytes(jwt.SigningKey);
        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
                    ClockSkew = TimeSpan.FromMinutes(1)
                };
            });

        services.AddAuthorization(options =>
        {
            options.AddPolicy("Admin", p => p.RequireRole("Admin"));
            options.AddPolicy("ServiceManager", p => p.RequireRole("ServiceManager"));
            options.AddPolicy("Technician", p => p.RequireRole("Technician"));
        });

        services.AddScoped(typeof(CarService.Application.Abstractions.Repositories.IRepository<>), typeof(EfRepository<>));
        services.AddScoped<CarService.Application.Abstractions.Services.ICustomerService, CustomerService>();
        services.AddScoped<CarService.Application.Abstractions.Services.IVehicleService, VehicleService>();
        services.AddScoped<CarService.Application.Abstractions.Services.IBookingService, BookingService>();
        services.AddScoped<CarService.Application.Abstractions.Services.IServiceHistoryService, ServiceHistoryService>();
        services.AddScoped<CarService.Application.Abstractions.Services.IDashboardService, DashboardService>();
        services.AddScoped<CarService.Application.Abstractions.Services.IInvoiceService, InvoiceService>();

        return services;
    }
}

