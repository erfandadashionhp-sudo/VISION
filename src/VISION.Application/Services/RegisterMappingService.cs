using VISION.Application.Abstractions.Persistence;
using VISION.Application.Exceptions;
using VISION.Domain.Entities;
using VISION.Domain.ValueObjects;

namespace VISION.Application.Services;

public sealed class RegisterMappingService
{
    private readonly IDriveProfileParameterRepository _associations;
    private readonly IDriveProfileRepository _profiles;
    private readonly IRegisterMappingRepository _mappings;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterMappingService(
        IDriveProfileParameterRepository associations,
        IDriveProfileRepository profiles,
        IRegisterMappingRepository mappings,
        IUnitOfWork unitOfWork)
    {
        _associations = associations;
        _profiles = profiles;
        _mappings = mappings;
        _unitOfWork = unitOfWork;
    }

    public async Task<RegisterMapping> CreateAsync(
        Guid driveProfileParameterId,
        RegisterMappingDefinition definition,
        FirmwareCompatibility firmwareCompatibility,
        CancellationToken cancellationToken = default)
    {
        var association = await GetAssociationAsync(driveProfileParameterId, cancellationToken);
        var profile = await GetProfileAsync(association, cancellationToken);

        var mapping = profile.AddRegisterMapping(driveProfileParameterId, definition, firmwareCompatibility);
        await _mappings.AddAsync(mapping, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return mapping;
    }

    public async Task<RegisterMapping> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _mappings.GetByIdAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(RegisterMapping), id);
    }

    public async Task UpdateDefinitionAsync(
        Guid id,
        RegisterMappingDefinition definition,
        FirmwareCompatibility firmwareCompatibility,
        CancellationToken cancellationToken = default)
    {
        var mapping = await GetByIdAsync(id, cancellationToken);
        var association = await GetAssociationAsync(mapping.DriveProfileParameterId, cancellationToken);
        var profile = await GetProfileAsync(association, cancellationToken);

        profile.UpdateRegisterMappingDefinition(mapping.Id, definition, firmwareCompatibility);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task MarkDocumentedAsync(
        Guid id,
        DatasheetProvenance provenance,
        CancellationToken cancellationToken = default)
    {
        var mapping = await GetByIdAsync(id, cancellationToken);
        var association = await GetAssociationAsync(mapping.DriveProfileParameterId, cancellationToken);
        var profile = await GetProfileAsync(association, cancellationToken);

        profile.MarkRegisterMappingDocumented(mapping.Id, provenance);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task MarkHardwareVerifiedAsync(
        Guid id,
        HardwareValidationEvidence evidence,
        CancellationToken cancellationToken = default)
    {
        var mapping = await GetByIdAsync(id, cancellationToken);
        var association = await GetAssociationAsync(mapping.DriveProfileParameterId, cancellationToken);
        var profile = await GetProfileAsync(association, cancellationToken);

        profile.MarkRegisterMappingHardwareVerified(mapping.Id, evidence);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task RejectAsync(
        Guid id,
        string reason,
        CancellationToken cancellationToken = default)
    {
        var mapping = await GetByIdAsync(id, cancellationToken);
        var association = await GetAssociationAsync(mapping.DriveProfileParameterId, cancellationToken);
        var profile = await GetProfileAsync(association, cancellationToken);

        profile.RejectRegisterMapping(mapping.Id, reason);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task DeprecateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var mapping = await GetByIdAsync(id, cancellationToken);
        var association = await GetAssociationAsync(mapping.DriveProfileParameterId, cancellationToken);
        var profile = await GetProfileAsync(association, cancellationToken);
        profile.DeprecateRegisterMapping(mapping.Id);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<DriveProfileParameter> GetAssociationAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return await _associations.GetByIdAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(DriveProfileParameter), id);
    }

    private async Task<DriveProfile> GetProfileAsync(
        DriveProfileParameter association,
        CancellationToken cancellationToken)
    {
        return await _profiles.GetByIdAsync(association.DriveProfileId, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(DriveProfile), association.DriveProfileId);
    }
}
