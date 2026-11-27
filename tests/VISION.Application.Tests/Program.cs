using VISION.Application.Exceptions;
using VISION.Application.Services;
using VISION.Domain.Entities;
using VISION.Domain.Events;

var tests = new (string Name, Func<Task> Run)[]
{
    ("customer creation and factory ownership isolation", CustomerCreationAndFactoryOwnershipIsolation),
    ("factory and location creation and retrieval", FactoryAndLocationCreation),
    ("location reference validation", LocationReferenceValidation),
    ("device and equipment creation validation", DeviceAndEquipmentCreationValidation),
    ("device and equipment updates", DeviceAndEquipmentUpdates),
    ("relationship creation retrieval and duplicate prevention", RelationshipCreationAndDuplicates),
    ("relationship factory consistency", RelationshipFactoryConsistency),
    ("same identifier across entity types is allowed", SameIdentifierAcrossEntityTypesIsAllowed),
    ("invalid moves preserve domain state", InvalidMovesPreserveState),
    ("valid moves preserve domain events", ValidMovesRaiseEvents)
};

var failures = 0;

foreach (var test in tests)
{
    try
    {
        await test.Run();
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

static async Task FactoryAndLocationCreation()
{
    var fixture = new Fixture();
    var factory = await fixture.CreateFactoryAsync("Plant", "PLANT-1");
    var root = await fixture.Locations.CreateAsync(factory.Id, null, "Building", "BLDG");
    var child = await fixture.Locations.CreateAsync(factory.Id, root.Id, "Line 1", "LINE-1");

    Assert((await fixture.Factories.GetByIdAsync(factory.Id)).Id == factory.Id, "Factory retrieval should return the created factory.");
    Assert((await fixture.Locations.GetByIdAsync(child.Id)).ParentLocationId == root.Id, "Nested location should retain its parent.");
    Assert(fixture.UnitOfWork.SaveCount == 3, "Each successful create should commit once.");
}

static async Task CustomerCreationAndFactoryOwnershipIsolation()
{
    var fixture = new Fixture();
    var factoryA = await fixture.CreateFactoryAsync("Plant A", "SHARED");
    var customerB = await fixture.Customers.CreateAsync("Customer B", "CUSTOMER-B");
    var factoryB = await fixture.Factories.CreateAsync(customerB.Id, "Plant B", "SHARED");

    Assert((await fixture.Customers.GetByIdAsync(customerB.Id)).Id == customerB.Id, "Created customer should be retrievable.");
    Assert(factoryA.CustomerId == fixture.CustomerId, "The default factory should retain its customer owner.");
    Assert(factoryB.CustomerId == customerB.Id, "The second factory should retain its customer owner.");
    Assert((await fixture.Factories.GetByCustomerIdAsync(fixture.CustomerId)).Select(factory => factory.Id).SequenceEqual([factoryA.Id]),
        "Customer-scoped factory retrieval must not expose another customer's factory.");
    Assert((await fixture.Factories.GetByCustomerIdAsync(customerB.Id)).Select(factory => factory.Id).SequenceEqual([factoryB.Id]),
        "Customer-scoped factory retrieval should return its own factory.");

    var saveCount = fixture.UnitOfWork.SaveCount;
    await AssertThrowsAsync<EntityNotFoundException>(() =>
        fixture.Factories.CreateAsync(Guid.NewGuid(), "Orphan factory", "ORPHAN"));
    Assert(fixture.FactoriesRepository.Items.Count == 2, "Factories cannot be created without an existing customer.");
    Assert(fixture.UnitOfWork.SaveCount == saveCount, "Invalid customer ownership must not commit.");
}

static async Task LocationReferenceValidation()
{
    var fixture = new Fixture();
    var factoryA = await fixture.CreateFactoryAsync("Plant A", "A");
    var factoryB = await fixture.CreateFactoryAsync("Plant B", "B");
    var parent = await fixture.Locations.CreateAsync(factoryA.Id, null, "Building", "BLDG");
    var saveCount = fixture.UnitOfWork.SaveCount;

    await AssertThrowsAsync<EntityNotFoundException>(() =>
        fixture.Locations.CreateAsync(Guid.NewGuid(), null, "Orphan", "ORPHAN"));
    await AssertThrowsAsync<EntityNotFoundException>(() =>
        fixture.Locations.CreateAsync(factoryA.Id, Guid.NewGuid(), "Missing parent", "MISSING"));
    await AssertThrowsAsync<InvalidReferenceException>(() =>
        fixture.Locations.CreateAsync(factoryB.Id, parent.Id, "Wrong factory", "WRONG"));

    Assert(fixture.LocationsRepository.Items.Count == 1, "Invalid location operations must not add locations.");
    Assert(fixture.UnitOfWork.SaveCount == saveCount, "Invalid location operations must not commit.");
}

static async Task DeviceAndEquipmentCreationValidation()
{
    var fixture = new Fixture();
    var factoryA = await fixture.CreateFactoryAsync("Plant A", "A");
    var factoryB = await fixture.CreateFactoryAsync("Plant B", "B");
    var locationA = await fixture.Locations.CreateAsync(factoryA.Id, null, "Area A", "AREA-A");
    var locationB = await fixture.Locations.CreateAsync(factoryB.Id, null, "Area B", "AREA-B");

    var device = await fixture.Devices.CreateAsync(factoryA.Id, locationA.Id, "Drive", "DRV-1");
    var equipment = await fixture.Equipment.CreateAsync(factoryA.Id, locationA.Id, "Pump", "PMP-1");
    Assert((await fixture.Devices.GetByIdAsync(device.Id)).Id == device.Id, "Device retrieval should work.");
    Assert((await fixture.Equipment.GetByIdAsync(equipment.Id)).Id == equipment.Id, "Equipment retrieval should work.");

    await AssertThrowsAsync<EntityNotFoundException>(() =>
        fixture.Devices.CreateAsync(Guid.NewGuid(), locationA.Id, "Missing factory device", "DRV-X"));
    await AssertThrowsAsync<EntityNotFoundException>(() =>
        fixture.Equipment.CreateAsync(factoryA.Id, Guid.NewGuid(), "Missing location equipment", "PMP-X"));
    await AssertThrowsAsync<InvalidReferenceException>(() =>
        fixture.Devices.CreateAsync(factoryA.Id, locationB.Id, "Mismatched device", "DRV-2"));
    await AssertThrowsAsync<InvalidReferenceException>(() =>
        fixture.Equipment.CreateAsync(factoryA.Id, locationB.Id, "Mismatched equipment", "PMP-2"));

    Assert(fixture.DevicesRepository.Items.Count == 1, "Invalid device operations must not add devices.");
    Assert(fixture.EquipmentRepository.Items.Count == 1, "Invalid equipment operations must not add equipment.");
}

static async Task DeviceAndEquipmentUpdates()
{
    var fixture = new Fixture();
    var factory = await fixture.CreateFactoryAsync("Plant", "P");
    var location = await fixture.Locations.CreateAsync(factory.Id, null, "Area", "AREA");
    var device = await fixture.Devices.CreateAsync(factory.Id, location.Id, "Drive", "DRV-1");
    var equipment = await fixture.Equipment.CreateAsync(factory.Id, location.Id, "Pump", "PMP-1");

    await fixture.Devices.UpdateAsync(device.Id, "Updated Drive", "DRV-2", "VFD", location.Id);
    await fixture.Equipment.UpdateAsync(equipment.Id, "Updated Pump", "PMP-2", "Main pump", location.Id);

    Assert(device.Name == "Updated Drive" && device.Identifier == "DRV-2", "Device information should update.");
    Assert(equipment.Name == "Updated Pump" && equipment.Tag == "PMP-2", "Equipment information should update.");
}

static async Task RelationshipCreationAndDuplicates()
{
    var fixture = new Fixture();
    var factory = await fixture.CreateFactoryAsync("Plant", "P");
    var location = await fixture.Locations.CreateAsync(factory.Id, null, "Area", "AREA");
    var device = await fixture.Devices.CreateAsync(factory.Id, location.Id, "Drive", "DRV-1");
    var equipment = await fixture.Equipment.CreateAsync(factory.Id, location.Id, "Pump", "PMP-1");

    var link = await fixture.Links.ConnectAsync(device.Id, equipment.Id, "Monitors");
    Assert(link.DeviceId == device.Id && link.EquipmentId == equipment.Id, "Link should connect the requested entities.");
    Assert((await fixture.Links.GetByDeviceIdAsync(device.Id)).Single().Id == link.Id, "Link should be retrievable by device.");
    Assert((await fixture.Links.GetByEquipmentIdAsync(equipment.Id)).Single().Id == link.Id, "Link should be retrievable by equipment.");

    var saveCount = fixture.UnitOfWork.SaveCount;
    await AssertThrowsAsync<DuplicateRelationshipException>(() =>
        fixture.Links.ConnectAsync(device.Id, equipment.Id, "Monitors"));
    Assert(fixture.LinksRepository.Items.Count == 1, "Duplicate relationship must not be added.");
    Assert(fixture.UnitOfWork.SaveCount == saveCount, "Duplicate relationship must not commit.");
}

static async Task RelationshipFactoryConsistency()
{
    var fixture = new Fixture();
    var factoryA = await fixture.CreateFactoryAsync("Plant A", "A");
    var factoryB = await fixture.CreateFactoryAsync("Plant B", "B");
    var locationA = await fixture.Locations.CreateAsync(factoryA.Id, null, "Area A", "AREA-A");
    var locationB = await fixture.Locations.CreateAsync(factoryB.Id, null, "Area B", "AREA-B");
    var deviceA = await fixture.Devices.CreateAsync(factoryA.Id, locationA.Id, "Drive A", "DRV-A");
    var equipmentB = await fixture.Equipment.CreateAsync(factoryB.Id, locationB.Id, "Pump B", "PMP-B");

    var saveCount = fixture.UnitOfWork.SaveCount;
    await AssertThrowsAsync<InvalidReferenceException>(() =>
        fixture.Links.ConnectAsync(deviceA.Id, equipmentB.Id, "Monitors"));
    await AssertThrowsAsync<EntityNotFoundException>(() =>
        fixture.Links.ConnectAsync(Guid.NewGuid(), equipmentB.Id, "Monitors"));

    Assert(fixture.LinksRepository.Items.Count == 0, "Invalid relationships must not be staged.");
    Assert(fixture.UnitOfWork.SaveCount == saveCount, "Invalid relationships must not commit.");
}

static async Task SameIdentifierAcrossEntityTypesIsAllowed()
{
    var fixture = new Fixture();
    var sharedId = Guid.NewGuid();
    var factoryId = Guid.NewGuid();
    fixture.DevicesRepository.Items.Add(
        sharedId,
        new Device(sharedId, factoryId, Guid.NewGuid(), "Drive", "DRV-1"));
    fixture.EquipmentRepository.Items.Add(
        sharedId,
        new Equipment(sharedId, factoryId, Guid.NewGuid(), "Pump", "PMP-1"));

    var link = await fixture.Links.ConnectAsync(sharedId, sharedId, "Drives");

    Assert(link.DeviceId == sharedId && link.EquipmentId == sharedId, "A link should allow equal IDs across distinct entity types.");
    Assert(fixture.LinksRepository.Items.Single().Id == link.Id, "The valid relationship should be added.");
    Assert(fixture.UnitOfWork.SaveCount == 1, "The valid relationship should be committed.");
}

static async Task InvalidMovesPreserveState()
{
    var fixture = new Fixture();
    var factoryA = await fixture.CreateFactoryAsync("Plant A", "A");
    var factoryB = await fixture.CreateFactoryAsync("Plant B", "B");
    var locationA = await fixture.Locations.CreateAsync(factoryA.Id, null, "Area A", "AREA-A");
    var locationB = await fixture.Locations.CreateAsync(factoryB.Id, null, "Area B", "AREA-B");
    var device = await fixture.Devices.CreateAsync(factoryA.Id, locationA.Id, "Drive", "DRV-1");
    var equipment = await fixture.Equipment.CreateAsync(factoryA.Id, locationA.Id, "Pump", "PMP-1");
    var deviceUpdatedAt = device.UpdatedAt;
    var equipmentUpdatedAt = equipment.UpdatedAt;
    var saveCount = fixture.UnitOfWork.SaveCount;

    await AssertThrowsAsync<InvalidReferenceException>(() => fixture.Devices.MoveToLocationAsync(device.Id, locationB.Id));
    await AssertThrowsAsync<InvalidReferenceException>(() => fixture.Equipment.MoveToLocationAsync(equipment.Id, locationB.Id));
    await AssertThrowsAsync<EntityNotFoundException>(() => fixture.Devices.MoveToLocationAsync(device.Id, Guid.NewGuid()));
    await AssertThrowsAsync<EntityNotFoundException>(() => fixture.Equipment.MoveToLocationAsync(equipment.Id, Guid.NewGuid()));

    Assert(device.LocationId == locationA.Id && device.UpdatedAt == deviceUpdatedAt, "Failed device moves must preserve state.");
    Assert(equipment.LocationId == locationA.Id && equipment.UpdatedAt == equipmentUpdatedAt, "Failed equipment moves must preserve state.");
    Assert(device.DomainEvents.Count == 0 && equipment.DomainEvents.Count == 0, "Failed moves must not raise events.");
    Assert(fixture.UnitOfWork.SaveCount == saveCount, "Failed moves must not commit.");
}

static async Task ValidMovesRaiseEvents()
{
    var fixture = new Fixture();
    var factory = await fixture.CreateFactoryAsync("Plant", "P");
    var originalLocation = await fixture.Locations.CreateAsync(factory.Id, null, "Area A", "AREA-A");
    var destination = await fixture.Locations.CreateAsync(factory.Id, null, "Area B", "AREA-B");
    var device = await fixture.Devices.CreateAsync(factory.Id, originalLocation.Id, "Drive", "DRV-1");
    var equipment = await fixture.Equipment.CreateAsync(factory.Id, originalLocation.Id, "Pump", "PMP-1");
    var deviceId = device.Id;
    var equipmentId = equipment.Id;

    await fixture.Devices.MoveToLocationAsync(device.Id, destination.Id);
    await fixture.Equipment.MoveToLocationAsync(equipment.Id, destination.Id);

    var deviceEvent = (DeviceLocationChangedEvent)device.DomainEvents.Single();
    var equipmentEvent = (EquipmentLocationChangedEvent)equipment.DomainEvents.Single();
    Assert(device.LocationId == destination.Id && deviceEvent.DeviceId == deviceId, "Device move should preserve identity and raise its event.");
    Assert(deviceEvent.PreviousLocationId == originalLocation.Id && deviceEvent.NewLocationId == destination.Id, "Device event should describe the location change.");
    Assert(equipment.LocationId == destination.Id && equipmentEvent.EquipmentId == equipmentId, "Equipment move should preserve identity and raise its event.");
    Assert(equipmentEvent.PreviousLocationId == originalLocation.Id && equipmentEvent.NewLocationId == destination.Id, "Equipment event should describe the location change.");
}

static async Task AssertThrowsAsync<TException>(Func<Task> action) where TException : Exception
{
    try
    {
        await action();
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

sealed class Fixture
{
    public Guid CustomerId { get; } = Guid.NewGuid();
    public FakeCustomerRepository CustomersRepository { get; } = new();
    public FakeFactoryRepository FactoriesRepository { get; } = new();
    public FakeLocationRepository LocationsRepository { get; } = new();
    public FakeEquipmentRepository EquipmentRepository { get; } = new();
    public FakeDeviceRepository DevicesRepository { get; } = new();
    public FakeDeviceEquipmentLinkRepository LinksRepository { get; } = new();
    public FakeUnitOfWork UnitOfWork { get; } = new();

    public Fixture()
    {
        CustomersRepository.Items.Add(CustomerId, new Customer(CustomerId, "Default Customer", "DEFAULT"));
    }

    public CustomerService Customers => new(CustomersRepository, UnitOfWork);
    public FactoryService Factories => new(CustomersRepository, FactoriesRepository, UnitOfWork);
    public LocationService Locations => new(FactoriesRepository, LocationsRepository, UnitOfWork);
    public EquipmentService Equipment => new(FactoriesRepository, LocationsRepository, EquipmentRepository, UnitOfWork);
    public DeviceService Devices => new(FactoriesRepository, LocationsRepository, DevicesRepository, UnitOfWork);
    public DeviceEquipmentLinkService Links => new(DevicesRepository, EquipmentRepository, LinksRepository, UnitOfWork);

    public Task<Factory> CreateFactoryAsync(string name, string code)
    {
        return Factories.CreateAsync(CustomerId, name, code);
    }
}

sealed class FakeCustomerRepository : VISION.Application.Abstractions.Persistence.ICustomerRepository
{
    public Dictionary<Guid, Customer> Items { get; } = new();

    public Task AddAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Items.Add(customer.Id, customer);
        return Task.CompletedTask;
    }

    public Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Items.TryGetValue(id, out var customer);
        return Task.FromResult(customer);
    }
}

sealed class FakeUnitOfWork : VISION.Application.Abstractions.Persistence.IUnitOfWork
{
    public int SaveCount { get; private set; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        SaveCount++;
        return Task.FromResult(1);
    }
}

sealed class FakeFactoryRepository : VISION.Application.Abstractions.Persistence.IFactoryRepository
{
    public Dictionary<Guid, Factory> Items { get; } = new();

    public Task AddAsync(Factory factory, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Items.Add(factory.Id, factory);
        return Task.CompletedTask;
    }

    public Task<Factory?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Items.TryGetValue(id, out var factory);
        return Task.FromResult(factory);
    }

    public Task<IReadOnlyList<Factory>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<Factory>>(
            Items.Values.Where(factory => factory.CustomerId == customerId).ToArray());
    }
}

