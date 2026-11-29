namespace VISION.Domain.Entities;

public class Manufacturer
{
    public Guid Id { get; private set; }
    public string Code { get; private set; }
    public string Name { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private Manufacturer()
    {
        Code = string.Empty;
        Name = string.Empty;
    }

    public Manufacturer(string code, string name)
        : this(Guid.NewGuid(), code, name)
    {
    }

    public Manufacturer(Guid id, string code, string name)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Manufacturer ID cannot be empty.", nameof(id));
        }

        Id = id;
        Code = RequireIdentity(code, nameof(code));
        Name = RequireValue(name, nameof(name));
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = CreatedAt;
    }

    public void Update(string code, string name)
    {
        var updatedCode = RequireIdentity(code, nameof(code));
        var updatedName = RequireValue(name, nameof(name));

        Code = updatedCode;
        Name = updatedName;
        UpdatedAt = DateTimeOffset.UtcNow;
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
            throw new ArgumentException("Manufacturer codes cannot contain control characters.", parameterName);
        }

        return identity;
    }
}
