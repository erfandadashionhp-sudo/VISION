using VISION.Application.Exceptions;
using VISION.Application.Services;
using VISION.Domain.Entities;
using VISION.Domain.Enums;
using VISION.Domain.Events;
using VISION.Domain.ValueObjects;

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
    ("valid moves preserve domain events", ValidMovesRaiseEvents),
    ("catalog creation and duplicate identities", CatalogCreationAndDuplicateIdentities),
    ("duplicate profile parameter association", DuplicateProfileParameterAssociation),
    ("profile lifecycle restricts catalog changes", ProfileLifecycleRestrictsCatalogChanges),
    ("register mapping provenance and firmware safety", RegisterMappingProvenanceAndFirmwareSafety)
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

static async Task CatalogCreationAndDuplicateIdentities()
{
    var fixture = new CatalogFixture();
    var manufacturer = await fixture.Manufacturers.CreateAsync(" ACME ", "Acme Drives");
    var model = await fixture.Models.CreateAsync(manufacturer.Id, " AX-100 ", "AX Series 100");
    var profile = await fixture.Profiles.CreateAsync(model.Id, " 1.0 ");
    var definition = await fixture.Parameters.CreateAsync(
        " output.frequency ",
        "Output frequency",
        ParameterDataType.Decimal,
        "Hz");

    Assert(manufacturer.Code == "ACME" && model.Code == "AX-100", "Identity codes should be trimmed consistently.");
    Assert(profile.Version == "1.0" && definition.Key == "output.frequency",
        "Profile versions and parameter keys should be trimmed consistently.");
    Assert(model.ManufacturerId == manufacturer.Id, "Model should belong to its manufacturer.");
    Assert(profile.DriveModelId == model.Id && profile.Version == "1.0", "Profile should belong to the model and retain its version.");
    Assert(definition.Key == "output.frequency", "Parameter definition should retain its stable key.");

    await AssertThrowsAsync<InvalidBusinessOperationException>(() =>
        fixture.Manufacturers.CreateAsync("ACME", "Duplicate manufacturer"));
    await AssertThrowsAsync<InvalidBusinessOperationException>(() =>
        fixture.Models.CreateAsync(manufacturer.Id, "AX-100", "Duplicate model"));
    await AssertThrowsAsync<InvalidBusinessOperationException>(() =>
        fixture.Profiles.CreateAsync(model.Id, "1.0"));
    await AssertThrowsAsync<InvalidBusinessOperationException>(() =>
        fixture.Parameters.CreateAsync("output.frequency", "Duplicate parameter", ParameterDataType.Decimal));
    await AssertThrowsAsync<EntityNotFoundException>(() =>
        fixture.Models.CreateAsync(Guid.NewGuid(), "UNKNOWN", "Unknown manufacturer"));

    var caseVariant = await fixture.Manufacturers.CreateAsync("acme", "Lowercase Acme");
    var caseVariantModel = await fixture.Models.CreateAsync(manufacturer.Id, "ax-100", "Lowercase AX Series");
    var caseVariantProfile = await fixture.Profiles.CreateAsync(model.Id, "v1.0");
    var caseVariantParameter = await fixture.Parameters.CreateAsync(
        "Output.frequency",
        "Output frequency variant",
        ParameterDataType.Decimal,
        "Hz");
    Assert(
        caseVariant.Code == "acme"
            && caseVariantModel.Code == "ax-100"
            && caseVariantProfile.Version == "v1.0"
            && caseVariantParameter.Key == "Output.frequency",
        "All catalog identities should preserve ordinal, case-sensitive semantics.");
}

static async Task DuplicateProfileParameterAssociation()
{
    var fixture = new CatalogFixture();
    var seeded = await fixture.CreateProfileAndParameterAsync();
    var saveCount = fixture.UnitOfWork.SaveCount;

    await AssertThrowsAsync<InvalidBusinessOperationException>(() =>
        fixture.Associations.AssociateAsync(seeded.Profile.Id, seeded.Definition.Id));

    Assert(fixture.AssociationRepository.Items.Count == 1, "A parameter must not be associated twice with one profile.");
    Assert(fixture.UnitOfWork.SaveCount == saveCount, "Duplicate associations must not be committed.");
}

