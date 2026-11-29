using VISION.Domain.Entities;

namespace VISION.Application.Abstractions.Persistence;

public interface IDriveProfileParameterRepository
{
    Task AddAsync(DriveProfileParameter association, CancellationToken cancellationToken = default);
    Task<DriveProfileParameter?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(
        Guid driveProfileId,
        Guid parameterDefinitionId,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DriveProfileParameter>> GetByProfileIdAsync(
        Guid driveProfileId,
        CancellationToken cancellationToken = default);
}
