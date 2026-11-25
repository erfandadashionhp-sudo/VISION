using VISION.Application.Abstractions.Persistence;
using VISION.Application.Exceptions;
using VISION.Domain.Entities;

namespace VISION.Application.Services;

public sealed class DeviceService
{
    private readonly IFactoryRepository _factories;
    private readonly ILocationRepository _locations;
    private readonly IDeviceRepository _devices;
    private readonly IUnitOfWork _unitOfWork;

    public DeviceService(
        IFactoryRepository factories,
        ILocationRepository locations,
        IDeviceRepository devices,
        IUnitOfWork unitOfWork)
    {
        _factories = factories;
        _locations = locations;
        _devices = devices;
        _unitOfWork = unitOfWork;
    }

    public async Task<Device> CreateAsync(
        Guid factoryId,
        Guid locationId,
        string name,
        string identifier,
        string? description = null,
        CancellationToken cancellationToken = default)
    {
        await EnsureFactoryAndLocationAsync(factoryId, locationId, cancellationToken);

        var device = new Device(factoryId, locationId, name, identifier, description);
        await _devices.AddAsync(device, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return device;
    }

    public async Task<Device> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _devices.GetByIdAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(Device), id);
    }

    public async Task UpdateAsync(
        Guid id,
        string name,
        string identifier,
        string? description,
        Guid locationId,
        CancellationToken cancellationToken = default)
    {
        var device = await GetByIdAsync(id, cancellationToken);
        await EnsureFactoryAndLocationAsync(device.FactoryId, locationId, cancellationToken);

        device.Update(name, identifier, description, locationId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task MoveToLocationAsync(
        Guid id,
        Guid locationId,
        CancellationToken cancellationToken = default)
    {
        var device = await GetByIdAsync(id, cancellationToken);
        await EnsureFactoryAndLocationAsync(device.FactoryId, locationId, cancellationToken);

        device.Update(device.Name, device.Identifier, device.Description, locationId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureFactoryAndLocationAsync(
        Guid factoryId,
        Guid locationId,
        CancellationToken cancellationToken)
    {
        await FactoryLocationValidation.EnsureMatchesAsync(
            _factories,
            _locations,
            factoryId,
            locationId,
            "device",
            cancellationToken);
    }
}
