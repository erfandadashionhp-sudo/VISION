using Microsoft.EntityFrameworkCore;
using VISION.Application.Abstractions.Persistence;
using VISION.Domain.Entities;

namespace VISION.Infrastructure.Persistence;

public sealed class DriveProfileRepository(VisionDbContext context) : IDriveProfileRepository
{
    public async Task AddAsync(DriveProfile profile, CancellationToken cancellationToken = default)
    {
        await context.DriveProfiles.AddAsync(profile, cancellationToken);
    }

    public Task<DriveProfile?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return context.DriveProfiles
            .Include(profile => profile.Parameters)
            .ThenInclude(parameter => parameter.Mappings)
            .SingleOrDefaultAsync(profile => profile.Id == id, cancellationToken);
    }

    public Task<bool> ExistsByModelAndVersionAsync(
        Guid driveModelId,
        string version,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(version);
        var identity = version.Trim();
        return context.DriveProfiles.AnyAsync(
            profile => profile.DriveModelId == driveModelId && profile.Version == identity,
            cancellationToken);
    }
}
