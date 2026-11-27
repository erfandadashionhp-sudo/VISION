namespace VISION.Domain.Entities;

public class DeviceEquipmentLink
{
    public Guid Id { get; private set; }
    public Guid FactoryId { get; private set; }
    public Guid DeviceId { get; private set; }
    public Guid EquipmentId { get; private set; }
    public string RelationshipType { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private DeviceEquipmentLink()
    {
        RelationshipType = string.Empty;
    }

    public DeviceEquipmentLink(Guid factoryId, Guid deviceId, Guid equipmentId, string relationshipType)
        : this(Guid.NewGuid(), factoryId, deviceId, equipmentId, relationshipType)
    {
    }

    public DeviceEquipmentLink(Guid id, Guid factoryId, Guid deviceId, Guid equipmentId, string relationshipType)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Device-equipment link ID cannot be empty.", nameof(id));
        }

        if (factoryId == Guid.Empty)
        {
            throw new ArgumentException("Factory ID cannot be empty.", nameof(factoryId));
        }

        if (deviceId == Guid.Empty)
        {
            throw new ArgumentException("Device ID cannot be empty.", nameof(deviceId));
        }

        if (equipmentId == Guid.Empty)
        {
            throw new ArgumentException("Equipment ID cannot be empty.", nameof(equipmentId));
        }

        Id = id;
        FactoryId = factoryId;
        DeviceId = deviceId;
        EquipmentId = equipmentId;
        RelationshipType = RequireValue(relationshipType, nameof(relationshipType));
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public void UpdateRelationshipType(string relationshipType)
    {
        RelationshipType = RequireValue(relationshipType, nameof(relationshipType));
    }

    private static string RequireValue(string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        return value;
    }
}
