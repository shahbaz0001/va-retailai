using CarService.Domain.Entities;
using CarService.Domain.Enums;
using CarService.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CarService.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, RoleManager<IdentityRole<Guid>> roleManager, UserManager<ApplicationUser> userManager, CancellationToken ct)
    {
        await db.Database.MigrateAsync(ct);

        await EnsureRoleAsync(roleManager, "Admin");
        await EnsureRoleAsync(roleManager, "ServiceManager");
        await EnsureRoleAsync(roleManager, "Technician");

        await EnsureUserAsync(userManager, "admin", "admin@carservice.local", "Admin@123", ["Admin"]);
        await EnsureUserAsync(userManager, "manager", "manager@carservice.local", "Manager@123", ["ServiceManager"]);

        if (await db.Customers.AsNoTracking().AnyAsync(ct))
        {
            return; // already seeded
        }

        var customers = new List<Customer>
        {
            new() { Id = Guid.NewGuid(), Name = "Amit Sharma", MobileNumber = "9000000001", Email = "amit@example.com", Address = "Sector 12" },
            new() { Id = Guid.NewGuid(), Name = "Priya Singh", MobileNumber = "9000000002", Email = "priya@example.com", Address = "MG Road" },
            new() { Id = Guid.NewGuid(), Name = "Rahul Verma", MobileNumber = "9000000003", Email = "rahul@example.com", Address = "Ring Road" },
            new() { Id = Guid.NewGuid(), Name = "Neha Gupta", MobileNumber = "9000000004", Email = "neha@example.com", Address = "Airport Rd" },
            new() { Id = Guid.NewGuid(), Name = "Suresh Kumar", MobileNumber = "9000000005", Email = "suresh@example.com", Address = "Old City" }
        };

        var vehicles = new List<Vehicle>
        {
            new() { Id = Guid.NewGuid(), CustomerId = customers[0].Id, VehicleNumber = "MH12AB1234", Brand = "Maruti", Model = "Swift", FuelType = "Petrol", Year = 2020 },
            new() { Id = Guid.NewGuid(), CustomerId = customers[0].Id, VehicleNumber = "MH12CD5678", Brand = "Hyundai", Model = "i20", FuelType = "Petrol", Year = 2021 },
            new() { Id = Guid.NewGuid(), CustomerId = customers[1].Id, VehicleNumber = "DL01EF1111", Brand = "Honda", Model = "City", FuelType = "Petrol", Year = 2019 },
            new() { Id = Guid.NewGuid(), CustomerId = customers[1].Id, VehicleNumber = "DL01GH2222", Brand = "Tata", Model = "Nexon", FuelType = "Diesel", Year = 2022 },
            new() { Id = Guid.NewGuid(), CustomerId = customers[2].Id, VehicleNumber = "KA03IJ3333", Brand = "Toyota", Model = "Innova", FuelType = "Diesel", Year = 2018 },
            new() { Id = Guid.NewGuid(), CustomerId = customers[2].Id, VehicleNumber = "KA03KL4444", Brand = "Kia", Model = "Seltos", FuelType = "Petrol", Year = 2021 },
            new() { Id = Guid.NewGuid(), CustomerId = customers[3].Id, VehicleNumber = "TN07MN5555", Brand = "Mahindra", Model = "XUV300", FuelType = "Diesel", Year = 2020 },
            new() { Id = Guid.NewGuid(), CustomerId = customers[3].Id, VehicleNumber = "TN07OP6666", Brand = "Renault", Model = "Kwid", FuelType = "Petrol", Year = 2017 },
            new() { Id = Guid.NewGuid(), CustomerId = customers[4].Id, VehicleNumber = "GJ01QR7777", Brand = "Skoda", Model = "Kushaq", FuelType = "Petrol", Year = 2022 },
            new() { Id = Guid.NewGuid(), CustomerId = customers[4].Id, VehicleNumber = "GJ01ST8888", Brand = "Ford", Model = "EcoSport", FuelType = "Petrol", Year = 2016 }
        };

        var bookings = new List<Booking>
        {
            new() { Id = Guid.NewGuid(), VehicleId = vehicles[0].Id, BookingDate = DateTime.UtcNow.AddDays(1), ServiceType = ServiceType.General, Status = BookingStatus.Pending, Notes = "General checkup" },
            new() { Id = Guid.NewGuid(), VehicleId = vehicles[2].Id, BookingDate = DateTime.UtcNow.AddDays(2), ServiceType = ServiceType.OilChange, Status = BookingStatus.Pending, Notes = "Oil + filter" },
            new() { Id = Guid.NewGuid(), VehicleId = vehicles[4].Id, BookingDate = DateTime.UtcNow.AddDays(-1), ServiceType = ServiceType.Repair, Status = BookingStatus.InProgress, Notes = "Brake noise" },
            new() { Id = Guid.NewGuid(), VehicleId = vehicles[6].Id, BookingDate = DateTime.UtcNow.AddDays(3), ServiceType = ServiceType.ACService, Status = BookingStatus.Pending, Notes = "Cooling issue" },
            new() { Id = Guid.NewGuid(), VehicleId = vehicles[8].Id, BookingDate = DateTime.UtcNow.AddDays(-3), ServiceType = ServiceType.General, Status = BookingStatus.Completed, Notes = "Completed service" }
        };

        var services = new List<ServiceHistory>();
        for (var i = 0; i < 15; i++)
        {
            var v = vehicles[i % vehicles.Count];
            var serviceDate = DateTime.UtcNow.AddDays(-1 * (i + 1) * 7);
            var labor = 500 + (i * 25);

            var parts = new List<ServicePartItem>
            {
                new() { Id = Guid.NewGuid(), PartName = "Oil Filter", Quantity = 1, UnitPrice = 250, LineTotal = 250 },
                new() { Id = Guid.NewGuid(), PartName = "Engine Oil (L)", Quantity = 3, UnitPrice = 350, LineTotal = 1050 }
            };

            var partsCost = parts.Sum(p => p.LineTotal);
            var total = labor + partsCost;

            var sh = new ServiceHistory
            {
                Id = Guid.NewGuid(),
                VehicleId = v.Id,
                ServiceDate = serviceDate,
                OdometerKm = 20000 + (i * 750),
                ServiceType = (i % 3 == 0) ? ServiceType.General : (i % 3 == 1) ? ServiceType.OilChange : ServiceType.Repair,
                WorkDescription = "Routine service and checks",
                LaborCost = labor,
                PartsCost = partsCost,
                TotalCost = total,
                NextServiceDate = serviceDate.AddMonths(6),
                NextServiceKm = (20000 + (i * 750)) + 5000,
                TechnicianName = "Technician A",
                PartsUsed = parts
            };

            foreach (var p in parts)
            {
                p.ServiceHistoryId = sh.Id;
            }

            services.Add(sh);
        }

        db.Customers.AddRange(customers);
        db.Vehicles.AddRange(vehicles);
        db.Bookings.AddRange(bookings);
        db.ServiceHistories.AddRange(services);

        await db.SaveChangesAsync(ct);
    }

    private static async Task EnsureRoleAsync(RoleManager<IdentityRole<Guid>> roleManager, string roleName)
    {
        if (await roleManager.RoleExistsAsync(roleName)) return;
        await roleManager.CreateAsync(new IdentityRole<Guid>(roleName));
    }

    private static async Task EnsureUserAsync(UserManager<ApplicationUser> userManager, string username, string email, string password, string[] roles)
    {
        var existing = await userManager.FindByNameAsync(username);
        if (existing is null)
        {
            existing = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = username,
                Email = email,
                DisplayName = username
            };

            var created = await userManager.CreateAsync(existing, password);
            if (!created.Succeeded)
            {
                var msg = string.Join("; ", created.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Failed creating user '{username}': {msg}");
            }
        }

        foreach (var r in roles)
        {
            if (!await userManager.IsInRoleAsync(existing, r))
            {
                await userManager.AddToRoleAsync(existing, r);
            }
        }
    }
}

