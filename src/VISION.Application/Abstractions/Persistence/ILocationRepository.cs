using VISION.Domain.Entities;

namespace VISION.Application.Abstractions.Persistence;

public interface ILocationRepository
{
    Task AddAsync(Location location, CancellationToken cancellationToken = default);
    Task<Location?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
