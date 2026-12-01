using Microsoft.EntityFrameworkCore;
using VISION.Application.Abstractions.Persistence;
using VISION.Domain.Entities;

namespace VISION.Infrastructure.Persistence;

public sealed class RegisterMappingRepository(VisionDbContext context) : IRegisterMappingRepository
{
    public async Task AddAsync(RegisterMapping mapping, CancellationToken cancellationToken = default)
    {
        await context.RegisterMappings.AddAsync(mapping, cancellationToken);
    }

    public Task<RegisterMapping?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return context.RegisterMappings.SingleOrDefaultAsync(
            mapping => mapping.Id == id,
            cancellationToken);
    }

    public async Task<IReadOnlyList<RegisterMapping>> GetByProfileParameterIdAsync(
        Guid driveProfileParameterId,
        CancellationToken cancellationToken = default)
    {
        return await context.RegisterMappings
            .Where(mapping => mapping.DriveProfileParameterId == driveProfileParameterId)
            .OrderBy(mapping => mapping.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
