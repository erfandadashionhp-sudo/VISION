using VISION.Domain.Entities;
using VISION.Domain.Events;

var tests = new (string Name, Action Run)[]
{
    ("customer identity and updates", CustomerIdentityAndUpdates),
    ("constructor validation", ConstructorValidation),
    ("empty guid rejection", EmptyGuidRejection),
    ("blank required strings", BlankRequiredStrings),
    ("successful factory update", SuccessfulFactoryUpdate),
    ("location self-parent prevention", LocationSelfParentPrevention),
    ("location failed updates are atomic", LocationFailedUpdatesAreAtomic),
    ("device location change event", DeviceLocationChangeEvent),
    ("equipment location change event", EquipmentLocationChangeEvent),
    ("device failed updates are atomic", DeviceFailedUpdatesAreAtomic),
    ("equipment failed updates are atomic", EquipmentFailedUpdatesAreAtomic),
    ("same-location updates do not raise events", SameLocationUpdatesDoNotRaiseEvents),
    ("domain event collections are read-only", DomainEventCollectionsAreReadOnly),
    ("device equipment link validation", DeviceEquipmentLinkValidation)
};

var failures = 0;

foreach (var test in tests)
{
    try
    {
        test.Run();
        Console.WriteLine($"PASS: {test.Name}");
    }
    catch (Exception exception)
    {
        failures++;
        Console.WriteLine($"FAIL: {test.Name}");
        Console.WriteLine(exception);
    }
}

if (failures > 0)
{
    Console.WriteLine($"{failures} test(s) failed.");
    return 1;
}

Console.WriteLine($"{tests.Length} test(s) passed.");
return 0;

static void ConstructorValidation()
{
    var customerId = Guid.NewGuid();
    var customer = new Customer(customerId, "Example Customer", "CUST-1");
    Assert(customer.Id == customerId, "Customer should preserve its supplied ID.");

    var factoryId = Guid.NewGuid();
    var factory = new Factory(factoryId, customerId, "Main Factory", "MF-1");
    Assert(factory.Id == factoryId, "Factory should preserve its supplied ID.");
    Assert(factory.CustomerId == customerId, "Factory should retain its owning customer.");
    Assert(factory.CreatedAt == factory.UpdatedAt, "Initial timestamps should match.");

    var locationId = Guid.NewGuid();
    var location = new Location(locationId, factoryId, null, "Production", "PROD");
    Assert(location.Id == locationId, "Location should preserve its supplied ID.");
    Assert(location.ParentLocationId is null, "A root location should have no parent.");
}

static void CustomerIdentityAndUpdates()
{
    var id = Guid.NewGuid();
    var customer = new Customer(id, "Customer One", "CUST-1");
    var createdAt = customer.CreatedAt;

    customer.Update("Customer North", "CUST-N");

    Assert(customer.Id == id, "Customer ID must not change.");
    Assert(customer.CreatedAt == createdAt, "Customer CreatedAt must not change.");
    Assert(customer.Name == "Customer North" && customer.Code == "CUST-N", "Customer details should update.");
    Assert(customer.UpdatedAt >= createdAt, "Customer UpdatedAt should remain valid.");
    AssertThrows<ArgumentException>(() => new Customer(Guid.Empty, "Customer", "C"));
    AssertThrows<ArgumentException>(() => new Customer(" ", "C"));
}

static void EmptyGuidRejection()
{
    AssertThrows<ArgumentException>(() => new Factory(Guid.Empty, Guid.NewGuid(), "Factory", "F"));
    AssertThrows<ArgumentException>(() => new Factory(Guid.NewGuid(), Guid.Empty, "Factory", "F"));
    AssertThrows<ArgumentException>(() => new Location(Guid.Empty, Guid.NewGuid(), null, "Location", "L"));
    AssertThrows<ArgumentException>(() => new Equipment(Guid.Empty, Guid.NewGuid(), Guid.NewGuid(), "Pump", "P"));
    AssertThrows<ArgumentException>(() => new Device(Guid.Empty, Guid.NewGuid(), Guid.NewGuid(), "VFD", "VFD-1"));
    AssertThrows<ArgumentException>(() => new DeviceEquipmentLink(Guid.Empty, Guid.NewGuid(), Guid.NewGuid(), "Monitors"));
}

