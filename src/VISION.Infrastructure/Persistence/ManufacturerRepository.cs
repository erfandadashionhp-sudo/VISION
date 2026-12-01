using Microsoft.EntityFrameworkCore;
using VISION.Application.Abstractions.Persistence;
using VISION.Domain.Entities;

namespace VISION.Infrastructure.Persistence;

public sealed class ManufacturerRepository(VisionDbContext context) : IManufacturerRepository
{
    public async Task AddAsync(Manufacturer manufacturer, CancellationToken cancellationToken = default)
    {
        await context.Manufacturers.AddAsync(manufacturer, cancellationToken);
    }

    public Task<Manufacturer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return context.Manufacturers.SingleOrDefaultAsync(
            manufacturer => manufacturer.Id == id,
            cancellationToken);
    }

    public Task<bool> ExistsByCodeAsync(
        string code,
        Guid? excludingId = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        var identity = code.Trim();
        var query = context.Manufacturers.Where(manufacturer => manufacturer.Code == identity);

        if (excludingId is Guid id)
        {
            query = query.Where(manufacturer => manufacturer.Id != id);
        }

        return query.AnyAsync(cancellationToken);
    }
}
