using VISION.Application.Abstractions.Persistence;
using VISION.Application.Exceptions;
using VISION.Domain.Entities;
using VISION.Domain.ValueObjects;

namespace VISION.Application.Services;

public sealed class DriveProfileService
{
    private readonly IDriveModelRepository _models;
    private readonly IDriveProfileRepository _profiles;
    private readonly IUnitOfWork _unitOfWork;

    public DriveProfileService(
        IDriveModelRepository models,
        IDriveProfileRepository profiles,
        IUnitOfWork unitOfWork)
    {
        _models = models;
        _profiles = profiles;
        _unitOfWork = unitOfWork;
    }

    public async Task<DriveProfile> CreateAsync(
        Guid driveModelId,
        string version,
        CancellationToken cancellationToken = default)
    {
        if (await _models.GetByIdAsync(driveModelId, cancellationToken) is null)
        {
            throw new EntityNotFoundException(nameof(DriveModel), driveModelId);
        }

        var profile = new DriveProfile(driveModelId, version);
        if (await _profiles.ExistsByModelAndVersionAsync(driveModelId, profile.Version, cancellationToken))
        {
            throw new InvalidBusinessOperationException(
                $"Drive profile version '{profile.Version}' already exists for this model.");
        }

        await _profiles.AddAsync(profile, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return profile;
    }

    public async Task<DriveProfile> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _profiles.GetByIdAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(DriveProfile), id);
    }

    public Task SubmitForReviewAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return ChangeAsync(id, profile => profile.SubmitForReview(), cancellationToken);
    }

    public Task ReturnToDraftAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return ChangeAsync(id, profile => profile.ReturnToDraft(), cancellationToken);
    }

    public Task MarkDocumentedAsync(
        Guid id,
        DatasheetProvenance provenance,
        CancellationToken cancellationToken = default)
    {
        return ChangeAsync(id, profile => profile.MarkDocumented(provenance), cancellationToken);
    }

    public Task MarkHardwareValidatedAsync(
        Guid id,
        HardwareValidationEvidence evidence,
        CancellationToken cancellationToken = default)
    {
        return ChangeAsync(id, profile => profile.MarkHardwareValidated(evidence), cancellationToken);
    }

    public Task DeprecateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return ChangeAsync(id, profile => profile.Deprecate(), cancellationToken);
    }

    public Task RetireAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return ChangeAsync(id, profile => profile.Retire(), cancellationToken);
    }

    private async Task ChangeAsync(
        Guid id,
        Action<DriveProfile> change,
        CancellationToken cancellationToken)
    {
        var profile = await GetByIdAsync(id, cancellationToken);
        change(profile);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