static void BlankRequiredStrings()
{
    AssertThrows<ArgumentException>(() => new Factory(Guid.NewGuid(), " ", "F"));
    AssertThrows<ArgumentException>(() => new Location(Guid.NewGuid(), null, "", "L"));
    AssertThrows<ArgumentException>(() => new Equipment(Guid.NewGuid(), Guid.NewGuid(), " ", "P"));
    AssertThrows<ArgumentException>(() => new Device(Guid.NewGuid(), Guid.NewGuid(), "VFD", " "));
    AssertThrows<ArgumentException>(() => new DeviceEquipmentLink(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), " "));
}

static void SuccessfulFactoryUpdate()
{
    var id = Guid.NewGuid();
    var factory = new Factory(id, Guid.NewGuid(), "Main Factory", "MF-1");
    var createdAt = factory.CreatedAt;

    factory.Update("North Factory", "NF-1");

    Assert(factory.Id == id, "Factory ID must not change.");
    Assert(factory.CreatedAt == createdAt, "Factory CreatedAt must not change.");
    Assert(factory.Name == "North Factory", "Factory name should update.");
    Assert(factory.Code == "NF-1", "Factory code should update.");
    Assert(factory.UpdatedAt >= createdAt, "Factory UpdatedAt should remain valid.");
}

static void LocationSelfParentPrevention()
{
    var location = new Location(Guid.NewGuid(), null, "Workshop", "SHOP");
    AssertThrows<InvalidOperationException>(() => location.Update("Workshop", "SHOP", location.Id));
    Assert(location.ParentLocationId is null, "Failed update must not change the parent.");
}

static void LocationFailedUpdatesAreAtomic()
{
    var location = new Location(
        Guid.NewGuid(),
        Guid.NewGuid(),
        Guid.NewGuid(),
        "Workshop",
        "SHOP");
    var newParentLocationId = Guid.NewGuid();

    AssertLocationUpdateIsAtomic<ArgumentException>(
        location,
        () => location.Update("Renamed Workshop", " ", newParentLocationId));
    AssertLocationUpdateIsAtomic<ArgumentException>(
        location,
        () => location.Update(" ", "NEW", newParentLocationId));
    AssertLocationUpdateIsAtomic<ArgumentException>(
        location,
        () => location.Update("Renamed Workshop", "NEW", Guid.Empty));
    AssertLocationUpdateIsAtomic<InvalidOperationException>(
        location,
        () => location.Update("Renamed Workshop", "NEW", location.Id));
}

static void DeviceLocationChangeEvent()
{
    var deviceId = Guid.NewGuid();
    var originalLocationId = Guid.NewGuid();
    var newLocationId = Guid.NewGuid();
    var device = new Device(deviceId, Guid.NewGuid(), originalLocationId, "VFD", "VFD-001");
    var createdAt = device.CreatedAt;

    device.Update("Main VFD", "VFD-001-A", "Variable frequency drive", newLocationId);

    Assert(device.Id == deviceId, "Device ID must not change.");
    Assert(device.CreatedAt == createdAt, "Device CreatedAt must not change.");
    Assert(device.LocationId == newLocationId, "Device location should update.");
    Assert(device.DomainEvents.Count == 1, "One location-change event should be raised.");

    var changedEvent = AssertSingle<DeviceLocationChangedEvent>(device.DomainEvents);
    Assert(changedEvent.DeviceId == deviceId, "Event should identify the device.");
    Assert(changedEvent.PreviousLocationId == originalLocationId, "Event should contain the previous location.");
    Assert(changedEvent.NewLocationId == newLocationId, "Event should contain the new location.");
    Assert(changedEvent.Id != Guid.Empty, "Event should have a unique ID.");
    Assert(changedEvent.OccurredAtUtc <= DateTimeOffset.UtcNow, "Event timestamp should be UTC.");
}

static void EquipmentLocationChangeEvent()
{
    var equipmentId = Guid.NewGuid();
    var originalLocationId = Guid.NewGuid();
    var newLocationId = Guid.NewGuid();
    var equipment = new Equipment(equipmentId, Guid.NewGuid(), originalLocationId, "Pump", "PMP-001");
    var createdAt = equipment.CreatedAt;

    equipment.Update("Cooling Pump", "PMP-001-A", "Main cooling pump", newLocationId);

    Assert(equipment.Id == equipmentId, "Equipment ID must not change.");
    Assert(equipment.CreatedAt == createdAt, "Equipment CreatedAt must not change.");
    Assert(equipment.LocationId == newLocationId, "Equipment location should update.");
    Assert(equipment.DomainEvents.Count == 1, "One location-change event should be raised.");

    var changedEvent = AssertSingle<EquipmentLocationChangedEvent>(equipment.DomainEvents);
    Assert(changedEvent.EquipmentId == equipmentId, "Event should identify the equipment.");
    Assert(changedEvent.PreviousLocationId == originalLocationId, "Event should contain the previous location.");
    Assert(changedEvent.NewLocationId == newLocationId, "Event should contain the new location.");
}

