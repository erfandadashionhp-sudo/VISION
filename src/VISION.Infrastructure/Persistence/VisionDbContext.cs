using Microsoft.EntityFrameworkCore;
using VISION.Application.Abstractions.Persistence;
using VISION.Domain.Entities;

namespace VISION.Infrastructure.Persistence;

public sealed class VisionDbContext(DbContextOptions<VisionDbContext> options)
    : DbContext(options), IUnitOfWork
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Factory> Factories => Set<Factory>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<Equipment> Equipment => Set<Equipment>();
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<DeviceEquipmentLink> DeviceEquipmentLinks => Set<DeviceEquipmentLink>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(VisionDbContext).Assembly);
    }
}
