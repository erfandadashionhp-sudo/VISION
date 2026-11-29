using VISION.Domain.Entities;

namespace VISION.Application.Abstractions.Persistence;

public interface IDriveModelRepository
{
    Task AddAsync(DriveModel driveModel, CancellationToken cancellationToken = default);
    Task<DriveModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByManufacturerAndCodeAsync(
        Guid manufacturerId,
        string code,
        Guid? excludingId = null,
        CancellationToken cancellationToken = default);
}
