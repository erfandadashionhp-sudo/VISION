using VISION.Domain.Entities;

namespace VISION.Application.Abstractions.Persistence;

public interface IDeviceRepository
{
    Task AddAsync(Device device, CancellationToken cancellationToken = default);
    Task<Device?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
