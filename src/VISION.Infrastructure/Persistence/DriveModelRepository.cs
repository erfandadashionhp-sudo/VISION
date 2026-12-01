using Microsoft.EntityFrameworkCore;
using VISION.Application.Abstractions.Persistence;
using VISION.Domain.Entities;

namespace VISION.Infrastructure.Persistence;

public sealed class DriveModelRepository(VisionDbContext context) : IDriveModelRepository
{
    public async Task AddAsync(DriveModel driveModel, CancellationToken cancellationToken = default)
    {
        await context.DriveModels.AddAsync(driveModel, cancellationToken);
    }

    public Task<DriveModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return context.DriveModels.SingleOrDefaultAsync(
            driveModel => driveModel.Id == id,
            cancellationToken);
    }

    public Task<bool> ExistsByManufacturerAndCodeAsync(
        Guid manufacturerId,
        string code,
        Guid? excludingId = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        var identity = code.Trim();
        var query = context.DriveModels.Where(
            driveModel => driveModel.ManufacturerId == manufacturerId && driveModel.Code == identity);

        if (excludingId is Guid id)
        {
            query = query.Where(driveModel => driveModel.Id != id);
        }

        return query.AnyAsync(cancellationToken);
    }
}
