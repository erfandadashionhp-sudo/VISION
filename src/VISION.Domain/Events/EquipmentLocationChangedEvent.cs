namespace VISION.Domain.Events;

public sealed record EquipmentLocationChangedEvent(
    Guid EquipmentId,
    Guid PreviousLocationId,
    Guid NewLocationId) : DomainEvent;
