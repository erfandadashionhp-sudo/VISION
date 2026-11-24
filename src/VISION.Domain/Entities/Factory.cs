namespace VISION.Domain.Entities;

public class Factory
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Code { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public Factory(string name, string code)
        : this(Guid.NewGuid(), name, code)
    {
    }

    public Factory(Guid id, string name, string code)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Factory ID cannot be empty.", nameof(id));
        }

        Id = id;
        Name = RequireValue(name, nameof(name));
        Code = RequireValue(code, nameof(code));
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = CreatedAt;
    }

    public void Update(string name, string code)
    {
        var updatedName = RequireValue(name, nameof(name));
        var updatedCode = RequireValue(code, nameof(code));

        Name = updatedName;
        Code = updatedCode;
        Touch();
    }

    private void Touch()
    {
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    private static string RequireValue(string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        return value;
    }
}