static async Task ProfileLifecycleRestrictsCatalogChanges()
{
    var fixture = new CatalogFixture();
    var seeded = await fixture.CreateProfileAndParameterAsync();
    var mapping = await fixture.Mappings.CreateAsync(
        seeded.Association.Id,
        new RegisterMappingDefinition(
            RegisterMappingDefinition.ModbusTcpProtocol,
            "40001",
            RegisterRawDataType.Integer,
            functionCode: 3,
            registerCount: 1),
        new FirmwareCompatibility(supportedVersions: ["1.0"]));

    await fixture.Profiles.SubmitForReviewAsync(seeded.Profile.Id);
    var saveCount = fixture.UnitOfWork.SaveCount;
    await AssertThrowsAsync<InvalidOperationException>(() =>
        fixture.Profiles.MarkDocumentedAsync(
            seeded.Profile.Id,
            new DatasheetProvenance("DOC-100", "Rev B", "Page 42")));
    Assert(seeded.Profile.Status == DriveProfileStatus.Review && fixture.UnitOfWork.SaveCount == saveCount,
        "An incomplete profile must not transition or commit.");
    await fixture.Profiles.ReturnToDraftAsync(seeded.Profile.Id);
    await fixture.Mappings.MarkDocumentedAsync(
        mapping.Id,
        new DatasheetProvenance("DOC-100", "Rev B", "Page 42"));
    await fixture.Profiles.SubmitForReviewAsync(seeded.Profile.Id);
    await fixture.Profiles.MarkDocumentedAsync(
        seeded.Profile.Id,
        new DatasheetProvenance("DOC-100", "Rev B", "Page 42"));

    await AssertThrowsAsync<InvalidOperationException>(() =>
        fixture.Mappings.UpdateDefinitionAsync(
            mapping.Id,
            new RegisterMappingDefinition(
                RegisterMappingDefinition.ModbusTcpProtocol,
                "40002",
                RegisterRawDataType.Integer,
                functionCode: 3,
                registerCount: 1),
            new FirmwareCompatibility(supportedVersions: ["1.0"])));

    saveCount = fixture.UnitOfWork.SaveCount;
    await AssertThrowsAsync<InvalidOperationException>(() =>
        fixture.Associations.UpdateModelMetadataAsync(
            seeded.Association.Id,
            1,
            100,
            null,
            "updated"));
    await AssertThrowsAsync<InvalidOperationException>(() =>
        fixture.Mappings.RejectAsync(mapping.Id, "Attempted post-release mutation."));
    await AssertThrowsAsync<InvalidOperationException>(() =>
        fixture.Mappings.CreateAsync(
            seeded.Association.Id,
            new RegisterMappingDefinition(
                RegisterMappingDefinition.ModbusTcpProtocol,
                "40003",
                RegisterRawDataType.Integer,
                functionCode: 3,
                registerCount: 1),
            new FirmwareCompatibility(supportedVersions: ["1.0"])));

    Assert(
        seeded.Profile.Status == DriveProfileStatus.Documented
            && !seeded.Profile.IsEditable
            && mapping.Definition.Address == "40001"
            && mapping.Status == RegisterMappingStatus.Documented
            && seeded.Association.Notes is null
            && fixture.UnitOfWork.SaveCount == saveCount,
        "Public Application services must not mutate released profile content or commit changes.");
}

