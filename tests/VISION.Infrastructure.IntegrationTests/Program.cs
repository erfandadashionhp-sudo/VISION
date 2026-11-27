using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Testcontainers.PostgreSql;
using VISION.Application.Abstractions.Persistence;
using VISION.Application.Exceptions;
using VISION.Application.Services;
using VISION.Domain.Entities;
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
            ("cross-customer relationship isolation", CrossCustomerIsolation)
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
