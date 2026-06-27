using System.Linq.Expressions;
using CarService.Domain.Common;
using CarService.Domain.Entities;
using CarService.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CarService.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser, Microsoft.AspNetCore.Identity.IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<ServiceHistory> ServiceHistories => Set<ServiceHistory>();
    public DbSet<ServicePartItem> ServicePartItems => Set<ServicePartItem>();
    public DbSet<Invoice> Invoices => Set<Invoice>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Customer>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).HasMaxLength(200).IsRequired();
            b.Property(x => x.MobileNumber).HasMaxLength(20).IsRequired();
            b.HasIndex(x => x.MobileNumber).IsUnique();
            b.HasQueryFilter(NotDeletedFilter<Customer>());
        });

        modelBuilder.Entity<Vehicle>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.VehicleNumber).HasMaxLength(20).IsRequired();
            b.Property(x => x.Brand).HasMaxLength(100).IsRequired();
            b.Property(x => x.Model).HasMaxLength(100).IsRequired();
            b.Property(x => x.FuelType).HasMaxLength(50);
            b.Property(x => x.ChassisNumber).HasMaxLength(100);
            b.Property(x => x.EngineNumber).HasMaxLength(100);

            b.HasIndex(x => x.VehicleNumber).IsUnique();
            b.HasIndex(x => x.CustomerId);
            b.HasQueryFilter(NotDeletedFilter<Vehicle>());

            b.HasOne(x => x.Customer)
                .WithMany(x => x.Vehicles)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Booking>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Notes).HasMaxLength(2000);
            b.HasIndex(x => x.VehicleId);
            b.HasIndex(x => x.BookingDate);
            b.HasQueryFilter(NotDeletedFilter<Booking>());

            b.HasOne(x => x.Vehicle)
                .WithMany(x => x.Bookings)
                .HasForeignKey(x => x.VehicleId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ServiceHistory>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.WorkDescription).HasMaxLength(4000);
            b.Property(x => x.TechnicianName).HasMaxLength(200);
            b.Property(x => x.LaborCost).HasPrecision(18, 2);
            b.Property(x => x.PartsCost).HasPrecision(18, 2);
            b.Property(x => x.TotalCost).HasPrecision(18, 2);

            b.HasIndex(x => x.VehicleId);
            b.HasIndex(x => new { x.VehicleId, x.ServiceDate });
            b.HasIndex(x => x.NextServiceDate);
            b.HasQueryFilter(NotDeletedFilter<ServiceHistory>());

            b.HasOne(x => x.Vehicle)
                .WithMany(x => x.ServiceHistories)
                .HasForeignKey(x => x.VehicleId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ServicePartItem>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.PartName).HasMaxLength(200).IsRequired();
            b.Property(x => x.Quantity).HasPrecision(18, 2);
            b.Property(x => x.UnitPrice).HasPrecision(18, 2);
            b.Property(x => x.LineTotal).HasPrecision(18, 2);
            b.HasIndex(x => x.ServiceHistoryId);
            b.HasQueryFilter(NotDeletedFilter<ServicePartItem>());

            b.HasOne(x => x.ServiceHistory)
                .WithMany(x => x.PartsUsed)
                .HasForeignKey(x => x.ServiceHistoryId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Invoice>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.InvoiceNo).HasMaxLength(50).IsRequired();
            b.Property(x => x.Subtotal).HasPrecision(18, 2);
            b.Property(x => x.TaxRatePercent).HasPrecision(18, 2);
            b.Property(x => x.TaxAmount).HasPrecision(18, 2);
            b.Property(x => x.TotalAmount).HasPrecision(18, 2);
            b.HasIndex(x => x.InvoiceNo).IsUnique();
            b.HasIndex(x => x.ServiceHistoryId).IsUnique();
            b.HasQueryFilter(NotDeletedFilter<Invoice>());

            b.HasOne(x => x.ServiceHistory)
                .WithOne(x => x.Invoice)
                .HasForeignKey<Invoice>(x => x.ServiceHistoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditFields();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges()
    {
        ApplyAuditFields();
        return base.SaveChanges();
    }

    private void ApplyAuditFields()
    {
        var utcNow = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = utcNow;
                entry.Entity.UpdatedAt = utcNow;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = utcNow;
            }
        }

        foreach (var entry in ChangeTracker.Entries<SoftDeletableEntity>())
        {
            if (entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                entry.Entity.IsDeleted = true;
                entry.Entity.DeletedAt = utcNow;
                entry.Entity.UpdatedAt = utcNow;
            }
        }
    }

    private static Expression<Func<TEntity, bool>> NotDeletedFilter<TEntity>() where TEntity : SoftDeletableEntity
        => e => !e.IsDeleted;
}