static void DeviceFailedUpdatesAreAtomic()
{
    var device = new Device(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "VFD", "VFD-001", "Original");
    device.Update("VFD", "VFD-001", "Original", Guid.NewGuid());

    AssertDeviceUpdateIsAtomic(device, () => device.Update(" ", "VFD-002", "Changed", Guid.NewGuid()));
    AssertDeviceUpdateIsAtomic(device, () => device.Update("Changed", " ", "Changed", Guid.NewGuid()));
    AssertDeviceUpdateIsAtomic(device, () => device.Update("Changed", "VFD-002", "Changed", Guid.Empty));
}

static void EquipmentFailedUpdatesAreAtomic()
{
    var equipment = new Equipment(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "Pump", "PMP-001", "Original");
    equipment.Update("Pump", "PMP-001", "Original", Guid.NewGuid());

    AssertEquipmentUpdateIsAtomic(equipment, () => equipment.Update(" ", "PMP-002", "Changed", Guid.NewGuid()));
    AssertEquipmentUpdateIsAtomic(equipment, () => equipment.Update("Changed", " ", "Changed", Guid.NewGuid()));
    AssertEquipmentUpdateIsAtomic(equipment, () => equipment.Update("Changed", "PMP-002", "Changed", Guid.Empty));
}

static void AssertDeviceUpdateIsAtomic(Device device, Action update)
{
    var id = device.Id;
    var factoryId = device.FactoryId;
    var locationId = device.LocationId;
    var name = device.Name;
    var identifier = device.Identifier;
    var description = device.Description;
    var createdAt = device.CreatedAt;
    var updatedAt = device.UpdatedAt;
    var events = device.DomainEvents.ToArray();

    AssertThrows<ArgumentException>(update);

    Assert(device.Id == id, "Failed update must preserve Device ID.");
    Assert(device.FactoryId == factoryId, "Failed update must preserve Device FactoryId.");
    Assert(device.LocationId == locationId, "Failed update must preserve Device LocationId.");
    Assert(device.Name == name, "Failed update must preserve Device name.");
    Assert(device.Identifier == identifier, "Failed update must preserve Device identifier.");
    Assert(device.Description == description, "Failed update must preserve Device description.");
    Assert(device.CreatedAt == createdAt, "Failed update must preserve Device CreatedAt.");
    Assert(device.UpdatedAt == updatedAt, "Failed update must preserve Device UpdatedAt.");
    Assert(device.DomainEvents.SequenceEqual(events), "Failed update must preserve Device domain events.");
}

static void AssertEquipmentUpdateIsAtomic(Equipment equipment, Action update)
{
    var id = equipment.Id;
    var factoryId = equipment.FactoryId;
    var locationId = equipment.LocationId;
    var name = equipment.Name;
    var tag = equipment.Tag;
    var description = equipment.Description;
    var createdAt = equipment.CreatedAt;
    var updatedAt = equipment.UpdatedAt;
    var events = equipment.DomainEvents.ToArray();

    AssertThrows<ArgumentException>(update);

    Assert(equipment.Id == id, "Failed update must preserve Equipment ID.");
    Assert(equipment.FactoryId == factoryId, "Failed update must preserve Equipment FactoryId.");
    Assert(equipment.LocationId == locationId, "Failed update must preserve Equipment LocationId.");
    Assert(equipment.Name == name, "Failed update must preserve Equipment name.");
    Assert(equipment.Tag == tag, "Failed update must preserve Equipment tag.");
    Assert(equipment.Description == description, "Failed update must preserve Equipment description.");
    Assert(equipment.CreatedAt == createdAt, "Failed update must preserve Equipment CreatedAt.");
    Assert(equipment.UpdatedAt == updatedAt, "Failed update must preserve Equipment UpdatedAt.");
    Assert(equipment.DomainEvents.SequenceEqual(events), "Failed update must preserve Equipment domain events.");
}

