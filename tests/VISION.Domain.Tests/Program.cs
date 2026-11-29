using VISION.Domain.Entities;
using VISION.Domain.Enums;
using VISION.Domain.Events;
using VISION.Domain.ValueObjects;

var tests = new (string Name, Action Run)[]
{
    ("customer identity and updates", CustomerIdentityAndUpdates),
    ("constructor validation", ConstructorValidation),
    ("empty guid rejection", EmptyGuidRejection),
    ("blank required strings", BlankRequiredStrings),
    ("successful factory update", SuccessfulFactoryUpdate),
    ("location self-parent prevention", LocationSelfParentPrevention),
    ("location failed updates are atomic", LocationFailedUpdatesAreAtomic),
    ("manufacturer and drive model validation", ManufacturerAndDriveModelValidation),
    ("parameter definition types and validation", ParameterDefinitionTypesAndValidation),
    ("drive profile lifecycle restrictions", DriveProfileLifecycleRestrictions),
    ("drive profile release readiness and immutability", DriveProfileReleaseReadinessAndImmutability),
    ("profile parameter model metadata", ProfileParameterModelMetadata),
    ("register mapping validation and lifecycle", RegisterMappingValidationAndLifecycle),
    ("firmware compatibility fails closed", FirmwareCompatibilityFailsClosed),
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

static void ManufacturerAndDriveModelValidation()
{
    var manufacturer = new Manufacturer(" ACME ", "Acme Drives");
    Assert(manufacturer.Code == "ACME", "Manufacturer codes should be trimmed.");
    Assert(new Manufacturer("acme", "Lowercase Acme").Code == "acme",
        "Manufacturer codes should remain case-sensitive.");
    var createdAt = manufacturer.CreatedAt;
    manufacturer.Update("ACME-POWER", "Acme Power");

    Assert(manufacturer.Code == "ACME-POWER" && manufacturer.Name == "Acme Power", "Manufacturer details should update.");
    Assert(manufacturer.CreatedAt == createdAt && manufacturer.UpdatedAt >= createdAt, "Manufacturer timestamps should be preserved and updated.");
    AssertThrows<ArgumentException>(() => manufacturer.Update("CHANGED", " "));
    Assert(manufacturer.Code == "ACME-POWER" && manufacturer.Name == "Acme Power", "Invalid manufacturer update must be atomic.");
    AssertThrows<ArgumentException>(() => new Manufacturer(Guid.Empty, "ACME", "Acme"));

    var model = new DriveModel(manufacturer.Id, " AX-100 ", "AX Series 100");
    Assert(model.Code == "AX-100", "Drive model codes should be trimmed.");
    Assert(model.ManufacturerId == manufacturer.Id, "Drive model should retain its manufacturer.");
    model.Update("AX-110", "AX Series 110");
    Assert(model.Code == "AX-110" && model.Name == "AX Series 110", "Drive model details should update.");
    AssertThrows<ArgumentException>(() => new DriveModel(Guid.Empty, "AX-100", "AX Series"));
    AssertThrows<ArgumentException>(() => new DriveModel(Guid.Empty, manufacturer.Id, "AX-100", "AX Series"));
    AssertThrows<ArgumentException>(() => new DriveModel(manufacturer.Id, " ", "AX Series"));
}

static void ParameterDefinitionTypesAndValidation()
{
    var decimalParameter = new ParameterDefinition(
        " output.frequency ",
        "Output frequency",
        ParameterDataType.Decimal,
        "Hz",
        "Drive output frequency");
    Assert(decimalParameter.EngineeringUnit == "Hz", "Numeric parameter should retain its engineering unit.");
    Assert(decimalParameter.Key == "output.frequency", "Parameter keys should be trimmed.");

    var enumParameter = new ParameterDefinition(
        "drive.state",
        "Drive state",
        ParameterDataType.Enumeration,
        enumerationOptions:
        [
            new ParameterEnumOption("running", "Running"),
            new ParameterEnumOption("stopped", "Stopped")
        ]);
    Assert(enumParameter.EnumerationOptions.Count == 2, "Enumeration parameter should retain its semantic options.");
    AssertThrows<ArgumentException>(() =>
        new ParameterDefinition("drive.state", "State", ParameterDataType.Enumeration));
    AssertThrows<ArgumentException>(() =>
        new ParameterDefinition(
            "drive.state",
            "State",
            ParameterDataType.Enumeration,
            enumerationOptions:
            [
                new ParameterEnumOption("same", "First"),
                new ParameterEnumOption("same", "Duplicate")
            ]));
    AssertThrows<ArgumentException>(() =>
        new ParameterDefinition("drive.enabled", "Enabled", ParameterDataType.Boolean, "V"));
    AssertThrows<ArgumentException>(() =>
        new ParameterDefinition(
            "drive.enabled",
            "Enabled",
            ParameterDataType.Boolean,
            enumerationOptions: [new ParameterEnumOption("on", "On")]));
    AssertThrows<ArgumentException>(() =>
        new ParameterDefinition(
            "drive.state",
            "State",
            ParameterDataType.Enumeration,
            enumerationOptions: [null!]));
}

static void DriveProfileLifecycleRestrictions()
{
    var modelId = Guid.NewGuid();
    var profile = new DriveProfile(modelId, " 1.0 ");
    var version = profile.Version;
    var datasheet = new DatasheetProvenance("DOC-100", "Rev B", "Page 42");

    Assert(profile.Version == "1.0", "Profile versions should be trimmed.");
    Assert(profile.Status == DriveProfileStatus.Draft && profile.IsEditable, "New profiles should be editable drafts.");
    var definition = new ParameterDefinition("output.frequency", "Output frequency", ParameterDataType.Decimal, "Hz");
    var association = profile.AddParameter(definition);
    var mapping = profile.AddRegisterMapping(
        association.Id,
        new RegisterMappingDefinition(
            RegisterMappingDefinition.ModbusTcpProtocol,
            "40001",
            RegisterRawDataType.Integer,
            functionCode: 3,
            registerCount: 1),
        new FirmwareCompatibility(["1.2.0"]));
    profile.MarkRegisterMappingDocumented(mapping.Id, datasheet);
    AssertThrows<InvalidOperationException>(() =>
        profile.MarkRegisterMappingHardwareVerified(
            mapping.Id,
            new HardwareValidationEvidence(Guid.NewGuid(), "1.2.0", "Ethernet", DateTimeOffset.UtcNow)));
    Assert(mapping.Status == RegisterMappingStatus.Documented,
        "Evidence for another DriveModel must not verify a mapping.");
    profile.MarkRegisterMappingHardwareVerified(
        mapping.Id,
        new HardwareValidationEvidence(modelId, "1.2.0", "Ethernet", DateTimeOffset.UtcNow));

    profile.SubmitForReview();
    Assert(profile.Status == DriveProfileStatus.Review && !profile.IsEditable, "Review profiles should be locked for content edits.");
    AssertThrows<InvalidOperationException>(() => profile.SubmitForReview());
    profile.MarkDocumented(datasheet);
    Assert(profile.Status == DriveProfileStatus.Documented, "Reviewed profile should become documented.");
    Assert(profile.DocumentationProvenance == datasheet, "Profile should preserve documentation provenance.");
    AssertThrows<InvalidOperationException>(() => profile.EnsureEditable());
    AssertThrows<InvalidOperationException>(() => profile.ReturnToDraft());

    var evidence = new HardwareValidationEvidence(modelId, "1.2.0", "Ethernet", DateTimeOffset.UtcNow);
    profile.MarkHardwareValidated(evidence);
    Assert(profile.Status == DriveProfileStatus.HardwareValidated, "Hardware validation should be an explicit lifecycle transition.");
    Assert(profile.ValidationEvidence == evidence, "Profile should retain hardware validation evidence.");
    profile.Deprecate();
    profile.Retire();
    Assert(profile.Status == DriveProfileStatus.Retired, "Deprecated profiles may be retired.");
    Assert(profile.Version == version, "Profile version must remain immutable.");
    AssertThrows<InvalidOperationException>(() => profile.Deprecate());
    AssertThrows<ArgumentException>(() => new DriveProfile(Guid.NewGuid(), " "));
    AssertThrows<ArgumentException>(() =>
        new HardwareValidationEvidence(Guid.Empty, "1.2.0", "Ethernet", DateTimeOffset.UtcNow));
}

static void DriveProfileReleaseReadinessAndImmutability()
{
    var modelId = Guid.NewGuid();
    var provenance = new DatasheetProvenance("DOC-100", "Rev B", "Page 42");
    var profileWithoutParameters = new DriveProfile(modelId, "1.0");
    profileWithoutParameters.SubmitForReview();
    AssertThrows<InvalidOperationException>(() => profileWithoutParameters.MarkDocumented(provenance));
    Assert(profileWithoutParameters.Status == DriveProfileStatus.Review,
        "A profile with no parameter associations must not be documented.");

    var profile = new DriveProfile(modelId, "2.0");
    var parameter = new ParameterDefinition("motor.speed", "Motor speed", ParameterDataType.Integer, "rpm");
    var association = profile.AddParameter(parameter, 0, 3600);
    profile.SubmitForReview();
    AssertThrows<InvalidOperationException>(() => profile.MarkDocumented(provenance));
    Assert(profile.Status == DriveProfileStatus.Review,
        "A profile parameter without a mapping must not be documented.");
    profile.ReturnToDraft();

    var mapping = profile.AddRegisterMapping(
        association.Id,
        new RegisterMappingDefinition(
            RegisterMappingDefinition.ModbusTcpProtocol,
            "40002",
            RegisterRawDataType.Integer,
            functionCode: 3,
            registerCount: 1),
        new FirmwareCompatibility(["2.0"]));
    profile.SubmitForReview();
    AssertThrows<InvalidOperationException>(() => profile.MarkDocumented(provenance));
    Assert(profile.Status == DriveProfileStatus.Review && mapping.Status == RegisterMappingStatus.Draft,
        "A draft mapping must block profile documentation.");
    profile.ReturnToDraft();
    profile.MarkRegisterMappingDocumented(mapping.Id, provenance);
    profile.SubmitForReview();
    profile.MarkDocumented(provenance);

    var hardwareEvidence = new HardwareValidationEvidence(modelId, "2.0", "Ethernet", DateTimeOffset.UtcNow);
    AssertThrows<InvalidOperationException>(() => profile.MarkHardwareValidated(hardwareEvidence));
    Assert(profile.Status == DriveProfileStatus.Documented && profile.ValidationEvidence is null,
        "A documented-only mapping must not satisfy profile hardware validation.");
    AssertThrows<InvalidOperationException>(() =>
        profile.UpdateParameterMetadata(association.Id, 1, 3599, null, null));
    AssertThrows<InvalidOperationException>(() =>
        profile.UpdateRegisterMappingDefinition(
            mapping.Id,
            new RegisterMappingDefinition(
                RegisterMappingDefinition.ModbusTcpProtocol,
                "40003",
                RegisterRawDataType.Integer,
                functionCode: 3,
                registerCount: 1),
            new FirmwareCompatibility(["2.0"])));
    AssertThrows<InvalidOperationException>(() =>
        profile.AddParameter(new ParameterDefinition("motor.current", "Motor current", ParameterDataType.Decimal, "A")));
    AssertThrows<InvalidOperationException>(() =>
        profile.MarkRegisterMappingHardwareVerified(mapping.Id, hardwareEvidence));

    var wrongModelEvidence = new HardwareValidationEvidence(Guid.NewGuid(), "2.0", "Ethernet", DateTimeOffset.UtcNow);
    AssertThrows<InvalidOperationException>(() =>
        profile.MarkHardwareValidated(wrongModelEvidence));
}

static void ProfileParameterModelMetadata()
{
    var profile = new DriveProfile(Guid.NewGuid(), "1.0");
    var numeric = new ParameterDefinition("motor.speed", "Motor speed", ParameterDataType.Integer, "rpm");
    var association = profile.AddParameter(numeric, 0, 3600, notes: "Model-specific range");
    Assert(association.MinimumEngineeringValue == 0 && association.MaximumEngineeringValue == 3600,
        "Model-specific limits should belong to the profile association.");

    var associationUpdatedAt = association.UpdatedAt;
    AssertThrows<ArgumentException>(() =>
        profile.UpdateParameterMetadata(association.Id, 10, 100, null, " "));
    Assert(
        association.MinimumEngineeringValue == 0
            && association.MaximumEngineeringValue == 3600
            && association.SupportedEnumerationCodes.Count == 0
            && association.Notes == "Model-specific range"
            && association.UpdatedAt == associationUpdatedAt,
        "Invalid association updates must leave all model metadata unchanged.");

    AssertThrows<ArgumentException>(() => profile.AddParameter(
        new ParameterDefinition("motor.speed.invalid", "Invalid", ParameterDataType.Integer, "rpm"),
        10,
        1));

    var enumeration = new ParameterDefinition(
        "drive.state",
        "Drive state",
        ParameterDataType.Enumeration,
        enumerationOptions:
        [
            new ParameterEnumOption("running", "Running"),
            new ParameterEnumOption("stopped", "Stopped")
        ]);
    var enumAssociation = profile.AddParameter(
        enumeration,
        supportedEnumerationCodes: [" running "],
        notes: "Original metadata");
    Assert(enumAssociation.SupportedEnumerationCodes.Single() == "running",
        "Association should allow model-specific enumeration capabilities.");
    var enumMapping = profile.AddRegisterMapping(
        enumAssociation.Id,
        new RegisterMappingDefinition(
            RegisterMappingDefinition.ModbusTcpProtocol,
            "40002",
            RegisterRawDataType.Enumeration,
            functionCode: 3,
            registerCount: 1,
            enumerationValueMappings: [new RegisterEnumValueMapping(" 1 ", " running ")]),
        new FirmwareCompatibility(["1.0"]));
    Assert(
        enumMapping.Definition.EnumerationValueMappings.Single().ParameterOptionCode == "running",
        "Raw enum values should map to normalized semantic option codes.");
    AssertThrows<ArgumentException>(() =>
        profile.UpdateParameterMetadata(enumAssociation.Id, null, null, ["stopped"], "Original metadata"));
    Assert(
        enumAssociation.SupportedEnumerationCodes.Single() == "running",
        "Metadata updates cannot invalidate existing enum register mappings.");
    AssertThrows<ArgumentException>(() =>
        profile.AddRegisterMapping(
            enumAssociation.Id,
            new RegisterMappingDefinition(
                RegisterMappingDefinition.ModbusTcpProtocol,
                "40003",
                RegisterRawDataType.Enumeration,
                functionCode: 3,
                registerCount: 1,
                enumerationValueMappings: [new RegisterEnumValueMapping("2", "stopped")]),
            new FirmwareCompatibility(["1.0"])));
    AssertThrows<ArgumentException>(() =>
        profile.AddParameter(
            new ParameterDefinition(
                "drive.state.invalid",
                "Invalid state",
                ParameterDataType.Enumeration,
                enumerationOptions: [new ParameterEnumOption("other", "Other")]),
            supportedEnumerationCodes: ["unknown"]));

    var originalUpdatedAt = enumAssociation.UpdatedAt;
    AssertThrows<ArgumentException>(() =>
        profile.UpdateParameterMetadata(
            enumAssociation.Id,
            null,
            null,
            ["stopped"],
            " "));
    Assert(
        enumAssociation.SupportedEnumerationCodes.Single() == "running"
            && enumAssociation.Notes == "Original metadata"
            && enumAssociation.UpdatedAt == originalUpdatedAt,
        "Invalid association metadata updates must be atomic.");

    profile.SubmitForReview();
    AssertThrows<InvalidOperationException>(() => profile.AddParameter(
        new ParameterDefinition("motor.current", "Motor current", ParameterDataType.Decimal)));
}

static void RegisterMappingValidationAndLifecycle()
{
    AssertThrows<ArgumentOutOfRangeException>(() =>
        new RegisterMappingDefinition(
            RegisterMappingDefinition.ModbusTcpProtocol,
            "40001",
            RegisterRawDataType.Integer,
            functionCode: 3,
            registerCount: 0));
    AssertThrows<ArgumentOutOfRangeException>(() =>
        new RegisterMappingDefinition(
            RegisterMappingDefinition.ModbusTcpProtocol,
            "40001",
            RegisterRawDataType.Integer,
            functionCode: 0,
            registerCount: 1));
    AssertThrows<ArgumentOutOfRangeException>(() =>
        new RegisterMappingDefinition(
            RegisterMappingDefinition.ModbusTcpProtocol,
            "40001",
            RegisterRawDataType.Integer,
            functionCode: 3,
            registerCount: 1,
            scale: 0));
    AssertThrows<ArgumentException>(() =>
        new RegisterMappingDefinition(
            RegisterMappingDefinition.ModbusTcpProtocol,
            "40001",
            RegisterRawDataType.Boolean,
            functionCode: 1,
            registerCount: 1,
            isSigned: true));
    AssertThrows<ArgumentException>(() =>
        new RegisterMappingDefinition(
            RegisterMappingDefinition.ModbusTcpProtocol,
            "40001",
            RegisterRawDataType.Enumeration,
            functionCode: 3,
            registerCount: 1,
            scale: 10));
    AssertThrows<ArgumentException>(() =>
        new RegisterMappingDefinition(
            RegisterMappingDefinition.ModbusTcpProtocol,
            "40001",
            RegisterRawDataType.Enumeration,
            functionCode: 3,
            registerCount: 1));
    AssertThrows<ArgumentException>(() =>
        new RegisterMappingDefinition(
            RegisterMappingDefinition.ModbusTcpProtocol,
            "40001",
            RegisterRawDataType.Enumeration,
            functionCode: 3,
            registerCount: 1,
            enumerationValueMappings: [null!]));
    AssertThrows<ArgumentException>(() =>
        new RegisterMappingDefinition(
            RegisterMappingDefinition.ModbusTcpProtocol,
            "40001",
            RegisterRawDataType.Enumeration,
            functionCode: 3,
            registerCount: 1,
            enumerationValueMappings:
            [
                new RegisterEnumValueMapping("1", "running"),
                new RegisterEnumValueMapping("1", "stopped")
            ]));
    AssertThrows<ArgumentException>(() =>
        new RegisterMappingDefinition(
            RegisterMappingDefinition.ModbusTcpProtocol,
            "40001",
            RegisterRawDataType.Integer,
            registerCount: 1));
    AssertThrows<ArgumentException>(() =>
        new RegisterMappingDefinition(
            RegisterMappingDefinition.ModbusRtuProtocol,
            "40001",
            RegisterRawDataType.Integer,
            functionCode: 3));
    AssertThrows<ArgumentOutOfRangeException>(() =>
        new RegisterMappingDefinition(
            RegisterMappingDefinition.ModbusTcpProtocol,
            "40001",
            RegisterRawDataType.Integer,
            functionCode: 256,
            registerCount: 1));
    AssertThrows<ArgumentOutOfRangeException>(() =>
        new RegisterMappingDefinition(
            RegisterMappingDefinition.ModbusTcpProtocol,
            "40001",
            RegisterRawDataType.Integer,
            functionCode: 3,
            registerCount: 1,
            byteOrder: (RegisterByteOrder)99));
    AssertThrows<ArgumentOutOfRangeException>(() =>
        new RegisterMappingDefinition(
            RegisterMappingDefinition.ModbusTcpProtocol,
            "40001",
            RegisterRawDataType.Integer,
            functionCode: 3,
            registerCount: 1,
            wordOrder: (RegisterWordOrder)99));
    AssertThrows<ArgumentOutOfRangeException>(() =>
        new RegisterMappingDefinition(
            RegisterMappingDefinition.ModbusTcpProtocol,
            "40001",
            (RegisterRawDataType)99,
            functionCode: 3,
            registerCount: 1));
    AssertThrows<ArgumentException>(() =>
        new RegisterMappingDefinition(
            RegisterMappingDefinition.ModbusTcpProtocol,
            " ",
            RegisterRawDataType.Integer,
            functionCode: 3,
            registerCount: 1));

    var unknownProtocolProfile = new DriveProfile(Guid.NewGuid(), "0.1");
    var unknownAssociation = unknownProtocolProfile.AddParameter(
        new ParameterDefinition("drive.enabled", "Enabled", ParameterDataType.Boolean));
    var unknownProtocolMapping = unknownProtocolProfile.AddRegisterMapping(
        unknownAssociation.Id,
        new RegisterMappingDefinition("Protocol X", "coil-A", RegisterRawDataType.Boolean),
        new FirmwareCompatibility(["1.0"]));
    Assert(!unknownProtocolProfile.IsMappingEligibleForAcquisition(unknownProtocolMapping.Id, "1.0"),
        "Draft mappings must not be eligible for acquisition.");
    AssertThrows<InvalidOperationException>(() =>
        unknownProtocolProfile.MarkRegisterMappingDocumented(
            unknownProtocolMapping.Id,
            new DatasheetProvenance("DOC-X", "Rev A", "Page 1")));
    Assert(unknownProtocolMapping.Status == RegisterMappingStatus.Draft,
        "An unknown protocol must not become documented.");

    var booleanMapping = new RegisterMappingDefinition(
        "Unspecified protocol",
        "coil-A",
        RegisterRawDataType.Boolean);
    Assert(booleanMapping.FunctionCode is null && booleanMapping.RegisterCount is null,
        "Protocol- or type-irrelevant fields may remain unspecified.");

    var profile = new DriveProfile(Guid.NewGuid(), "1.0");
    var definition = new RegisterMappingDefinition(
        RegisterMappingDefinition.ModbusTcpProtocol,
        "40001",
        RegisterRawDataType.Integer,
        functionCode: 3,
        registerCount: 1,
        isSigned: true,
        scale: 1,
        offset: 0);
    var numericAssociation = profile.AddParameter(
        new ParameterDefinition("motor.speed", "Motor speed", ParameterDataType.Integer, "rpm"));
    var enumAssociation = profile.AddParameter(
        new ParameterDefinition(
            "drive.state",
            "Drive state",
            ParameterDataType.Enumeration,
            enumerationOptions: [new ParameterEnumOption("running", "Running")]));
    var mapping = profile.AddRegisterMapping(
        numericAssociation.Id,
        definition,
        new FirmwareCompatibility());
    var provenance = new DatasheetProvenance("DOC-100", "Rev B", "Page 42");

    AssertThrows<InvalidOperationException>(() => profile.MarkRegisterMappingDocumented(mapping.Id, provenance));
    Assert(mapping.Status == RegisterMappingStatus.Draft, "Failed documentation must preserve mapping state.");
    var statementOnlyMapping = profile.AddRegisterMapping(
        numericAssociation.Id,
        definition,
        new FirmwareCompatibility(manufacturerNote: "Firmware 1.x"));
    AssertThrows<InvalidOperationException>(() =>
        profile.MarkRegisterMappingDocumented(statementOnlyMapping.Id, provenance));
    profile.RejectRegisterMapping(statementOnlyMapping.Id, "No exact firmware identifiers.");

    profile.UpdateRegisterMappingDefinition(
        mapping.Id,
        definition,
        new FirmwareCompatibility(["1.2.0"]));
    profile.MarkRegisterMappingDocumented(mapping.Id, provenance);
    Assert(mapping.Status == RegisterMappingStatus.Documented, "Documented mapping should record its source.");
    Assert(!profile.IsMappingEligibleForAcquisition(mapping.Id, "1.2.0"),
        "A mapping in an unreleased profile must not be acquisition-eligible.");

    var modelId = profile.DriveModelId;
    var incompatibleEvidence = new HardwareValidationEvidence(modelId, "2.0.0", "Ethernet", DateTimeOffset.UtcNow);
    AssertThrows<InvalidOperationException>(() =>
        profile.MarkRegisterMappingHardwareVerified(mapping.Id, incompatibleEvidence));
    Assert(mapping.Status == RegisterMappingStatus.Documented, "Incompatible firmware must not validate the mapping.");

    var wrongModelEvidence = new HardwareValidationEvidence(Guid.NewGuid(), "1.2.0", "Ethernet", DateTimeOffset.UtcNow);
    AssertThrows<InvalidOperationException>(() =>
        profile.MarkRegisterMappingHardwareVerified(mapping.Id, wrongModelEvidence));
    Assert(mapping.Status == RegisterMappingStatus.Documented, "Evidence for another model must not validate the mapping.");

    var compatibleEvidence = new HardwareValidationEvidence(modelId, "1.2.0", "Ethernet", DateTimeOffset.UtcNow);
    profile.MarkRegisterMappingHardwareVerified(mapping.Id, compatibleEvidence);
    Assert(mapping.Status == RegisterMappingStatus.HardwareVerified, "Matching firmware evidence should validate the mapping.");
    Assert(mapping.FirmwareCompatibility.IsCompatibleWith("1.2.0"), "Verified firmware should match the explicit compatibility rule.");
    Assert(!mapping.FirmwareCompatibility.IsCompatibleWith("2.0.0"), "Unsupported firmware must not match the mapping.");

    var rejectedMapping = profile.AddRegisterMapping(
        numericAssociation.Id,
        definition,
        new FirmwareCompatibility(["1.2.0"]));
    profile.RejectRegisterMapping(rejectedMapping.Id, "Conflicting datasheet evidence.");

    var deprecatedMapping = profile.AddRegisterMapping(numericAssociation.Id, definition, new FirmwareCompatibility(["1.2.0"]));
    profile.MarkRegisterMappingDocumented(deprecatedMapping.Id, provenance);
    profile.DeprecateRegisterMapping(deprecatedMapping.Id);

    var documentedMapping = profile.AddRegisterMapping(
        enumAssociation.Id,
        new RegisterMappingDefinition(
            RegisterMappingDefinition.ModbusTcpProtocol,
            "40002",
            RegisterRawDataType.Enumeration,
            functionCode: 3,
            registerCount: 1,
            enumerationValueMappings: [new RegisterEnumValueMapping("1", "running")]),
        new FirmwareCompatibility(["1.2.0"]));
    profile.MarkRegisterMappingDocumented(documentedMapping.Id, provenance);
    profile.SubmitForReview();
    Assert(profile.IsReleaseReady, "Documented and hardware-verified mappings should satisfy release readiness.");
    profile.MarkDocumented(provenance);

    Assert(profile.IsMappingEligibleForAcquisition(mapping.Id, "1.2.0"),
        "Hardware-verified mappings should be eligible for explicitly supported firmware.");
    Assert(profile.IsMappingEligibleForAcquisition(documentedMapping.Id, "1.2.0"),
        "Documented mappings should be eligible for explicitly supported firmware.");
    Assert(!profile.IsMappingEligibleForAcquisition(documentedMapping.Id, null),
        "Unknown firmware must not be eligible.");
    Assert(!profile.IsMappingEligibleForAcquisition(documentedMapping.Id, "2.0.0"),
        "Mismatched firmware must not be eligible.");
    Assert(!profile.IsMappingEligibleForAcquisition(rejectedMapping.Id, "1.2.0"),
        "Rejected mappings must never be acquisition-eligible.");
    Assert(!profile.IsMappingEligibleForAcquisition(deprecatedMapping.Id, "1.2.0"),
        "Deprecated mappings must never be acquisition-eligible.");
}

static void FirmwareCompatibilityFailsClosed()
{
    var empty = new FirmwareCompatibility();
    Assert(!empty.HasDocumentedRule, "An empty compatibility definition is not a documented rule.");
    Assert(!empty.IsCompatibleWith("1.2.0"), "An empty compatibility definition must not match versions.");

    var exact = new FirmwareCompatibility(
        supportedVersions: [" 1.2.0 "],
        manufacturerNote: "See supported firmware list.");
    Assert(exact.IsCompatibleWith("1.2.0"), "An explicitly listed firmware version should match.");
    Assert(!exact.IsCompatibleWith("1.2.1"), "An unlisted firmware version should not match.");
    Assert(!exact.IsCompatibleWith(null), "Unknown firmware must never be treated as compatible.");
    Assert(!exact.IsCompatibleWith(string.Empty), "Empty firmware must never be treated as compatible.");
    Assert(!exact.IsCompatibleWith(" "), "Blank firmware must never be treated as compatible.");
    Assert(!exact.IsCompatibleWith("1.2.0-RC1"), "Prerelease identifiers do not match an unlisted exact version.");
    Assert(!exact.IsCompatibleWith("1.2.0\u0001"), "Malformed reported firmware must fail closed.");
    var caseSensitive = new FirmwareCompatibility(["Build-A"]);
    Assert(!caseSensitive.IsCompatibleWith("build-a"), "Firmware identifiers are case-sensitive.");

    var statementOnly = new FirmwareCompatibility(manufacturerNote: "Version 1.x");
    Assert(!statementOnly.HasDocumentedRule, "A manufacturer note alone must not establish compatibility.");
    Assert(!statementOnly.IsCompatibleWith("1.2.0"), "Unparsed range statements must not imply compatibility.");
    AssertThrows<ArgumentException>(() => new FirmwareCompatibility(supportedVersions: [" "]));
    AssertThrows<ArgumentException>(() => new FirmwareCompatibility(supportedVersions: ["1.0", " 1.0 "]));
    AssertThrows<ArgumentException>(() => new FirmwareCompatibility(supportedVersions: ["1.0\u0001"]));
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
