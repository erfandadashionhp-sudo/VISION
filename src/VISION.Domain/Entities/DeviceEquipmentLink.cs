namespace VISION.Domain.Entities;

public class DeviceEquipmentLink
{
    public Guid Id { get; private set; }
    public Guid DeviceId { get; private set; }
    public Guid EquipmentId { get; private set; }
    public string RelationshipType { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public DeviceEquipmentLink(Guid deviceId, Guid equipmentId, string relationshipType)
        : this(Guid.NewGuid(), deviceId, equipmentId, relationshipType)
    {
    }

    public DeviceEquipmentLink(Guid id, Guid deviceId, Guid equipmentId, string relationshipType)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Device-equipment link ID cannot be empty.", nameof(id));
        }

        if (deviceId == Guid.Empty)
        {
            throw new ArgumentException("Device ID cannot be empty.", nameof(deviceId));
        }

        if (equipmentId == Guid.Empty)
        {
            throw new ArgumentException("Equipment ID cannot be empty.", nameof(equipmentId));
        }

        if (deviceId == equipmentId)
        {
            throw new ArgumentException("A device cannot link to equipment with the same identifier.");
        }

        Id = id;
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
