namespace VISION.Domain.ValueObjects;

public sealed record HardwareValidationEvidence
{
    public Guid DriveModelId { get; }
    public string FirmwareVersion { get; }
    public string TransportDescription { get; }
    public DateTimeOffset ValidatedAt { get; }
    public string? EvidenceReference { get; }

    public HardwareValidationEvidence(
        Guid driveModelId,
        string firmwareVersion,
        string transportDescription,
        DateTimeOffset validatedAt,
        string? evidenceReference = null)
    {
        if (driveModelId == Guid.Empty)
        {
            throw new ArgumentException("Drive model ID cannot be empty.", nameof(driveModelId));
        }

        DriveModelId = driveModelId;
        FirmwareVersion = RequireIdentifier(firmwareVersion, nameof(firmwareVersion));
        TransportDescription = RequireValue(transportDescription, nameof(transportDescription));

        if (validatedAt == default)
        {
            throw new ArgumentException("Validation timestamp is required.", nameof(validatedAt));
        }

        ValidatedAt = validatedAt;
        EvidenceReference = RequireOptionalValue(evidenceReference, nameof(evidenceReference));
    }

    private static string RequireValue(string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        return value.Trim();
    }

    private static string RequireIdentifier(string value, string parameterName)
    {
        var identifier = RequireValue(value, parameterName);
        if (identifier.Any(char.IsControl))
        {
            throw new ArgumentException("Firmware identifiers cannot contain control characters.", parameterName);
        }

        return identifier;
    }

    private static string? RequireOptionalValue(string? value, string parameterName)
    {
        if (value is not null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        }

        return value;
    }
}
