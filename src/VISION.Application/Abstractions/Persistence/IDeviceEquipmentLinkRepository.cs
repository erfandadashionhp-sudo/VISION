using VISION.Domain.Entities;

namespace VISION.Application.Abstractions.Persistence;

public interface IDeviceEquipmentLinkRepository
{
    Task AddAsync(DeviceEquipmentLink link, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid deviceId, Guid equipmentId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DeviceEquipmentLink>> GetByDeviceIdAsync(Guid deviceId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DeviceEquipmentLink>> GetByEquipmentIdAsync(Guid equipmentId, CancellationToken cancellationToken = default);
}
