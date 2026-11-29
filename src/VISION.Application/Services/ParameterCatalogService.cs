using VISION.Application.Abstractions.Persistence;
using VISION.Application.Exceptions;
using VISION.Domain.Entities;
using VISION.Domain.Enums;
using VISION.Domain.ValueObjects;

namespace VISION.Application.Services;

public sealed class ParameterCatalogService
{
    private readonly IParameterDefinitionRepository _definitions;
    private readonly IUnitOfWork _unitOfWork;

    public ParameterCatalogService(
        IParameterDefinitionRepository definitions,
        IUnitOfWork unitOfWork)
    {
        _definitions = definitions;
        _unitOfWork = unitOfWork;
    }

    public async Task<ParameterDefinition> CreateAsync(
        string key,
        string name,
        ParameterDataType dataType,
        string? engineeringUnit = null,
        string? description = null,
        IEnumerable<ParameterEnumOption>? enumerationOptions = null,
        CancellationToken cancellationToken = default)
    {
        var definition = new ParameterDefinition(
            key,
            name,
            dataType,
            engineeringUnit,
            description,
            enumerationOptions);
        if (await _definitions.ExistsByKeyAsync(definition.Key, cancellationToken))
        {
            throw new InvalidBusinessOperationException($"Parameter key '{definition.Key}' already exists.");
        }

        await _definitions.AddAsync(definition, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return definition;
    }

    public async Task<ParameterDefinition> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _definitions.GetByIdAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(ParameterDefinition), id);
    }
}
