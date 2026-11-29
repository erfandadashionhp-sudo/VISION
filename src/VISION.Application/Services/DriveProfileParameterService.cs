using VISION.Application.Abstractions.Persistence;
using VISION.Application.Exceptions;
using VISION.Domain.Entities;

namespace VISION.Application.Services;

public sealed class DriveProfileParameterService
{
    private readonly IDriveProfileRepository _profiles;
    private readonly IParameterDefinitionRepository _definitions;
    private readonly IDriveProfileParameterRepository _associations;
    private readonly IUnitOfWork _unitOfWork;

    public DriveProfileParameterService(
        IDriveProfileRepository profiles,
        IParameterDefinitionRepository definitions,
        IDriveProfileParameterRepository associations,
        IUnitOfWork unitOfWork)
    {
        _profiles = profiles;
        _definitions = definitions;
        _associations = associations;
        _unitOfWork = unitOfWork;
    }

    public async Task<DriveProfileParameter> AssociateAsync(
        Guid driveProfileId,
        Guid parameterDefinitionId,
        decimal? minimumEngineeringValue = null,
        decimal? maximumEngineeringValue = null,
        IEnumerable<string>? supportedEnumerationCodes = null,
        string? notes = null,
        CancellationToken cancellationToken = default)
    {
        var profile = await _profiles.GetByIdAsync(driveProfileId, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(DriveProfile), driveProfileId);
        profile.EnsureEditable();

        var definition = await _definitions.GetByIdAsync(parameterDefinitionId, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(ParameterDefinition), parameterDefinitionId);

        if (await _associations.ExistsAsync(driveProfileId, parameterDefinitionId, cancellationToken))
        {
            throw new InvalidBusinessOperationException(
                "The parameter is already associated with this drive profile.");
        }

        var association = profile.AddParameter(
            definition,
            minimumEngineeringValue,
            maximumEngineeringValue,
            supportedEnumerationCodes,
            notes);
        await _associations.AddAsync(association, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return association;
    }

    public async Task UpdateModelMetadataAsync(
        Guid associationId,
        decimal? minimumEngineeringValue,
        decimal? maximumEngineeringValue,
        IEnumerable<string>? supportedEnumerationCodes,
        string? notes,
        CancellationToken cancellationToken = default)
    {
        var association = await _associations.GetByIdAsync(associationId, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(DriveProfileParameter), associationId);
        var profile = await _profiles.GetByIdAsync(association.DriveProfileId, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(DriveProfile), association.DriveProfileId);
        profile.UpdateParameterMetadata(
            association.Id,
            minimumEngineeringValue,
            maximumEngineeringValue,
            supportedEnumerationCodes,
            notes);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
