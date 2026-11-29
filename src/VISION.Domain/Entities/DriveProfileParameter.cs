using System.Collections.ObjectModel;
using VISION.Domain.Enums;
using VISION.Domain.ValueObjects;

namespace VISION.Domain.Entities;

public class DriveProfileParameter
{
    private readonly List<RegisterMapping> _mappings = [];
    private readonly ReadOnlyCollection<RegisterMapping> _readOnlyMappings;
    private ReadOnlyCollection<string> _supportedEnumerationCodes;
    private readonly ReadOnlyCollection<string> _definedEnumerationCodes;
    private readonly ParameterDataType _dataType;

    public Guid Id { get; private set; }
    public Guid DriveProfileId { get; private set; }
    public Guid ParameterDefinitionId { get; private set; }
    public decimal? MinimumEngineeringValue { get; private set; }
    public decimal? MaximumEngineeringValue { get; private set; }
    public IReadOnlyCollection<string> SupportedEnumerationCodes => _supportedEnumerationCodes;
    public IReadOnlyCollection<RegisterMapping> Mappings => _readOnlyMappings;
    public string? Notes { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private DriveProfileParameter()
    {
        _readOnlyMappings = _mappings.AsReadOnly();
        _supportedEnumerationCodes = Array.AsReadOnly(Array.Empty<string>());
        _definedEnumerationCodes = Array.AsReadOnly(Array.Empty<string>());
    }

    internal DriveProfileParameter(
        Guid id,
        Guid driveProfileId,
        ParameterDefinition definition,
        decimal? minimumEngineeringValue,
        decimal? maximumEngineeringValue,
        IEnumerable<string>? supportedEnumerationCodes,
        string? notes)
    {
        ArgumentNullException.ThrowIfNull(definition);

        if (id == Guid.Empty)
        {
            throw new ArgumentException("Profile parameter ID cannot be empty.", nameof(id));
        }

        if (driveProfileId == Guid.Empty)
        {
            throw new ArgumentException("Drive profile ID cannot be empty.", nameof(driveProfileId));
        }

        if (definition.Id == Guid.Empty)
        {
            throw new ArgumentException("Parameter definition ID cannot be empty.", nameof(definition));
        }

        ValidateModelMetadata(
            definition.DataType,
            definition.EnumerationOptions.Select(option => option.Code),
            minimumEngineeringValue,
            maximumEngineeringValue,
            supportedEnumerationCodes,
            out var supportedCodes);
        var normalizedNotes = RequireOptionalValue(notes, nameof(notes));

        Id = id;
        DriveProfileId = driveProfileId;
        ParameterDefinitionId = definition.Id;
        _dataType = definition.DataType;
        _definedEnumerationCodes = Array.AsReadOnly(definition.EnumerationOptions.Select(option => option.Code).ToArray());
        _supportedEnumerationCodes = Array.AsReadOnly(supportedCodes);
        _readOnlyMappings = _mappings.AsReadOnly();
        MinimumEngineeringValue = minimumEngineeringValue;
        MaximumEngineeringValue = maximumEngineeringValue;
        Notes = normalizedNotes;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = CreatedAt;
    }

    internal void UpdateModelMetadata(
        decimal? minimumEngineeringValue,
        decimal? maximumEngineeringValue,
        IEnumerable<string>? supportedEnumerationCodes,
        string? notes)
    {
        ValidateModelMetadata(
            _dataType,
            _definedEnumerationCodes,
            minimumEngineeringValue,
            maximumEngineeringValue,
            supportedEnumerationCodes,
            out var supportedCodes);
        foreach (var mapping in _mappings)
        {
            ValidateMappingDefinition(mapping.Definition, supportedCodes);
        }

        var normalizedNotes = RequireOptionalValue(notes, nameof(notes));

        MinimumEngineeringValue = minimumEngineeringValue;
        MaximumEngineeringValue = maximumEngineeringValue;
        _supportedEnumerationCodes = Array.AsReadOnly(supportedCodes);
        Notes = normalizedNotes;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    internal void AddMapping(RegisterMapping mapping)
    {
        ArgumentNullException.ThrowIfNull(mapping);
        if (mapping.DriveProfileParameterId != Id)
        {
            throw new InvalidOperationException("The mapping belongs to another profile parameter.");
        }

        ValidateMappingDefinition(mapping.Definition);
        _mappings.Add(mapping);
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    internal RegisterMapping FindMapping(Guid mappingId)
    {
        return _mappings.FirstOrDefault(mapping => mapping.Id == mappingId)
            ?? throw new InvalidOperationException("The register mapping does not belong to this profile parameter.");
    }

    private static void ValidateModelMetadata(
        ParameterDataType dataType,
        IEnumerable<string> definedEnumerationCodes,
        decimal? minimum,
        decimal? maximum,
        IEnumerable<string>? supportedEnumerationCodes,
        out string[] supportedCodes)
    {
        if (minimum.HasValue && maximum.HasValue && minimum.Value > maximum.Value)
        {
            throw new ArgumentException("Minimum engineering value cannot exceed the maximum.");
        }

        if ((minimum.HasValue || maximum.HasValue)
            && dataType is not (ParameterDataType.Integer or ParameterDataType.Decimal))
        {
            throw new ArgumentException("Engineering limits only apply to numeric parameters.");
        }

        var definedCodes = definedEnumerationCodes.ToArray();
        supportedCodes = (supportedEnumerationCodes ?? [])
            .Select((code, index) => RequireValue(code, $"supportedEnumerationCodes[{index}]").Trim())
            .ToArray();

        if (supportedCodes.Length > 0)
        {
            if (dataType != ParameterDataType.Enumeration)
            {
                throw new ArgumentException("Enumeration restrictions only apply to enumeration parameters.");
            }

            if (supportedCodes.Distinct(StringComparer.Ordinal).Count() != supportedCodes.Length)
            {
                throw new ArgumentException("Supported enumeration codes must be unique.", nameof(supportedEnumerationCodes));
            }

            if (supportedCodes.Except(definedCodes, StringComparer.Ordinal).Any())
            {
                throw new ArgumentException("A supported enumeration code is not defined by the parameter.");
            }
        }
    }

    internal void UpdateMappingDefinition(
        Guid mappingId,
        RegisterMappingDefinition definition,
        FirmwareCompatibility firmwareCompatibility)
    {
        ValidateMappingDefinition(definition);
        FindMapping(mappingId).UpdateDefinition(definition, firmwareCompatibility);
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    private void ValidateMappingDefinition(
        RegisterMappingDefinition definition,
        IReadOnlyCollection<string>? supportedEnumerationCodes = null)
    {
        ArgumentNullException.ThrowIfNull(definition);

        if (_dataType != ParameterDataType.Enumeration)
        {
            if (definition.RawDataType == RegisterRawDataType.Enumeration)
            {
                throw new ArgumentException("Enumeration register data requires an enumeration parameter.", nameof(definition));
            }

            return;
        }

        if (definition.RawDataType != RegisterRawDataType.Enumeration)
        {
            throw new ArgumentException("Enumeration parameters require an enumeration register mapping.", nameof(definition));
        }

        var supportedCodes = supportedEnumerationCodes ?? _supportedEnumerationCodes;
        var expectedCodes = supportedCodes.Count > 0
            ? supportedCodes
            : _definedEnumerationCodes;
        var mappedCodes = definition.EnumerationValueMappings
            .Select(mapping => mapping.ParameterOptionCode)
            .Distinct(StringComparer.Ordinal)
            .ToHashSet(StringComparer.Ordinal);

        if (!expectedCodes.ToHashSet(StringComparer.Ordinal).SetEquals(mappedCodes))
        {
            throw new ArgumentException(
                "Register enumeration mappings must cover exactly the parameter options supported by this profile.",
                nameof(definition));
        }
    }

    private static string RequireValue(string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        return value;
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
