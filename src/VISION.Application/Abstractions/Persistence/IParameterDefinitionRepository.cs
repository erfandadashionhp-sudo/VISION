using VISION.Domain.Entities;

namespace VISION.Application.Abstractions.Persistence;

public interface IParameterDefinitionRepository
{
    Task AddAsync(ParameterDefinition definition, CancellationToken cancellationToken = default);
    Task<ParameterDefinition?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByKeyAsync(string key, CancellationToken cancellationToken = default);
}
