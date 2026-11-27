using System.Collections.ObjectModel;
using VISION.Domain.Events;

namespace VISION.Domain.Entities;

public class Device
{
    public Guid Id { get; private set; }
    public Guid FactoryId { get; private set; }
    public Guid LocationId { get; private set; }
    public string Name { get; private set; }
    public string Identifier { get; private set; }
    public string? Description { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    private readonly List<IDomainEvent> _domainEvents = new();
    public ReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    private Device()
    {
        Name = string.Empty;
        Identifier = string.Empty;
    }

    public Device(Guid factoryId, Guid locationId, string name, string identifier, string? description = null)
        : this(Guid.NewGuid(), factoryId, locationId, name, identifier, description)
    {
    }

    public Device(Guid id, Guid factoryId, Guid locationId, string name, string identifier, string? description = null)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Device ID cannot be empty.", nameof(id));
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
        Identifier = RequireValue(identifier, nameof(identifier));
        Description = description;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = CreatedAt;
    }

    public void Update(string name, string identifier, string? description, Guid locationId)
    {
        var updatedName = RequireValue(name, nameof(name));
        var updatedIdentifier = RequireValue(identifier, nameof(identifier));

        if (locationId == Guid.Empty)
        {
            throw new ArgumentException("Location ID cannot be empty.", nameof(locationId));
        }

        var previousLocationId = LocationId;
        Name = updatedName;
        Identifier = updatedIdentifier;
        Description = description;
        LocationId = locationId;
        Touch();

        if (previousLocationId != locationId)
        {
            _domainEvents.Add(new DeviceLocationChangedEvent(Id, previousLocationId, locationId));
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
