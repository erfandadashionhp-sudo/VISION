using VISION.Application.Abstractions.Persistence;
using VISION.Application.Exceptions;
using VISION.Domain.Entities;

namespace VISION.Application.Services;

public sealed class DeviceEquipmentLinkService
{
    private readonly IDeviceRepository _devices;
    private readonly IEquipmentRepository _equipment;
    private readonly IDeviceEquipmentLinkRepository _links;
    private readonly IUnitOfWork _unitOfWork;

    public DeviceEquipmentLinkService(
        IDeviceRepository devices,
        IEquipmentRepository equipment,
        IDeviceEquipmentLinkRepository links,
        IUnitOfWork unitOfWork)
    {
        _devices = devices;
        _equipment = equipment;
        _links = links;
        _unitOfWork = unitOfWork;
    }

    public async Task<DeviceEquipmentLink> ConnectAsync(
        Guid deviceId,
        Guid equipmentId,
        string relationshipType,
        CancellationToken cancellationToken = default)
    {
        var device = await _devices.GetByIdAsync(deviceId, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(Device), deviceId);
        var equipment = await _equipment.GetByIdAsync(equipmentId, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(Equipment), equipmentId);

        if (device.FactoryId != equipment.FactoryId)
        {
            throw new InvalidReferenceException("A device can only be connected to equipment in the same factory.");
        }

        if (await _links.ExistsAsync(deviceId, equipmentId, cancellationToken))
        {
            throw new DuplicateRelationshipException(deviceId, equipmentId);
        }

        var link = new DeviceEquipmentLink(device.FactoryId, deviceId, equipmentId, relationshipType);
        await _links.AddAsync(link, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return link;
    }

    public async Task<IReadOnlyList<DeviceEquipmentLink>> GetByDeviceIdAsync(
        Guid deviceId,
        CancellationToken cancellationToken = default)
    {
        if (await _devices.GetByIdAsync(deviceId, cancellationToken) is null)
        {
            throw new EntityNotFoundException(nameof(Device), deviceId);
        }

        return await _links.GetByDeviceIdAsync(deviceId, cancellationToken);
    }

    public async Task<IReadOnlyList<DeviceEquipmentLink>> GetByEquipmentIdAsync(
        Guid equipmentId,
        CancellationToken cancellationToken = default)
    {
        if (await _equipment.GetByIdAsync(equipmentId, cancellationToken) is null)
        {
            throw new EntityNotFoundException(nameof(Equipment), equipmentId);
        }

        return await _links.GetByEquipmentIdAsync(equipmentId, cancellationToken);
    }
}
