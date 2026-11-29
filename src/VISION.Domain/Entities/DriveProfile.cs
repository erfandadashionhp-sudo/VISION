using System.Collections.ObjectModel;
using VISION.Domain.Enums;
using VISION.Domain.ValueObjects;

namespace VISION.Domain.Entities;

public class DriveProfile
{
    private readonly List<DriveProfileParameter> _parameters = [];
    private readonly ReadOnlyCollection<DriveProfileParameter> _readOnlyParameters;

    public Guid Id { get; private set; }
    public Guid DriveModelId { get; private set; }
    public string Version { get; private set; }
    public DriveProfileStatus Status { get; private set; }
    public DatasheetProvenance? DocumentationProvenance { get; private set; }
    public HardwareValidationEvidence? ValidationEvidence { get; private set; }
    public IReadOnlyCollection<DriveProfileParameter> Parameters => _readOnlyParameters;
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public bool IsEditable => Status == DriveProfileStatus.Draft;
    public bool IsReleaseReady => HasValidMappings(requireHardwareVerification: false);
    public bool IsReadyForHardwareValidation => HasValidMappings(requireHardwareVerification: true);

    public bool IsMappingEligibleForAcquisition(Guid mappingId, string? firmwareVersion)
    {
        return (Status is DriveProfileStatus.Documented or DriveProfileStatus.HardwareValidated)
            && FindMapping(mappingId).IsEligibleForFirmware(firmwareVersion);
    }

    private DriveProfile()
    {
        Version = string.Empty;
        _readOnlyParameters = _parameters.AsReadOnly();
    }

    public DriveProfile(Guid driveModelId, string version)
        : this(Guid.NewGuid(), driveModelId, version)
    {
    }