static async Task RegisterMappingProvenanceAndFirmwareSafety()
{
    var fixture = new CatalogFixture();
    var seeded = await fixture.CreateProfileAndParameterAsync();
    var mapping = await fixture.Mappings.CreateAsync(
        seeded.Association.Id,
        new RegisterMappingDefinition(
            RegisterMappingDefinition.ModbusTcpProtocol,
            "40001",
            RegisterRawDataType.Integer,
            functionCode: 3,
            registerCount: 1,
            isSigned: true,
            scale: 1,
            offset: 0),
        new FirmwareCompatibility(
            supportedVersions: ["1.2.0"],
            manufacturerNote: "See supported firmware list."));

    Assert(!mapping.FirmwareCompatibility.IsCompatibleWith(null), "Unknown firmware must not be compatible.");
    Assert(mapping.Status == RegisterMappingStatus.Draft, "New mappings should remain drafts.");

    var provenance = new DatasheetProvenance("DOC-100", "Rev B", "Page 42", "AX Series Manual", "Acme Drives");
    await fixture.Mappings.MarkDocumentedAsync(mapping.Id, provenance);
    Assert(mapping.DatasheetProvenance == provenance, "Mapping should preserve the source document reference.");
    Assert(mapping.FirmwareCompatibility.IsCompatibleWith("1.2.0"), "Documented mapping should match an explicitly supported firmware.");
    Assert(!mapping.FirmwareCompatibility.IsCompatibleWith("1.2.1"), "Unlisted firmware must not be compatible.");
    Assert(!seeded.Profile.IsMappingEligibleForAcquisition(mapping.Id, "1.2.0"),
        "Mappings in a draft profile must not be acquisition-eligible.");

    var saveCount = fixture.UnitOfWork.SaveCount;
    await AssertThrowsAsync<InvalidOperationException>(() =>
        fixture.Mappings.MarkHardwareVerifiedAsync(
            mapping.Id,
            new HardwareValidationEvidence(Guid.NewGuid(), "1.2.0", "Ethernet", DateTimeOffset.UtcNow)));
    Assert(fixture.UnitOfWork.SaveCount == saveCount && mapping.Status == RegisterMappingStatus.Documented,
        "Hardware evidence for another DriveModel must not be committed.");

    var evidence = new HardwareValidationEvidence(
        seeded.Profile.DriveModelId,
        "1.2.0",
        "Ethernet",
        DateTimeOffset.UtcNow,
        "TEST-RUN-1");
    await fixture.Mappings.MarkHardwareVerifiedAsync(mapping.Id, evidence);
    Assert(mapping.Status == RegisterMappingStatus.HardwareVerified, "Matching model and firmware evidence should verify the mapping.");

    await fixture.Profiles.SubmitForReviewAsync(seeded.Profile.Id);
    await fixture.Profiles.MarkDocumentedAsync(seeded.Profile.Id, provenance);
    Assert(seeded.Profile.IsMappingEligibleForAcquisition(mapping.Id, "1.2.0"),
        "A released mapping with explicitly compatible firmware should be eligible.");
    Assert(!seeded.Profile.IsMappingEligibleForAcquisition(mapping.Id, null),
        "Unknown firmware must not be acquisition-eligible.");
    var invalidProfileEvidence = new HardwareValidationEvidence(
        Guid.NewGuid(),
        "1.2.0",
        "Ethernet",
        DateTimeOffset.UtcNow);
    saveCount = fixture.UnitOfWork.SaveCount;
    await AssertThrowsAsync<InvalidOperationException>(() =>
        fixture.Profiles.MarkHardwareValidatedAsync(seeded.Profile.Id, invalidProfileEvidence));
    Assert(fixture.UnitOfWork.SaveCount == saveCount
        && seeded.Profile.Status == DriveProfileStatus.Documented,
        "Profile hardware validation must reject evidence for another model.");

    await fixture.Profiles.MarkHardwareValidatedAsync(seeded.Profile.Id, evidence);
    Assert(seeded.Profile.Status == DriveProfileStatus.HardwareValidated, "Complete matching evidence should validate the profile.");
    Assert(mapping.HardwareValidationEvidence == evidence, "Mapping should preserve hardware validation evidence.");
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

sealed class CatalogFixture
{
    public FakeManufacturerRepository ManufacturerRepository { get; } = new();
    public FakeDriveModelRepository ModelRepository { get; } = new();
    public FakeDriveProfileRepository ProfileRepository { get; } = new();
    public FakeParameterDefinitionRepository DefinitionRepository { get; } = new();
    public FakeDriveProfileParameterRepository AssociationRepository { get; } = new();
    public FakeRegisterMappingRepository MappingRepository { get; } = new();
    public FakeUnitOfWork UnitOfWork { get; } = new();

    public ManufacturerService Manufacturers => new(ManufacturerRepository, UnitOfWork);
    public DriveModelService Models => new(ManufacturerRepository, ModelRepository, UnitOfWork);
    public DriveProfileService Profiles => new(ModelRepository, ProfileRepository, UnitOfWork);
    public ParameterCatalogService Parameters => new(DefinitionRepository, UnitOfWork);
    public DriveProfileParameterService Associations =>
        new(ProfileRepository, DefinitionRepository, AssociationRepository, UnitOfWork);
    public RegisterMappingService Mappings =>
        new(AssociationRepository, ProfileRepository, MappingRepository, UnitOfWork);

    public async Task<(DriveProfile Profile, ParameterDefinition Definition, DriveProfileParameter Association)>
        CreateProfileAndParameterAsync()
    {
        var manufacturer = await Manufacturers.CreateAsync("ACME", "Acme Drives");
        var model = await Models.CreateAsync(manufacturer.Id, "AX-100", "AX Series 100");
        var profile = await Profiles.CreateAsync(model.Id, "1.0");
        var definition = await Parameters.CreateAsync(
            "output.frequency",
            "Output frequency",
            ParameterDataType.Decimal,
            "Hz");
        var association = await Associations.AssociateAsync(profile.Id, definition.Id);
        return (profile, definition, association);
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

sealed class FakeManufacturerRepository : VISION.Application.Abstractions.Persistence.IManufacturerRepository
{
    public Dictionary<Guid, Manufacturer> Items { get; } = new();

    public Task AddAsync(Manufacturer manufacturer, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Items.Add(manufacturer.Id, manufacturer);
        return Task.CompletedTask;
    }

    public Task<Manufacturer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Items.TryGetValue(id, out var manufacturer);
        return Task.FromResult(manufacturer);
    }

    public Task<bool> ExistsByCodeAsync(
        string code,
        Guid? excludingId = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(Items.Values.Any(item => item.Id != excludingId && item.Code == code));
    }
}

sealed class FakeDriveModelRepository : VISION.Application.Abstractions.Persistence.IDriveModelRepository
{
    public Dictionary<Guid, DriveModel> Items { get; } = new();

    public Task AddAsync(DriveModel driveModel, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Items.Add(driveModel.Id, driveModel);
        return Task.CompletedTask;
    }

    public Task<DriveModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Items.TryGetValue(id, out var model);
        return Task.FromResult(model);
    }

    public Task<bool> ExistsByManufacturerAndCodeAsync(
        Guid manufacturerId,
        string code,
        Guid? excludingId = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(Items.Values.Any(
            item => item.Id != excludingId && item.ManufacturerId == manufacturerId && item.Code == code));
    }
}

sealed class FakeDriveProfileRepository : VISION.Application.Abstractions.Persistence.IDriveProfileRepository
{
    public Dictionary<Guid, DriveProfile> Items { get; } = new();

    public Task AddAsync(DriveProfile profile, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Items.Add(profile.Id, profile);
        return Task.CompletedTask;
    }

    public Task<DriveProfile?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Items.TryGetValue(id, out var profile);
        return Task.FromResult(profile);
    }

    public Task<bool> ExistsByModelAndVersionAsync(
        Guid driveModelId,
        string version,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(Items.Values.Any(
            profile => profile.DriveModelId == driveModelId && profile.Version == version));
    }
}

