using Microsoft.EntityFrameworkCore;
using VISION.Application.Abstractions.Persistence;
using VISION.Domain.Entities;

namespace VISION.Infrastructure.Persistence;

public sealed class CustomerRepository(VisionDbContext context) : ICustomerRepository
{
    public async Task AddAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        await context.Customers.AddAsync(customer, cancellationToken);
    }

    public Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return context.Customers.SingleOrDefaultAsync(customer => customer.Id == id, cancellationToken);
    }
}

public sealed class FactoryRepository(VisionDbContext context) : IFactoryRepository
{
    public async Task AddAsync(Factory factory, CancellationToken cancellationToken = default)
    {
        await context.Factories.AddAsync(factory, cancellationToken);
    }

    public Task<Factory?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return context.Factories.SingleOrDefaultAsync(factory => factory.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Factory>> GetByCustomerIdAsync(
        Guid customerId,
        CancellationToken cancellationToken = default)
    {
        return await context.Factories
            .Where(factory => factory.CustomerId == customerId)
            .OrderBy(factory => factory.Code)
            .ToListAsync(cancellationToken);
    }
}

public sealed class LocationRepository(VisionDbContext context) : ILocationRepository
{
    public async Task AddAsync(Location location, CancellationToken cancellationToken = default)
    {
        await context.Locations.AddAsync(location, cancellationToken);
    }

    public Task<Location?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return context.Locations.SingleOrDefaultAsync(location => location.Id == id, cancellationToken);
    }
}

public sealed class EquipmentRepository(VisionDbContext context) : IEquipmentRepository
{
    public async Task AddAsync(Equipment equipment, CancellationToken cancellationToken = default)
    {
        await context.Equipment.AddAsync(equipment, cancellationToken);
    }

    public Task<Equipment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return context.Equipment.SingleOrDefaultAsync(equipment => equipment.Id == id, cancellationToken);
    }
}

public sealed class DeviceRepository(VisionDbContext context) : IDeviceRepository
{
    public async Task AddAsync(Device device, CancellationToken cancellationToken = default)
    {
        await context.Devices.AddAsync(device, cancellationToken);
    }

    public Task<Device?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return context.Devices.SingleOrDefaultAsync(device => device.Id == id, cancellationToken);
    }
}

public sealed class DeviceEquipmentLinkRepository(VisionDbContext context) : IDeviceEquipmentLinkRepository
{
    public async Task AddAsync(DeviceEquipmentLink link, CancellationToken cancellationToken = default)
    {
        await context.DeviceEquipmentLinks.AddAsync(link, cancellationToken);
    }

    public Task<bool> ExistsAsync(
        Guid deviceId,
        Guid equipmentId,
        CancellationToken cancellationToken = default)
    {
        return context.DeviceEquipmentLinks.AnyAsync(
            link => link.DeviceId == deviceId && link.EquipmentId == equipmentId,
            cancellationToken);
    }

    public async Task<IReadOnlyList<DeviceEquipmentLink>> GetByDeviceIdAsync(
        Guid deviceId,
        CancellationToken cancellationToken = default)
    {
        return await context.DeviceEquipmentLinks
            .Where(link => link.DeviceId == deviceId)
            .OrderBy(link => link.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<DeviceEquipmentLink>> GetByEquipmentIdAsync(
        Guid equipmentId,
        CancellationToken cancellationToken = default)
    {
        return await context.DeviceEquipmentLinks
            .Where(link => link.EquipmentId == equipmentId)
            .OrderBy(link => link.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
