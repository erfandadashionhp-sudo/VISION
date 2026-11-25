namespace VISION.Application.Exceptions;

public sealed class DuplicateRelationshipException : Exception
{
    public DuplicateRelationshipException(Guid deviceId, Guid equipmentId)
        : base($"Device '{deviceId}' is already linked to equipment '{equipmentId}'.")
    {
        DeviceId = deviceId;
        EquipmentId = equipmentId;
    }

    public Guid DeviceId { get; }
    public Guid EquipmentId { get; }
}