static void AssertLocationUpdateIsAtomic<TException>(Location location, Action update)
    where TException : Exception
{
    var id = location.Id;
    var factoryId = location.FactoryId;
    var parentLocationId = location.ParentLocationId;
    var name = location.Name;
    var code = location.Code;
    var createdAt = location.CreatedAt;
    var updatedAt = location.UpdatedAt;

    AssertThrows<TException>(update);

    Assert(location.Id == id, "Failed update must preserve Location ID.");
    Assert(location.FactoryId == factoryId, "Failed update must preserve Location FactoryId.");
    Assert(location.ParentLocationId == parentLocationId, "Failed update must preserve Location parent.");
    Assert(location.Name == name, "Failed update must preserve Location name.");
    Assert(location.Code == code, "Failed update must preserve Location code.");
    Assert(location.CreatedAt == createdAt, "Failed update must preserve Location CreatedAt.");
    Assert(location.UpdatedAt == updatedAt, "Failed update must preserve Location UpdatedAt.");
}

static void SameLocationUpdatesDoNotRaiseEvents()
{
    var locationId = Guid.NewGuid();
    var device = new Device(Guid.NewGuid(), Guid.NewGuid(), locationId, "VFD", "VFD-001");
    var equipment = new Equipment(Guid.NewGuid(), Guid.NewGuid(), locationId, "Pump", "PMP-001");

    device.Update("Updated VFD", "VFD-002", null, locationId);
    equipment.Update("Updated Pump", "PMP-002", null, locationId);

    Assert(device.DomainEvents.Count == 0, "Updating Device at the same location must not raise an event.");
    Assert(equipment.DomainEvents.Count == 0, "Updating Equipment at the same location must not raise an event.");
}

static void DomainEventCollectionsAreReadOnly()
{
    var device = new Device(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "VFD", "VFD-001");
    var equipment = new Equipment(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "Pump", "PMP-001");
    device.Update("VFD", "VFD-001", null, Guid.NewGuid());
    equipment.Update("Pump", "PMP-001", null, Guid.NewGuid());

    Assert(device.DomainEvents.Single() is DeviceLocationChangedEvent, "Device location event should be readable.");
    Assert(equipment.DomainEvents.Single() is EquipmentLocationChangedEvent, "Equipment location event should be readable.");
    AssertThrows<NotSupportedException>(() => ((IList<IDomainEvent>)device.DomainEvents).Clear());
    AssertThrows<NotSupportedException>(() => ((IList<IDomainEvent>)equipment.DomainEvents).Clear());
    Assert(device.DomainEvents.Count == 1, "External mutation must not clear Device events.");
    Assert(equipment.DomainEvents.Count == 1, "External mutation must not clear Equipment events.");

    device.ClearDomainEvents();
    equipment.ClearDomainEvents();
    Assert(device.DomainEvents.Count == 0, "ClearDomainEvents should clear Device events.");
    Assert(equipment.DomainEvents.Count == 0, "ClearDomainEvents should clear Equipment events.");
}

static void DeviceEquipmentLinkValidation()
{
    var deviceId = Guid.NewGuid();
    var equipmentId = Guid.NewGuid();
    var linkId = Guid.NewGuid();
    var factoryId = Guid.NewGuid();
    var link = new DeviceEquipmentLink(linkId, factoryId, deviceId, equipmentId, "Monitors");

    Assert(link.Id == linkId, "Link ID should be preserved.");
    Assert(link.FactoryId == factoryId, "Link should retain its factory for persistence integrity.");
    link.UpdateRelationshipType("Controls");
    Assert(link.RelationshipType == "Controls", "Relationship type should update.");

    AssertThrows<ArgumentException>(() => link.UpdateRelationshipType(" "));
    var sameIdentifierLink = new DeviceEquipmentLink(factoryId, deviceId, deviceId, "Monitors");
    Assert(sameIdentifierLink.DeviceId == sameIdentifierLink.EquipmentId, "Different entity types may have the same identifier.");
    AssertThrows<ArgumentException>(() => new DeviceEquipmentLink(Guid.NewGuid(), factoryId, Guid.NewGuid(), Guid.Empty, "Monitors"));
    AssertThrows<ArgumentException>(() => new DeviceEquipmentLink(Guid.NewGuid(), Guid.Empty, deviceId, equipmentId, "Monitors"));
}

static T AssertSingle<T>(IReadOnlyCollection<IDomainEvent> events) where T : class, IDomainEvent
{
    var eventItem = events.OfType<T>().SingleOrDefault();
    Assert(eventItem is not null, $"Expected a single {typeof(T).Name} event.");
    return eventItem ?? throw new InvalidOperationException($"Expected a single {typeof(T).Name} event.");
}

static void AssertThrows<TException>(Action action) where TException : Exception
{
    try
    {
        action();
    }
    catch (TException)
    {
        return;
    }

    throw new InvalidOperationException($"Expected {typeof(TException).Name}.");
}

static void Assert(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}
