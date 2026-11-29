namespace VISION.Domain.ValueObjects;

public sealed record ParameterEnumOption
{
    public string Code { get; }
    public string Name { get; }

    public ParameterEnumOption(string code, string name)
    {
        Code = RequireValue(code, nameof(code)).Trim();
        Name = RequireValue(name, nameof(name));
    }

    private static string RequireValue(string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        return value;
    }
}
