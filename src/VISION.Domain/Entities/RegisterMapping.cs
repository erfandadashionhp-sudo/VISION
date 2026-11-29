using VISION.Domain.Enums;
using VISION.Domain.ValueObjects;

namespace VISION.Domain.Entities;

public class RegisterMapping
{
    public Guid Id { get; private set; }
    public Guid DriveProfileParameterId { get; private set; }
    public RegisterMappingDefinition Definition { get; private set; }
    public FirmwareCompatibility FirmwareCompatibility { get; private set; }
    public RegisterMappingStatus Status { get; private set; }
    public DatasheetProvenance? DatasheetProvenance { get; private set; }
    public HardwareValidationEvidence? HardwareValidationEvidence { get; private set; }
    public string? RejectionReason { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private RegisterMapping()
    {
        Definition = null!;
        FirmwareCompatibility = null!;
    }

    internal RegisterMapping(
        Guid driveProfileParameterId,
        RegisterMappingDefinition definition,
        FirmwareCompatibility firmwareCompatibility)
        : this(Guid.NewGuid(), driveProfileParameterId, definition, firmwareCompatibility)
    {
    }

    internal RegisterMapping(
        Guid id,
        Guid driveProfileParameterId,
        RegisterMappingDefinition definition,
        FirmwareCompatibility firmwareCompatibility)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Register mapping ID cannot be empty.", nameof(id));
        }

        if (driveProfileParameterId == Guid.Empty)
        {
            throw new ArgumentException("Profile parameter ID cannot be empty.", nameof(driveProfileParameterId));
        }

        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(firmwareCompatibility);

        Id = id;
        DriveProfileParameterId = driveProfileParameterId;
        Definition = definition;
        FirmwareCompatibility = firmwareCompatibility;
        Status = RegisterMappingStatus.Draft;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = CreatedAt;
    }

    internal bool IsEligibleForFirmware(string? firmwareVersion)
    {
        return Definition.IsProtocolSupported
            && (Status is RegisterMappingStatus.Documented or RegisterMappingStatus.HardwareVerified)
            && FirmwareCompatibility.IsCompatibleWith(firmwareVersion);
    }

    internal void UpdateDefinition(
        RegisterMappingDefinition definition,
        FirmwareCompatibility firmwareCompatibility)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(firmwareCompatibility);
        EnsureStatus(RegisterMappingStatus.Draft);

        Definition = definition;
        FirmwareCompatibility = firmwareCompatibility;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    internal void MarkDocumented(DatasheetProvenance provenance)
    {
        ArgumentNullException.ThrowIfNull(provenance);
        EnsureStatus(RegisterMappingStatus.Draft);

        if (!Definition.IsProtocolSupported)
        {
            throw new InvalidOperationException("Mappings for unsupported protocols cannot be documented.");
        }

        if (!FirmwareCompatibility.HasDocumentedRule)
        {
            throw new InvalidOperationException("Documented mappings require exact firmware identifiers.");
        }

        DatasheetProvenance = provenance;
        Status = RegisterMappingStatus.Documented;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    internal void MarkHardwareVerified(HardwareValidationEvidence evidence, Guid driveModelId)
    {
        ArgumentNullException.ThrowIfNull(evidence);
        EnsureStatus(RegisterMappingStatus.Documented);

        if (driveModelId == Guid.Empty || evidence.DriveModelId != driveModelId)
        {
            throw new InvalidOperationException("Hardware evidence must identify the mapping's DriveModel.");
        }

        if (!FirmwareCompatibility.IsCompatibleWith(evidence.FirmwareVersion))
        {
            throw new InvalidOperationException("Validation firmware is not explicitly compatible with this mapping.");
        }

        HardwareValidationEvidence = evidence;
        Status = RegisterMappingStatus.HardwareVerified;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    internal void Reject(string reason)
    {
        if (Status is not (RegisterMappingStatus.Draft or RegisterMappingStatus.Documented or RegisterMappingStatus.HardwareVerified))
        {
            throw new InvalidOperationException("Only draft or documented mappings can be rejected.");
        }

        RejectionReason = RequireValue(reason, nameof(reason));
        Status = RegisterMappingStatus.Rejected;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    internal void Deprecate()
    {
        if (Status is not (RegisterMappingStatus.Documented or RegisterMappingStatus.HardwareVerified))
        {
            throw new InvalidOperationException("Only documented mappings can be deprecated.");
        }

        Status = RegisterMappingStatus.Deprecated;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    private void EnsureStatus(RegisterMappingStatus expected)
    {
        if (Status != expected)
        {
            throw new InvalidOperationException(
                $"Mapping transition requires status '{expected}', but current status is '{Status}'.");
        }
    }

    private static string RequireValue(string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        return value;
    }
}
