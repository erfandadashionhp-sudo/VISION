namespace VISION.Domain.Entities;

public class Factory
{
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public string Name { get; private set; }
    public string Code { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private Factory()
    {
        Name = string.Empty;
        Code = string.Empty;
    }

    public Factory(Guid customerId, string name, string code)
        : this(Guid.NewGuid(), customerId, name, code)
    {
    }

    public Factory(Guid id, Guid customerId, string name, string code)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Factory ID cannot be empty.", nameof(id));
        }

        if (customerId == Guid.Empty)
        {
            throw new ArgumentException("Customer ID cannot be empty.", nameof(customerId));
        }

        Id = id;
        CustomerId = customerId;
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
