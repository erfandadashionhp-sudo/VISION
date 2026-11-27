namespace VISION.Domain.Entities;

public class Customer
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private Customer()
    {
    }

    public Customer(string name, string code)
        : this(Guid.NewGuid(), name, code)
    {
    }

    public Customer(Guid id, string name, string code)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Customer ID cannot be empty.", nameof(id));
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
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    private static string RequireValue(string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        return value;
    }
}
