using System.Collections.ObjectModel;

namespace VISION.Domain.ValueObjects;

public sealed class FirmwareCompatibility
{
    private readonly ReadOnlyCollection<string> _supportedVersions;

    public IReadOnlyCollection<string> SupportedVersions => _supportedVersions;
    public string? ManufacturerNote { get; }
    public bool HasDocumentedRule => _supportedVersions.Count > 0;

    public FirmwareCompatibility(
        IEnumerable<string>? supportedVersions = null,
        string? manufacturerNote = null)
    {
        var versions = (supportedVersions ?? [])
            .Select((version, index) => RequireIdentifier(version, $"supportedVersions[{index}]"))
            .ToArray();

        if (versions.Distinct(StringComparer.Ordinal).Count() != versions.Length)
        {
            throw new ArgumentException("Supported firmware versions must be unique.", nameof(supportedVersions));
        }

        _supportedVersions = Array.AsReadOnly(versions);
        ManufacturerNote = RequireOptionalValue(manufacturerNote, nameof(manufacturerNote));
    }

    public bool IsCompatibleWith(string? firmwareVersion)
    {
        if (string.IsNullOrWhiteSpace(firmwareVersion))
        {
            return false;
        }

        if (firmwareVersion.Any(char.IsControl))
        {
            return false;
        }

        var reportedVersion = firmwareVersion.Trim();
        return _supportedVersions.Contains(reportedVersion, StringComparer.Ordinal);
    }

    private static string RequireIdentifier(string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        var identifier = value.Trim();
        if (identifier.Any(char.IsControl))
        {
            throw new ArgumentException("Firmware identifiers cannot contain control characters.", parameterName);
        }

        return identifier;
    }

    private static string? RequireOptionalValue(string? value, string parameterName)
    {
        return value is null ? null : RequireIdentifier(value, parameterName);
    }
}
