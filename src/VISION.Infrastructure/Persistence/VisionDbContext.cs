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
    public DbSet<Manufacturer> Manufacturers => Set<Manufacturer>();
    public DbSet<DriveModel> DriveModels => Set<DriveModel>();
    public DbSet<ParameterDefinition> ParameterDefinitions => Set<ParameterDefinition>();
    public DbSet<DriveProfile> DriveProfiles => Set<DriveProfile>();
    public DbSet<DriveProfileParameter> DriveProfileParameters => Set<DriveProfileParameter>();
    public DbSet<RegisterMapping> RegisterMappings => Set<RegisterMapping>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(VisionDbContext).Assembly);
    }
}
