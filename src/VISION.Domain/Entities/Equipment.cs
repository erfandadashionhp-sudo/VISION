using System.Collections.ObjectModel;
using VISION.Domain.Events;

namespace VISION.Domain.Entities;

public class Equipment
{
    public Guid Id { get; private set; }
    public Guid FactoryId { get; private set; }
    public Guid LocationId { get; private set; }
    public string Name { get; private set; }
    public string Tag { get; private set; }
    public string? Description { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    private readonly List<IDomainEvent> _domainEvents = new();
    public ReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    private Equipment()
    {
        Name = string.Empty;
        Tag = string.Empty;
    }

    public Equipment(Guid factoryId, Guid locationId, string name, string tag, string? description = null)
        : this(Guid.NewGuid(), factoryId, locationId, name, tag, description)
    {
    }

    public Equipment(Guid id, Guid factoryId, Guid locationId, string name, string tag, string? description = null)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Equipment ID cannot be empty.", nameof(id));
        }

        if (factoryId == Guid.Empty)
        {
            throw new ArgumentException("Factory ID cannot be empty.", nameof(factoryId));
        }

        if (locationId == Guid.Empty)
        {
            throw new ArgumentException("Location ID cannot be empty.", nameof(locationId));
        }

        Id = id;
        FactoryId = factoryId;
        LocationId = locationId;
        Name = RequireValue(name, nameof(name));
        Tag = RequireValue(tag, nameof(tag));
        Description = description;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = CreatedAt;
    }

    public void Update(string name, string tag, string? description, Guid locationId)
    {
        var updatedName = RequireValue(name, nameof(name));
        var updatedTag = RequireValue(tag, nameof(tag));

        if (locationId == Guid.Empty)
        {
            throw new ArgumentException("Location ID cannot be empty.", nameof(locationId));
        }

        var previousLocationId = LocationId;
        Name = updatedName;
        Tag = updatedTag;
        Description = description;
        LocationId = locationId;
        Touch();

        if (previousLocationId != locationId)
        {
            _domainEvents.Add(new EquipmentLocationChangedEvent(Id, previousLocationId, locationId));
        }
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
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