sealed class FakeParameterDefinitionRepository : VISION.Application.Abstractions.Persistence.IParameterDefinitionRepository
{
    public Dictionary<Guid, ParameterDefinition> Items { get; } = new();

    public Task AddAsync(ParameterDefinition definition, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Items.Add(definition.Id, definition);
        return Task.CompletedTask;
    }

    public Task<ParameterDefinition?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Items.TryGetValue(id, out var definition);
        return Task.FromResult(definition);
    }

    public Task<bool> ExistsByKeyAsync(string key, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(Items.Values.Any(definition => definition.Key == key));
    }
}

sealed class FakeDriveProfileParameterRepository : VISION.Application.Abstractions.Persistence.IDriveProfileParameterRepository
{
    public Dictionary<Guid, DriveProfileParameter> Items { get; } = new();

    public Task AddAsync(DriveProfileParameter association, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Items.Add(association.Id, association);
        return Task.CompletedTask;
    }

    public Task<DriveProfileParameter?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Items.TryGetValue(id, out var association);
        return Task.FromResult(association);
    }

    public Task<bool> ExistsAsync(
        Guid driveProfileId,
        Guid parameterDefinitionId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(Items.Values.Any(
            association => association.DriveProfileId == driveProfileId
                && association.ParameterDefinitionId == parameterDefinitionId));
    }

    public Task<IReadOnlyList<DriveProfileParameter>> GetByProfileIdAsync(
        Guid driveProfileId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<DriveProfileParameter>>(
            Items.Values.Where(association => association.DriveProfileId == driveProfileId).ToArray());
    }
}

sealed class FakeRegisterMappingRepository : VISION.Application.Abstractions.Persistence.IRegisterMappingRepository
{
    public Dictionary<Guid, RegisterMapping> Items { get; } = new();

    public Task AddAsync(RegisterMapping mapping, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Items.Add(mapping.Id, mapping);
        return Task.CompletedTask;
    }

    public Task<RegisterMapping?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Items.TryGetValue(id, out var mapping);
        return Task.FromResult(mapping);
    }

    public Task<IReadOnlyList<RegisterMapping>> GetByProfileParameterIdAsync(
        Guid driveProfileParameterId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<RegisterMapping>>(
            Items.Values.Where(mapping => mapping.DriveProfileParameterId == driveProfileParameterId).ToArray());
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
