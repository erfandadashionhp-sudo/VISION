using System.Collections.ObjectModel;
using VISION.Domain.Enums;
using VISION.Domain.ValueObjects;

namespace VISION.Domain.Entities;

public class ParameterDefinition
{
    private readonly ReadOnlyCollection<ParameterEnumOption> _enumerationOptions;

    public Guid Id { get; private set; }
    public string Key { get; private set; }
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public ParameterDataType DataType { get; private set; }
    public string? EngineeringUnit { get; private set; }
    public IReadOnlyCollection<ParameterEnumOption> EnumerationOptions => _enumerationOptions;
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private ParameterDefinition()
    {
        Key = string.Empty;
        Name = string.Empty;
        _enumerationOptions = Array.AsReadOnly(Array.Empty<ParameterEnumOption>());
    }

    public ParameterDefinition(
        string key,
        string name,
        ParameterDataType dataType,
        string? engineeringUnit = null,
        string? description = null,
        IEnumerable<ParameterEnumOption>? enumerationOptions = null)
        : this(Guid.NewGuid(), key, name, dataType, engineeringUnit, description, enumerationOptions)
    {
    }

    public ParameterDefinition(
        Guid id,
        string key,
        string name,
        ParameterDataType dataType,
        string? engineeringUnit = null,
        string? description = null,
        IEnumerable<ParameterEnumOption>? enumerationOptions = null)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Parameter definition ID cannot be empty.", nameof(id));
        }

        if (!Enum.IsDefined(typeof(ParameterDataType), dataType))
        {
            throw new ArgumentOutOfRangeException(nameof(dataType));
        }

        var options = (enumerationOptions ?? []).ToArray();
        if (options.Any(option => option is null))
        {
            throw new ArgumentException("Enumeration options cannot contain null entries.", nameof(enumerationOptions));
        }

        if (dataType == ParameterDataType.Enumeration)
        {
            if (options.Length == 0)
            {
                throw new ArgumentException("Enumeration parameters require at least one option.", nameof(enumerationOptions));
            }

            if (options.Select(option => option.Code).Distinct(StringComparer.Ordinal).Count() != options.Length)
            {
                throw new ArgumentException("Enumeration option codes must be unique.", nameof(enumerationOptions));
            }
        }
        else if (options.Length > 0)
        {
            throw new ArgumentException("Only enumeration parameters can define enumeration options.", nameof(enumerationOptions));
        }

        if (engineeringUnit is not null && dataType is not (ParameterDataType.Integer or ParameterDataType.Decimal))
        {
            throw new ArgumentException("Engineering units only apply to numeric parameters.", nameof(engineeringUnit));
        }

        Id = id;
        Key = RequireIdentity(key, nameof(key));
        Name = RequireValue(name, nameof(name));
        Description = RequireOptionalValue(description, nameof(description));
        DataType = dataType;
        EngineeringUnit = RequireOptionalValue(engineeringUnit, nameof(engineeringUnit));
        _enumerationOptions = Array.AsReadOnly(options);
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = CreatedAt;
    }

    private static string RequireValue(string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        return value;
    }

    private static string RequireIdentity(string value, string parameterName)
    {
        var identity = RequireValue(value, parameterName).Trim();
        if (identity.Any(char.IsControl))
        {
            throw new ArgumentException("Parameter keys cannot contain control characters.", parameterName);
        }

        return identity;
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
