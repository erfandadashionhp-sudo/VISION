namespace VISION.Domain.Entities;

public class Location
{
    public Guid Id { get; private set; }
    public Guid FactoryId { get; private set; }
    public Guid? ParentLocationId { get; private set; }
    public string Name { get; private set; }
    public string Code { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private Location()
    {
        Name = string.Empty;
        Code = string.Empty;
    }

    public Location(Guid factoryId, Guid? parentLocationId, string name, string code)
        : this(Guid.NewGuid(), factoryId, parentLocationId, name, code)
    {
    }

    public Location(Guid id, Guid factoryId, Guid? parentLocationId, string name, string code)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Location ID cannot be empty.", nameof(id));
        }

        if (factoryId == Guid.Empty)
        {
            throw new ArgumentException("Factory ID cannot be empty.", nameof(factoryId));
        }

        if (parentLocationId == Guid.Empty)
        {
            throw new ArgumentException("Parent location ID cannot be empty.", nameof(parentLocationId));
        }

        Id = id;
        FactoryId = factoryId;
        ParentLocationId = parentLocationId;
        Name = RequireValue(name, nameof(name));
        Code = RequireValue(code, nameof(code));
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = CreatedAt;
    }

    public void Update(string name, string code, Guid? parentLocationId)
    {
        if (parentLocationId == Guid.Empty)
        {
            throw new ArgumentException("Parent location ID cannot be empty.", nameof(parentLocationId));
        }

        if (parentLocationId == Id)
        {
            throw new InvalidOperationException("A location cannot be its own parent.");
        }

        var updatedName = RequireValue(name, nameof(name));
        var updatedCode = RequireValue(code, nameof(code));

        Name = updatedName;
        Code = updatedCode;
        ParentLocationId = parentLocationId;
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
