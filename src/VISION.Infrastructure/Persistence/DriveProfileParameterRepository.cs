using Microsoft.EntityFrameworkCore;
using VISION.Application.Abstractions.Persistence;
using VISION.Domain.Entities;

namespace VISION.Infrastructure.Persistence;

public sealed class DriveProfileParameterRepository(VisionDbContext context) : IDriveProfileParameterRepository
{
    public async Task AddAsync(
        DriveProfileParameter association,
        CancellationToken cancellationToken = default)
    {
        await context.DriveProfileParameters.AddAsync(association, cancellationToken);
    }

    public Task<DriveProfileParameter?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return context.DriveProfileParameters.SingleOrDefaultAsync(
            association => association.Id == id,
            cancellationToken);
    }

    public Task<bool> ExistsAsync(
        Guid driveProfileId,
        Guid parameterDefinitionId,
        CancellationToken cancellationToken = default)
    {
        return context.DriveProfileParameters.AnyAsync(
            association => association.DriveProfileId == driveProfileId
                && association.ParameterDefinitionId == parameterDefinitionId,
            cancellationToken);
    }

    public async Task<IReadOnlyList<DriveProfileParameter>> GetByProfileIdAsync(
        Guid driveProfileId,
        CancellationToken cancellationToken = default)
    {
        return await context.DriveProfileParameters
            .Where(association => association.DriveProfileId == driveProfileId)
            .OrderBy(association => association.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
