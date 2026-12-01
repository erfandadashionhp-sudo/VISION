using Microsoft.EntityFrameworkCore;
using VISION.Application.Abstractions.Persistence;
using VISION.Domain.Entities;

namespace VISION.Infrastructure.Persistence;

public sealed class ParameterDefinitionRepository(VisionDbContext context) : IParameterDefinitionRepository
{
    public async Task AddAsync(ParameterDefinition definition, CancellationToken cancellationToken = default)
    {
        await context.ParameterDefinitions.AddAsync(definition, cancellationToken);
    }

    public Task<ParameterDefinition?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return context.ParameterDefinitions.SingleOrDefaultAsync(
            definition => definition.Id == id,
            cancellationToken);
    }

    public Task<bool> ExistsByKeyAsync(string key, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        var identity = key.Trim();
        return context.ParameterDefinitions.AnyAsync(
            definition => definition.Key == identity,
            cancellationToken);
    }
}
