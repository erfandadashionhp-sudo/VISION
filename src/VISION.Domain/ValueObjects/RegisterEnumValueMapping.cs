namespace VISION.Domain.ValueObjects;

public sealed record RegisterEnumValueMapping
{
    public string RawValue { get; }
    public string ParameterOptionCode { get; }

    public RegisterEnumValueMapping(string rawValue, string parameterOptionCode)
    {
        RawValue = RequireValue(rawValue, nameof(rawValue)).Trim();
        ParameterOptionCode = RequireValue(parameterOptionCode, nameof(parameterOptionCode)).Trim();
    }

    private static string RequireValue(string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        return value;
    }
}
