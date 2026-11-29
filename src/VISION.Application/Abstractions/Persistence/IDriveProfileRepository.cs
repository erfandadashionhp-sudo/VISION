using VISION.Domain.Entities;

namespace VISION.Application.Abstractions.Persistence;

public interface IDriveProfileRepository
{
    Task AddAsync(DriveProfile profile, CancellationToken cancellationToken = default);
    Task<DriveProfile?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByModelAndVersionAsync(
        Guid driveModelId,
        string version,
        CancellationToken cancellationToken = default);
}