    public DriveProfile(Guid id, Guid driveModelId, string version)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Drive profile ID cannot be empty.", nameof(id));
        }

        if (driveModelId == Guid.Empty)
        {
            throw new ArgumentException("Drive model ID cannot be empty.", nameof(driveModelId));
        }

        Id = id;
        DriveModelId = driveModelId;
        Version = RequireIdentity(version, nameof(version));
        Status = DriveProfileStatus.Draft;
        _readOnlyParameters = _parameters.AsReadOnly();
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = CreatedAt;
    }

    public void EnsureEditable()
    {
        if (!IsEditable)
        {
            throw new InvalidOperationException("Only a draft profile can have its contents changed.");
        }
    }

    public DriveProfileParameter AddParameter(
        ParameterDefinition definition,
        decimal? minimumEngineeringValue = null,
        decimal? maximumEngineeringValue = null,
        IEnumerable<string>? supportedEnumerationCodes = null,
        string? notes = null)
    {
        EnsureEditable();
        ArgumentNullException.ThrowIfNull(definition);

        if (_parameters.Any(parameter => parameter.ParameterDefinitionId == definition.Id))
        {
            throw new InvalidOperationException("The parameter is already associated with this drive profile.");
        }

        var association = new DriveProfileParameter(
            Guid.NewGuid(),
            Id,
            definition,
            minimumEngineeringValue,
            maximumEngineeringValue,
            supportedEnumerationCodes,
            notes);
        _parameters.Add(association);
        Touch();
        return association;
    }

    public void UpdateParameterMetadata(
        Guid associationId,
        decimal? minimumEngineeringValue,
        decimal? maximumEngineeringValue,
        IEnumerable<string>? supportedEnumerationCodes,
        string? notes)
    {
        EnsureEditable();
        FindParameter(associationId).UpdateModelMetadata(
            minimumEngineeringValue,
            maximumEngineeringValue,
            supportedEnumerationCodes,
            notes);
        Touch();
    }

    public RegisterMapping AddRegisterMapping(
        Guid associationId,
        RegisterMappingDefinition definition,
        FirmwareCompatibility firmwareCompatibility)
    {
        EnsureEditable();
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(firmwareCompatibility);

        var association = FindParameter(associationId);
        var mapping = new RegisterMapping(association.Id, definition, firmwareCompatibility);
        association.AddMapping(mapping);
        Touch();
        return mapping;
    }

    public void UpdateRegisterMappingDefinition(
        Guid mappingId,
        RegisterMappingDefinition definition,
        FirmwareCompatibility firmwareCompatibility)
    {
        EnsureEditable();
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(firmwareCompatibility);

        FindParameterForMapping(mappingId).UpdateMappingDefinition(mappingId, definition, firmwareCompatibility);
        Touch();
    }

    public void MarkRegisterMappingDocumented(Guid mappingId, DatasheetProvenance provenance)
    {
        EnsureEditable();
        FindMapping(mappingId).MarkDocumented(provenance);
        Touch();
    }

    public void MarkRegisterMappingHardwareVerified(Guid mappingId, HardwareValidationEvidence evidence)
    {
        EnsureEditable();
        ArgumentNullException.ThrowIfNull(evidence);
        EnsureEvidenceModelMatches(evidence);
        FindMapping(mappingId).MarkHardwareVerified(evidence, DriveModelId);
        Touch();
    }

    public void RejectRegisterMapping(Guid mappingId, string reason)
    {
        EnsureEditable();
        FindMapping(mappingId).Reject(reason);
        Touch();
    }

    public void DeprecateRegisterMapping(Guid mappingId)
    {
        EnsureEditable();
        FindMapping(mappingId).Deprecate();
        Touch();
    }

    public void SubmitForReview()
    {
        EnsureStatus(DriveProfileStatus.Draft);
        Status = DriveProfileStatus.Review;
        Touch();
    }

    public void ReturnToDraft()
    {
        EnsureStatus(DriveProfileStatus.Review);
        Status = DriveProfileStatus.Draft;
        Touch();
    }

    public void MarkDocumented(DatasheetProvenance provenance)
    {
        ArgumentNullException.ThrowIfNull(provenance);
        EnsureStatus(DriveProfileStatus.Review);
        EnsureReleaseReady();
        DocumentationProvenance = provenance;
        Status = DriveProfileStatus.Documented;
        Touch();
    }

    public void MarkHardwareValidated(HardwareValidationEvidence evidence)
    {
        ArgumentNullException.ThrowIfNull(evidence);
        EnsureStatus(DriveProfileStatus.Documented);
        EnsureEvidenceModelMatches(evidence);
        EnsureHardwareValidationReady();
        ValidationEvidence = evidence;
        Status = DriveProfileStatus.HardwareValidated;
        Touch();
    }

    public void Deprecate()
    {
        if (Status is not (DriveProfileStatus.Documented or DriveProfileStatus.HardwareValidated))
        {
            throw new InvalidOperationException("Only a documented profile can be deprecated.");
        }

        Status = DriveProfileStatus.Deprecated;
        Touch();
    }

    public void Retire()
    {
        EnsureStatus(DriveProfileStatus.Deprecated);
        Status = DriveProfileStatus.Retired;
        Touch();
    }

    private void EnsureStatus(DriveProfileStatus expected)
    {
        if (Status != expected)
        {
            throw new InvalidOperationException(
                $"Profile transition requires status '{expected}', but current status is '{Status}'.");
        }
    }

    private void Touch()
    {
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    private DriveProfileParameter FindParameter(Guid associationId)
    {
        return _parameters.FirstOrDefault(parameter => parameter.Id == associationId)
            ?? throw new InvalidOperationException("The parameter association does not belong to this drive profile.");
    }

    private RegisterMapping FindMapping(Guid mappingId)
    {
        return _parameters
            .SelectMany(parameter => parameter.Mappings)
            .FirstOrDefault(mapping => mapping.Id == mappingId)
            ?? throw new InvalidOperationException("The register mapping does not belong to this drive profile.");
    }

    private DriveProfileParameter FindParameterForMapping(Guid mappingId)
    {
        return _parameters.FirstOrDefault(parameter => parameter.Mappings.Any(mapping => mapping.Id == mappingId))
            ?? throw new InvalidOperationException("The register mapping does not belong to this drive profile.");
    }

    private void EnsureReleaseReady()
    {
        if (!IsReleaseReady)
        {
            throw new InvalidOperationException(
                "A documented profile requires at least one mapping per parameter, with every included mapping documented or hardware-verified.");
        }
    }

    private void EnsureHardwareValidationReady()
    {
        if (!IsReadyForHardwareValidation)
        {
            throw new InvalidOperationException(
                "Hardware validation requires every profile parameter to have mappings verified on the DriveModel.");
        }
    }

    private bool HasValidMappings(bool requireHardwareVerification)
    {
        return _parameters.Count > 0
            && _parameters.All(parameter =>
            {
                var mappings = parameter.Mappings
                    .Where(mapping => mapping.Status is not (RegisterMappingStatus.Rejected or RegisterMappingStatus.Deprecated))
                    .ToArray();

                return mappings.Length > 0
                    && mappings.All(mapping => requireHardwareVerification
                        ? mapping.Status == RegisterMappingStatus.HardwareVerified
                        : mapping.Status is RegisterMappingStatus.Documented or RegisterMappingStatus.HardwareVerified);
            });
    }

    private void EnsureEvidenceModelMatches(HardwareValidationEvidence evidence)
    {
        if (evidence.DriveModelId != DriveModelId)
        {
            throw new InvalidOperationException("Hardware evidence belongs to a different DriveModel.");
        }
    }

    private static string RequireIdentity(string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        var identity = value.Trim();
        if (identity.Any(char.IsControl))
        {
            throw new ArgumentException("Profile versions cannot contain control characters.", parameterName);
        }

        return identity;
    }
}
