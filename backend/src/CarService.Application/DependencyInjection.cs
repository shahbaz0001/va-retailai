using AutoMapper;
using CarService.Application.Abstractions.Services;
using CarService.Application.Mapping;
using Microsoft.Extensions.DependencyInjection;

namespace CarService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg => cfg.AddProfile<AppMappingProfile>());

        // Services are implemented in Infrastructure, registered there.
        // This method exists to keep a clear composition root.
        return services;
    }
}