sealed class FakeLocationRepository : VISION.Application.Abstractions.Persistence.ILocationRepository
{
    public Dictionary<Guid, Location> Items { get; } = new();

    public Task AddAsync(Location location, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Items.Add(location.Id, location);
        return Task.CompletedTask;
    }

    public Task<Location?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Items.TryGetValue(id, out var location);
        return Task.FromResult(location);
    }
}

sealed class FakeEquipmentRepository : VISION.Application.Abstractions.Persistence.IEquipmentRepository
{
    public Dictionary<Guid, Equipment> Items { get; } = new();

    public Task AddAsync(Equipment equipment, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Items.Add(equipment.Id, equipment);
        return Task.CompletedTask;
    }

    public Task<Equipment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Items.TryGetValue(id, out var equipment);
        return Task.FromResult(equipment);
    }
}

sealed class FakeDeviceRepository : VISION.Application.Abstractions.Persistence.IDeviceRepository
{
    public Dictionary<Guid, Device> Items { get; } = new();

    public Task AddAsync(Device device, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Items.Add(device.Id, device);
        return Task.CompletedTask;
    }

    public Task<Device?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Items.TryGetValue(id, out var device);
        return Task.FromResult(device);
    }
}

sealed class FakeDeviceEquipmentLinkRepository : VISION.Application.Abstractions.Persistence.IDeviceEquipmentLinkRepository
{
    public List<DeviceEquipmentLink> Items { get; } = new();

    public Task AddAsync(DeviceEquipmentLink link, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Items.Add(link);
        return Task.CompletedTask;
    }

    public Task<bool> ExistsAsync(Guid deviceId, Guid equipmentId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(Items.Any(link => link.DeviceId == deviceId && link.EquipmentId == equipmentId));
    }

    public Task<IReadOnlyList<DeviceEquipmentLink>> GetByDeviceIdAsync(Guid deviceId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<DeviceEquipmentLink>>(Items.Where(link => link.DeviceId == deviceId).ToArray());
    }

    public Task<IReadOnlyList<DeviceEquipmentLink>> GetByEquipmentIdAsync(Guid equipmentId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<DeviceEquipmentLink>>(Items.Where(link => link.EquipmentId == equipmentId).ToArray());
    }
}
