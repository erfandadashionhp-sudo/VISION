namespace VISION.Domain.Events;

public sealed record DeviceLocationChangedEvent(
    Guid DeviceId,
    Guid PreviousLocationId,
    Guid NewLocationId) : DomainEvent;
