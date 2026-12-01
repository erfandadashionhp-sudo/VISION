using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Testcontainers.PostgreSql;
using VISION.Application.Abstractions.Persistence;
using VISION.Application.Exceptions;
using VISION.Application.Services;
using VISION.Domain.Entities;
using VISION.Domain.Enums;
using VISION.Domain.ValueObjects;
using VISION.Infrastructure;
using VISION.Infrastructure.Persistence;

var postgres = new PostgreSqlBuilder("postgres:17-alpine")
    .WithDatabase("vision_integration")
    .WithUsername("vision_test")
    .WithPassword("vision_test")
    .Build();

try
{
    await postgres.StartAsync();

    var services = new ServiceCollection()
        .AddVisionInfrastructure(postgres.GetConnectionString())
        .BuildServiceProvider();

    try
    {
        await using (var scope = services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VisionDbContext>();
            await db.Database.MigrateAsync();
        }

        var tests = new (string Name, Func<IServiceProvider, Task> Run)[]
        {
            ("customer persistence and factory ownership", CustomerAndFactoryPersistence),
            ("location hierarchy and device-equipment persistence", HierarchyAndRelationships),
            ("entity updates and retrieval", UpdatesAndRetrieval),
            ("unique constraints", UniqueConstraints),
            ("foreign-key restrictions and cross-factory integrity", ForeignKeyIntegrity),
            ("transaction rollback", TransactionRollback),
            ("cross-customer relationship isolation", CrossCustomerIsolation),
            ("drive catalog persistence and JSONB round-trip", DriveCatalogPersistenceAndJsonbRoundTrip),
            ("catalog repositories persistence and identity queries", CatalogRepositoriesPersistenceAndIdentityQueries),
            ("drive profile aggregate repositories persistence and queries", DriveProfileAggregateRepositoriesPersistenceAndQueries)
        };

        var failures = 0;
        foreach (var test in tests)
        {
            try
            {
                await test.Run(services);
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
            Console.WriteLine($"{failures} integration test(s) failed.");
            return 1;
        }

        Console.WriteLine($"{tests.Length} integration test(s) passed.");
        return 0;
    }
    finally
    {
        await services.DisposeAsync();
    }
}
catch (Exception exception)
{
    Console.Error.WriteLine("PostgreSQL integration tests could not start.");
    Console.Error.WriteLine(exception);
    return 1;
}
finally
{
    await postgres.DisposeAsync();
}

static async Task CustomerAndFactoryPersistence(IServiceProvider services)
{
    Guid customerId;
    Guid factoryId;
    await using (var scope = services.CreateAsyncScope())
    {
        var provider = scope.ServiceProvider;
        var customer = await provider.GetRequiredService<CustomerService>()
            .CreateAsync($"Customer {Guid.NewGuid():N}", $"C-{Guid.NewGuid():N}");
        var factory = await provider.GetRequiredService<FactoryService>()
            .CreateAsync(customer.Id, "Main Plant", "MAIN");
        customerId = customer.Id;
        factoryId = factory.Id;
    }

    await using var verifyScope = services.CreateAsyncScope();
    var scopedFactories = await verifyScope.ServiceProvider.GetRequiredService<FactoryService>()
        .GetByCustomerIdAsync(customerId);
    var persistedCustomer = await verifyScope.ServiceProvider.GetRequiredService<CustomerService>()
        .GetByIdAsync(customerId);

    Assert(persistedCustomer.Id == customerId, "Customer should persist.");
    Assert(scopedFactories.Single().Id == factoryId, "Factory should persist with its customer owner.");
}

static async Task HierarchyAndRelationships(IServiceProvider services)
{
    await using var scope = services.CreateAsyncScope();
    var provider = scope.ServiceProvider;
    var customer = await provider.GetRequiredService<CustomerService>()
        .CreateAsync($"Customer {Guid.NewGuid():N}", $"C-{Guid.NewGuid():N}");
    var factory = await provider.GetRequiredService<FactoryService>()
        .CreateAsync(customer.Id, "Plant", $"F-{Guid.NewGuid():N}");
    var locations = provider.GetRequiredService<LocationService>();
    var root = await locations.CreateAsync(factory.Id, null, "Building", "BLDG");
    var child = await locations.CreateAsync(factory.Id, root.Id, "Line 1", "LINE-1");
    var equipment = await provider.GetRequiredService<EquipmentService>()
        .CreateAsync(factory.Id, child.Id, "Pump", $"PMP-{Guid.NewGuid():N}");
    var device = await provider.GetRequiredService<DeviceService>()
        .CreateAsync(factory.Id, child.Id, "Drive", $"VFD-{Guid.NewGuid():N}");
    var link = await provider.GetRequiredService<DeviceEquipmentLinkService>()
        .ConnectAsync(device.Id, equipment.Id, "Drives");

    Assert(child.ParentLocationId == root.Id, "Location hierarchy should persist.");
    Assert(link.FactoryId == factory.Id, "Relationship should retain the owning factory.");
    Assert((await provider.GetRequiredService<IDeviceEquipmentLinkRepository>()
        .GetByDeviceIdAsync(device.Id)).Single().Id == link.Id, "Relationship should be retrievable.");

    var db = provider.GetRequiredService<VisionDbContext>();
    db.DeviceEquipmentLinks.Add(new DeviceEquipmentLink(factory.Id, device.Id, equipment.Id, "Duplicate"));
    await AssertThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
}

static async Task UpdatesAndRetrieval(IServiceProvider services)
{
    Guid customerId;
    Guid factoryId;
    Guid deviceId;
    Guid equipmentId;
    Guid locationId;
    await using (var scope = services.CreateAsyncScope())
    {
        var provider = scope.ServiceProvider;
        var customer = await provider.GetRequiredService<CustomerService>()
            .CreateAsync($"Customer {Guid.NewGuid():N}", $"C-{Guid.NewGuid():N}");
        customerId = customer.Id;
        customer.Update("Renamed customer", $"C-{Guid.NewGuid():N}");
        await provider.GetRequiredService<IUnitOfWork>().SaveChangesAsync();

        var factory = await provider.GetRequiredService<FactoryService>()
            .CreateAsync(customer.Id, "Plant", $"F-{Guid.NewGuid():N}");
        factoryId = factory.Id;
        locationId = (await provider.GetRequiredService<LocationService>()
            .CreateAsync(factory.Id, null, "Area", "AREA")).Id;
        deviceId = (await provider.GetRequiredService<DeviceService>()
            .CreateAsync(factory.Id, locationId, "Drive", $"VFD-{Guid.NewGuid():N}")).Id;
        equipmentId = (await provider.GetRequiredService<EquipmentService>()
            .CreateAsync(factory.Id, locationId, "Pump", $"PMP-{Guid.NewGuid():N}")).Id;

        await provider.GetRequiredService<DeviceService>()
            .UpdateAsync(deviceId, "Updated Drive", "VFD-UPDATED", "Updated", locationId);
        await provider.GetRequiredService<EquipmentService>()
            .UpdateAsync(equipmentId, "Updated Pump", "PMP-UPDATED", "Updated", locationId);
    }

    await using var verifyScope = services.CreateAsyncScope();
    var db = verifyScope.ServiceProvider.GetRequiredService<VisionDbContext>();
    var persistedDevice = await db.Devices.SingleAsync(item => item.Id == deviceId);
    var persistedEquipment = await db.Equipment.SingleAsync(item => item.Id == equipmentId);
    var persistedFactory = await db.Factories.SingleAsync(item => item.Id == factoryId);
    var persistedCustomer = await db.Customers.SingleAsync(item => item.Id == customerId);

    Assert(persistedDevice.Name == "Updated Drive" && persistedDevice.LocationId == locationId, "Device updates should persist.");
    Assert(persistedEquipment.Name == "Updated Pump" && persistedEquipment.LocationId == locationId, "Equipment updates should persist.");
    Assert(persistedFactory.CustomerId == persistedCustomer.Id && persistedCustomer.Name == "Renamed customer", "Customer ownership and updates should persist.");
}

static async Task UniqueConstraints(IServiceProvider services)
{
    var code = $"UNIQUE-{Guid.NewGuid():N}";
    Guid customerId;
    await using (var scope = services.CreateAsyncScope())
    {
        var customerService = scope.ServiceProvider.GetRequiredService<CustomerService>();
        customerId = (await customerService.CreateAsync("Unique customer", code)).Id;
        await AssertThrowsAsync<DbUpdateException>(() => customerService.CreateAsync("Duplicate customer", code));
    }

    await using var verifyScope = services.CreateAsyncScope();
    Assert(await verifyScope.ServiceProvider.GetRequiredService<VisionDbContext>()
        .Customers.CountAsync(customer => customer.Code == code) == 1, "Unique customer code must be enforced.");

    await using var factoryScope = services.CreateAsyncScope();
    var factoryService = factoryScope.ServiceProvider.GetRequiredService<FactoryService>();
    var factory = await factoryService.CreateAsync(customerId, "Factory", "UNIQUE-FACTORY");
    await AssertThrowsAsync<DbUpdateException>(() =>
        factoryService.CreateAsync(customerId, "Duplicate code", factory.Code));
}

static async Task ForeignKeyIntegrity(IServiceProvider services)
{
    Guid customerId;
    Guid factoryId;
    Guid locationId;
    Guid deviceId;
    Guid equipmentId;
    await using (var scope = services.CreateAsyncScope())
    {
        var provider = scope.ServiceProvider;
        var customer = await provider.GetRequiredService<CustomerService>()
            .CreateAsync($"Customer {Guid.NewGuid():N}", $"C-{Guid.NewGuid():N}");
        customerId = customer.Id;
        var factory = await provider.GetRequiredService<FactoryService>()
            .CreateAsync(customer.Id, "Plant", $"F-{Guid.NewGuid():N}");
        factoryId = factory.Id;
        locationId = (await provider.GetRequiredService<LocationService>()
            .CreateAsync(factory.Id, null, "Area", "AREA")).Id;
        deviceId = (await provider.GetRequiredService<DeviceService>()
            .CreateAsync(factory.Id, locationId, "Drive", $"VFD-{Guid.NewGuid():N}")).Id;
        equipmentId = (await provider.GetRequiredService<EquipmentService>()
            .CreateAsync(factory.Id, locationId, "Pump", $"PMP-{Guid.NewGuid():N}")).Id;
        await provider.GetRequiredService<DeviceEquipmentLinkService>()
            .ConnectAsync(deviceId, equipmentId, "Drives");
    }

    await AssertRestrictedDeleteAsync(
        services,
        db => db.Customers.Where(customer => customer.Id == customerId).ExecuteDeleteAsync(),
        "PostgreSQL should restrict deleting a Customer that owns a Factory.");
    await AssertRestrictedDeleteAsync(
        services,
        db => db.Factories.Where(factory => factory.Id == factoryId).ExecuteDeleteAsync(),
        "PostgreSQL should restrict deleting a Factory that owns a Location.");
    await AssertRestrictedDeleteAsync(
        services,
        db => db.Locations.Where(location => location.Id == locationId).ExecuteDeleteAsync(),
        "PostgreSQL should restrict deleting a Location referenced by Devices and Equipment.");
    await AssertRestrictedDeleteAsync(
        services,
        db => db.Devices.Where(device => device.Id == deviceId).ExecuteDeleteAsync(),
        "PostgreSQL should restrict deleting a Device referenced by a link.");
    await AssertRestrictedDeleteAsync(
        services,
        db => db.Equipment.Where(equipment => equipment.Id == equipmentId).ExecuteDeleteAsync(),
        "PostgreSQL should restrict deleting Equipment referenced by a link.");

    await using var constraintScope = services.CreateAsyncScope();
    var context = constraintScope.ServiceProvider.GetRequiredService<VisionDbContext>();
    var otherCustomer = new Customer($"Customer {Guid.NewGuid():N}", $"C-{Guid.NewGuid():N}");
    var otherFactory = new Factory(otherCustomer.Id, "Other Plant", $"F-{Guid.NewGuid():N}");
    var otherLocation = new Location(otherFactory.Id, null, "Other Area", "OTHER");
    var otherEquipment = new Equipment(otherFactory.Id, otherLocation.Id, "Other Pump", "OTHER-PUMP");
    await context.Customers.AddAsync(otherCustomer);
    await context.Factories.AddAsync(otherFactory);
    await context.Locations.AddAsync(otherLocation);
    await context.Equipment.AddAsync(otherEquipment);
    await context.SaveChangesAsync();

    context.DeviceEquipmentLinks.Add(new DeviceEquipmentLink(factoryId, deviceId, otherEquipment.Id, "Cross-factory"));
    await AssertPostgresForeignKeyViolationAsync(
        () => context.SaveChangesAsync(),
        "PostgreSQL should reject a link to Equipment in another Factory.");

    Assert(await context.Locations.AnyAsync(location => location.Id == locationId), "Factory-owned location should remain persisted.");
}

static async Task AssertRestrictedDeleteAsync(
    IServiceProvider services,
    Func<VisionDbContext, Task<int>> delete,
    string message)
{
    await AssertPostgresForeignKeyViolationAsync(async () =>
    {
        await using var scope = services.CreateAsyncScope();
        await delete(scope.ServiceProvider.GetRequiredService<VisionDbContext>());
    }, message);
}

static async Task AssertPostgresForeignKeyViolationAsync(Func<Task> action, string message)
{
    try
    {
        await action();
    }
    catch (Exception exception)
    {
        for (var current = exception; current is not null; current = current.InnerException)
        {
            if (current is PostgresException postgresException
                && postgresException.SqlState == PostgresErrorCodes.ForeignKeyViolation)
            {
                return;
            }
        }

        throw new InvalidOperationException($"{message} Expected PostgreSQL SQLSTATE 23503.", exception);
    }

    throw new InvalidOperationException($"{message} No PostgreSQL foreign-key violation occurred.");
}

static async Task TransactionRollback(IServiceProvider services)
{
    var customerId = Guid.NewGuid();
    var code = $"ROLLBACK-{Guid.NewGuid():N}";
    await using (var scope = services.CreateAsyncScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<VisionDbContext>();
        await using var transaction = await db.Database.BeginTransactionAsync();
        await db.Customers.AddAsync(new Customer(customerId, "Temporary customer", code));
        await db.SaveChangesAsync();
        await transaction.RollbackAsync();
    }

    await using var verifyScope = services.CreateAsyncScope();
    Assert(!await verifyScope.ServiceProvider.GetRequiredService<VisionDbContext>()
        .Customers.AnyAsync(customer => customer.Id == customerId), "Rolled back customer should not persist.");
}

static async Task CrossCustomerIsolation(IServiceProvider services)
{
    await using var scope = services.CreateAsyncScope();
    var provider = scope.ServiceProvider;
    var customers = provider.GetRequiredService<CustomerService>();
    var factories = provider.GetRequiredService<FactoryService>();
    var customerA = await customers.CreateAsync($"Customer {Guid.NewGuid():N}", $"C-{Guid.NewGuid():N}");
    var customerB = await customers.CreateAsync($"Customer {Guid.NewGuid():N}", $"C-{Guid.NewGuid():N}");
    var factoryA = await factories.CreateAsync(customerA.Id, "Plant A", $"F-{Guid.NewGuid():N}");
    var factoryB = await factories.CreateAsync(customerB.Id, "Plant B", $"F-{Guid.NewGuid():N}");
    var locationA = await provider.GetRequiredService<LocationService>()
        .CreateAsync(factoryA.Id, null, "Area A", "AREA-A");
    var locationB = await provider.GetRequiredService<LocationService>()
        .CreateAsync(factoryB.Id, null, "Area B", "AREA-B");
    var device = await provider.GetRequiredService<DeviceService>()
        .CreateAsync(factoryA.Id, locationA.Id, "Drive A", $"VFD-{Guid.NewGuid():N}");
    var equipment = await provider.GetRequiredService<EquipmentService>()
        .CreateAsync(factoryB.Id, locationB.Id, "Pump B", $"PMP-{Guid.NewGuid():N}");
    var linkService = provider.GetRequiredService<DeviceEquipmentLinkService>();

    await AssertThrowsAsync<InvalidReferenceException>(() => linkService.ConnectAsync(device.Id, equipment.Id, "Invalid"));
    Assert((await factories.GetByCustomerIdAsync(customerA.Id)).All(item => item.CustomerId == customerA.Id),
        "Customer A must only retrieve its own factories.");
    Assert((await factories.GetByCustomerIdAsync(customerB.Id)).All(item => item.CustomerId == customerB.Id),
        "Customer B must only retrieve its own factories.");
    Assert(!await provider.GetRequiredService<IDeviceEquipmentLinkRepository>()
        .ExistsAsync(device.Id, equipment.Id), "Cross-customer relationship must not be persisted.");
}

static async Task DriveCatalogPersistenceAndJsonbRoundTrip(IServiceProvider services)
{
    var suffix = Guid.NewGuid().ToString("N");
    var manufacturer = new Manufacturer($"TEST-{suffix}", "Integration Test Manufacturer");
    var driveModel = new DriveModel(manufacturer.Id, $"MODEL-{suffix}", "Integration Test Model");
    var parameterDefinition = new ParameterDefinition(
        $"test.state.{suffix}",
        "Test state",
        ParameterDataType.Enumeration,
        enumerationOptions:
        [
            new ParameterEnumOption("stopped", "Stopped"),
            new ParameterEnumOption("running", "Running")
        ]);
    var profile = new DriveProfile(driveModel.Id, "test-profile-v1");
    var association = profile.AddParameter(
        parameterDefinition,
        supportedEnumerationCodes: ["stopped", "running"]);
    var mappingDefinition = new RegisterMappingDefinition(
        RegisterMappingDefinition.ModbusTcpProtocol,
        $"test-address-{suffix}",
        RegisterRawDataType.Enumeration,
        functionCode: 3,
        registerCount: 1,
        enumerationValueMappings:
        [
            new RegisterEnumValueMapping("test-raw-stopped", "stopped"),
            new RegisterEnumValueMapping("test-raw-running", "running")
        ]);
    var firmwareCompatibility = new FirmwareCompatibility(
        ["test-fw-1"],
        manufacturerNote: "Synthetic integration-test value.");
    var mapping = profile.AddRegisterMapping(
        association.Id,
        mappingDefinition,
        firmwareCompatibility);
    var provenance = new DatasheetProvenance(
        $"TEST-DOCUMENT-{suffix}",
        "Test Revision",
        "Test Section",
        "Synthetic Integration Test Document",
        "VISION Integration Tests");
    profile.MarkRegisterMappingDocumented(mapping.Id, provenance);

    var currentTime = DateTimeOffset.UtcNow;
    var validatedAt = new DateTimeOffset(
        currentTime.Ticks - currentTime.Ticks % 10,
        TimeSpan.Zero);
    var hardwareEvidence = new HardwareValidationEvidence(
        driveModel.Id,
        "test-fw-1",
        "Synthetic test transport",
        validatedAt,
        $"TEST-EVIDENCE-{suffix}");
    profile.MarkRegisterMappingHardwareVerified(mapping.Id, hardwareEvidence);
    profile.SubmitForReview();
    profile.MarkDocumented(provenance);
    profile.MarkHardwareValidated(hardwareEvidence);

    await using var scope = services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<VisionDbContext>();
    await db.Manufacturers.AddAsync(manufacturer);
    await db.DriveModels.AddAsync(driveModel);
    await db.ParameterDefinitions.AddAsync(parameterDefinition);
    await db.DriveProfiles.AddAsync(profile);
    await db.SaveChangesAsync();

    db.ChangeTracker.Clear();

    var persistedManufacturer = await db.Manufacturers.SingleAsync(item => item.Id == manufacturer.Id);
    var persistedModel = await db.DriveModels.SingleAsync(item => item.Id == driveModel.Id);
    var persistedDefinition = await db.ParameterDefinitions.SingleAsync(item => item.Id == parameterDefinition.Id);
    var persistedProfile = await db.DriveProfiles
        .Include(item => item.Parameters)
        .ThenInclude(item => item.Mappings)
        .SingleAsync(item => item.Id == profile.Id);
    var persistedAssociation = persistedProfile.Parameters.Single();
    var persistedMapping = persistedAssociation.Mappings.Single();

    Assert(persistedManufacturer.Code == manufacturer.Code, "Manufacturer should persist and be retrievable.");
    Assert(
        persistedModel.ManufacturerId == manufacturer.Id && persistedModel.Code == driveModel.Code,
        "DriveModel and its Manufacturer reference should persist.");
    Assert(
        persistedDefinition.DataType == ParameterDataType.Enumeration
            && persistedDefinition.EnumerationOptions.SequenceEqual(parameterDefinition.EnumerationOptions),
        "Enumeration options should survive the JSONB round-trip.");
    Assert(
        persistedAssociation.ParameterDefinitionId == parameterDefinition.Id
            && persistedAssociation.SupportedEnumerationCodes.SequenceEqual(["stopped", "running"]),
        "Profile parameter association and supported enumeration codes should persist.");
    Assert(
        persistedMapping.Definition.Protocol == mappingDefinition.Protocol
            && persistedMapping.Definition.Address == mappingDefinition.Address
            && persistedMapping.Definition.RawDataType == mappingDefinition.RawDataType
            && persistedMapping.Definition.FunctionCode == mappingDefinition.FunctionCode
            && persistedMapping.Definition.RegisterCount == mappingDefinition.RegisterCount
            && persistedMapping.Definition.EnumerationValueMappings.SequenceEqual(
                mappingDefinition.EnumerationValueMappings),
        "RegisterMappingDefinition and its enumeration value mapping should survive the JSONB round-trip.");
    Assert(
        persistedMapping.FirmwareCompatibility.SupportedVersions.SequenceEqual(["test-fw-1"])
            && persistedMapping.FirmwareCompatibility.ManufacturerNote == firmwareCompatibility.ManufacturerNote,
        "Firmware compatibility should survive the JSONB round-trip.");
    Assert(
        persistedMapping.DatasheetProvenance == provenance
            && persistedProfile.DocumentationProvenance == provenance,
        "Mapping and profile datasheet provenance should survive the JSONB round-trip.");
    Assert(
        persistedMapping.HardwareValidationEvidence == hardwareEvidence
            && persistedProfile.ValidationEvidence == hardwareEvidence,
        "Mapping and profile hardware evidence should survive the JSONB round-trip.");
    Assert(
        persistedProfile.Status == DriveProfileStatus.HardwareValidated
            && persistedMapping.Status == RegisterMappingStatus.HardwareVerified,
        "Final profile and mapping lifecycle statuses should persist.");
}

static async Task CatalogRepositoriesPersistenceAndIdentityQueries(IServiceProvider services)
{
    var suffix = Guid.NewGuid().ToString("N");
    var manufacturerCode = $"MFR-{suffix}";
    var modelCode = $"MODEL-{suffix}";
    var parameterKey = $"test.repository.{suffix}";

    await using var scope = services.CreateAsyncScope();
    var provider = scope.ServiceProvider;
    var manufacturers = provider.GetRequiredService<IManufacturerRepository>();
    var models = provider.GetRequiredService<IDriveModelRepository>();
    var definitions = provider.GetRequiredService<IParameterDefinitionRepository>();
    var unitOfWork = provider.GetRequiredService<IUnitOfWork>();

    var manufacturer = new Manufacturer($"  {manufacturerCode}  ", "Repository Test Manufacturer");
    var otherManufacturer = new Manufacturer($"OTHER-{suffix}", "Other Repository Test Manufacturer");
    var model = new DriveModel(manufacturer.Id, $"  {modelCode}  ", "Repository Test Model");
    var sameCodeForOtherManufacturer = new DriveModel(
        otherManufacturer.Id,
        modelCode,
        "Same Code Under Other Manufacturer");
    var definition = new ParameterDefinition(
        $"  {parameterKey}  ",
        "Repository Test Parameter",
        ParameterDataType.Decimal,
        engineeringUnit: "rpm");

    await manufacturers.AddAsync(manufacturer);
    await manufacturers.AddAsync(otherManufacturer);
    await models.AddAsync(model);
    await models.AddAsync(sameCodeForOtherManufacturer);
    await definitions.AddAsync(definition);
    await unitOfWork.SaveChangesAsync();

    provider.GetRequiredService<VisionDbContext>().ChangeTracker.Clear();

    Assert(
        (await manufacturers.GetByIdAsync(manufacturer.Id))?.Code == manufacturerCode,
        "Manufacturer repository should retrieve persisted entities.");
    Assert(
        (await models.GetByIdAsync(model.Id))?.Code == modelCode,
        "Drive model repository should retrieve persisted entities.");
    Assert(
        (await definitions.GetByIdAsync(definition.Id))?.Key == parameterKey,
        "Parameter definition repository should retrieve persisted entities.");

    Assert(
        await manufacturers.ExistsByCodeAsync($"  {manufacturerCode}  "),
        "Manufacturer existence checks should match the Domain's trimmed code identity.");
    Assert(
        !await manufacturers.ExistsByCodeAsync(manufacturerCode, manufacturer.Id),
        "Manufacturer existence checks should exclude the requested entity ID.");
    Assert(
        await manufacturers.ExistsByCodeAsync(manufacturerCode, Guid.NewGuid()),
        "Manufacturer existence checks should retain matches when excluding a different ID.");
    Assert(
        !await manufacturers.ExistsByCodeAsync($"MISSING-{suffix}"),
        "Manufacturer existence checks should return false for unknown codes.");

    Assert(
        await models.ExistsByManufacturerAndCodeAsync(manufacturer.Id, $"  {modelCode}  "),
        "Drive model existence checks should match the manufacturer and normalized code.");
    Assert(
        !await models.ExistsByManufacturerAndCodeAsync(manufacturer.Id, modelCode, model.Id),
        "Drive model existence checks should exclude the requested entity ID.");
    Assert(
        await models.ExistsByManufacturerAndCodeAsync(manufacturer.Id, modelCode, Guid.NewGuid()),
        "Drive model existence checks should retain matches when excluding a different ID.");
    Assert(
        await models.ExistsByManufacturerAndCodeAsync(otherManufacturer.Id, modelCode),
        "Drive model codes should be scoped to their manufacturer.");
    Assert(
        !await models.ExistsByManufacturerAndCodeAsync(Guid.NewGuid(), modelCode),
        "Drive model existence checks should return false for a different manufacturer.");
    Assert(
        !await models.ExistsByManufacturerAndCodeAsync(manufacturer.Id, $"MISSING-{suffix}"),
        "Drive model existence checks should return false for unknown codes.");

    Assert(
        await definitions.ExistsByKeyAsync($"  {parameterKey}  "),
        "Parameter key existence checks should match the Domain's trimmed key identity.");
    Assert(
        !await definitions.ExistsByKeyAsync($"missing.{suffix}"),
        "Parameter key existence checks should return false for unknown keys.");
}

static async Task DriveProfileAggregateRepositoriesPersistenceAndQueries(IServiceProvider services)
{
    var suffix = Guid.NewGuid().ToString("N");
    await using var scope = services.CreateAsyncScope();
    var provider = scope.ServiceProvider;
    var db = provider.GetRequiredService<VisionDbContext>();
    var unitOfWork = provider.GetRequiredService<IUnitOfWork>();
    var profiles = provider.GetRequiredService<IDriveProfileRepository>();
    var associations = provider.GetRequiredService<IDriveProfileParameterRepository>();
    var mappings = provider.GetRequiredService<IRegisterMappingRepository>();

    var manufacturer = new Manufacturer($"PROFILE-MFR-{suffix}", "Profile Repository Manufacturer");
    var model = new DriveModel(manufacturer.Id, $"PROFILE-MODEL-{suffix}", "Profile Repository Model");
    var definition = new ParameterDefinition(
        $"test.profile.{suffix}",
        "Profile Repository Parameter",
        ParameterDataType.Decimal,
        engineeringUnit: "rpm");
    await db.Manufacturers.AddAsync(manufacturer);
    await db.DriveModels.AddAsync(model);
    await db.ParameterDefinitions.AddAsync(definition);
    await unitOfWork.SaveChangesAsync();

    var profile = new DriveProfile(model.Id, $"  profile-{suffix}  ");
    var otherProfile = new DriveProfile(model.Id, $"other-profile-{suffix}");
    await profiles.AddAsync(profile);
    await profiles.AddAsync(otherProfile);
    await unitOfWork.SaveChangesAsync();

    var association = profile.AddParameter(definition);
    var otherAssociation = otherProfile.AddParameter(definition);
    await associations.AddAsync(association);
    await associations.AddAsync(otherAssociation);
    await unitOfWork.SaveChangesAsync();

    var mappingDefinition = new RegisterMappingDefinition(
        RegisterMappingDefinition.ModbusTcpProtocol,
        $"profile-address-{suffix}",
        RegisterRawDataType.Integer,
        functionCode: 3,
        registerCount: 1);
    var firmwareCompatibility = new FirmwareCompatibility(["profile-fw-1"]);
    var mapping = profile.AddRegisterMapping(association.Id, mappingDefinition, firmwareCompatibility);
    var otherMapping = otherProfile.AddRegisterMapping(
        otherAssociation.Id,
        mappingDefinition,
        firmwareCompatibility);
    await mappings.AddAsync(mapping);
    await mappings.AddAsync(otherMapping);
    await unitOfWork.SaveChangesAsync();

    Assert(
        await profiles.ExistsByModelAndVersionAsync(model.Id, $" profile-{suffix} "),
        "Drive profile existence should match model ID and the normalized version.");
    Assert(
        !await profiles.ExistsByModelAndVersionAsync(Guid.NewGuid(), $"profile-{suffix}"),
        "Drive profile existence should be scoped to the DriveModel.");
    Assert(
        !await profiles.ExistsByModelAndVersionAsync(model.Id, $"missing-{suffix}"),
        "Drive profile existence should return false for an unknown version.");
    Assert(
        await associations.ExistsAsync(profile.Id, definition.Id),
        "Profile parameter existence should match both profile and definition IDs.");
    Assert(
        !await associations.ExistsAsync(otherProfile.Id, Guid.NewGuid()),
        "Profile parameter existence should return false for a different definition ID.");

    var profileAssociations = await associations.GetByProfileIdAsync(profile.Id);
    var otherProfileAssociations = await associations.GetByProfileIdAsync(otherProfile.Id);
    Assert(
        profileAssociations.Count == 1 && profileAssociations.Single().Id == association.Id,
        "Profile parameter collection query should return only associations owned by that profile.");
    Assert(
        otherProfileAssociations.Count == 1 && otherProfileAssociations.Single().Id == otherAssociation.Id,
        "Profile parameter collection query should filter by the requested profile ID.");

    var profileMappings = await mappings.GetByProfileParameterIdAsync(association.Id);
    var otherProfileMappings = await mappings.GetByProfileParameterIdAsync(otherAssociation.Id);
    Assert(
        profileMappings.Count == 1 && profileMappings.Single().Id == mapping.Id,
        "Register mapping collection query should return mappings for the requested profile parameter.");
    Assert(
        otherProfileMappings.Count == 1 && otherProfileMappings.Single().Id == otherMapping.Id,
        "Register mapping collection query should filter by the requested profile parameter ID.");

    db.ChangeTracker.Clear();

    var persistedProfile = await profiles.GetByIdAsync(profile.Id)
        ?? throw new InvalidOperationException("Drive profile repository should retrieve by ID.");
    var persistedAssociation = await associations.GetByIdAsync(association.Id);
    var persistedMapping = await mappings.GetByIdAsync(mapping.Id);
    Assert(persistedAssociation?.DriveProfileId == profile.Id, "Profile parameter repository should retrieve by ID.");
    Assert(persistedMapping?.DriveProfileParameterId == association.Id, "Register mapping repository should retrieve by ID.");
    Assert(
        persistedProfile.Parameters.Count == 1
            && persistedProfile.Parameters.Single().Id == association.Id
            && persistedProfile.Parameters.Single().Mappings.Count == 1
            && persistedProfile.Parameters.Single().Mappings.Single().Id == mapping.Id,
        "Drive profile GetByIdAsync should eagerly load Parameters and their Mappings.");

    persistedProfile.UpdateParameterMetadata(
        association.Id,
        minimumEngineeringValue: 0,
        maximumEngineeringValue: 100,
        supportedEnumerationCodes: null,
        notes: "Loaded aggregate lookup");
    persistedProfile.UpdateRegisterMappingDefinition(mapping.Id, mappingDefinition, firmwareCompatibility);
    Assert(
        persistedProfile.Parameters.Single().Notes == "Loaded aggregate lookup",
        "Loaded aggregate should find and update its nested parameter through the Domain API.");
    Assert(
        persistedProfile.Parameters.Single().Mappings.Single().Definition.Address == mappingDefinition.Address,
        "Loaded aggregate should find its nested mapping through the Domain API.");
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
