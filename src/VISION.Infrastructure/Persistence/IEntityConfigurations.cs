using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using VISION.Domain.Entities;
using VISION.Domain.Enums;
using VISION.Domain.ValueObjects;

namespace VISION.Infrastructure.Persistence;

internal sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("customers");
        builder.HasKey(customer => customer.Id).HasName("pk_customers");
        builder.Property(customer => customer.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(customer => customer.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
        builder.Property(customer => customer.Code).HasColumnName("code").HasMaxLength(64).IsRequired();
        builder.Property(customer => customer.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.Property(customer => customer.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.HasIndex(customer => customer.Code).IsUnique().HasDatabaseName("ux_customers_code");
    }
}

internal sealed class FactoryConfiguration : IEntityTypeConfiguration<Factory>
{
    public void Configure(EntityTypeBuilder<Factory> builder)
    {
        builder.ToTable("factories");
        builder.HasKey(factory => factory.Id).HasName("pk_factories");
        builder.Property(factory => factory.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(factory => factory.CustomerId).HasColumnName("customer_id").IsRequired();
        builder.Property(factory => factory.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
        builder.Property(factory => factory.Code).HasColumnName("code").HasMaxLength(64).IsRequired();
        builder.Property(factory => factory.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.Property(factory => factory.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.HasIndex(factory => new { factory.CustomerId, factory.Code })
            .IsUnique()
            .HasDatabaseName("ux_factories_customer_code");
        builder.HasOne<Customer>()
            .WithMany()
            .HasForeignKey(factory => factory.CustomerId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_factories_customers_customer_id");
    }
}

internal sealed class LocationConfiguration : IEntityTypeConfiguration<Location>
{
    public void Configure(EntityTypeBuilder<Location> builder)
    {
        builder.ToTable("locations", table => table.HasCheckConstraint(
            "ck_locations_not_own_parent",
            "parent_location_id IS NULL OR parent_location_id <> id"));
        builder.HasKey(location => location.Id).HasName("pk_locations");
        builder.HasAlternateKey(location => new { location.Id, location.FactoryId })
            .HasName("ak_locations_id_factory_id");
        builder.Property(location => location.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(location => location.FactoryId).HasColumnName("factory_id").IsRequired();
        builder.Property(location => location.ParentLocationId).HasColumnName("parent_location_id");
        builder.Property(location => location.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
        builder.Property(location => location.Code).HasColumnName("code").HasMaxLength(64).IsRequired();
        builder.Property(location => location.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.Property(location => location.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.HasIndex(location => new { location.FactoryId, location.Code })
            .IsUnique()
            .HasDatabaseName("ux_locations_factory_code");
        builder.HasOne<Factory>()
            .WithMany()
            .HasForeignKey(location => location.FactoryId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_locations_factories_factory_id");
        builder.HasOne<Location>()
            .WithMany()
            .HasForeignKey(location => new { location.ParentLocationId, location.FactoryId })
            .HasPrincipalKey(location => new { location.Id, location.FactoryId })
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_locations_parent_same_factory");
    }
}

internal sealed class EquipmentConfiguration : IEntityTypeConfiguration<Equipment>
{
    public void Configure(EntityTypeBuilder<Equipment> builder)
    {
        builder.ToTable("equipment");
        builder.HasKey(equipment => equipment.Id).HasName("pk_equipment");
        builder.HasAlternateKey(equipment => new { equipment.Id, equipment.FactoryId })
            .HasName("ak_equipment_id_factory_id");
        builder.Property(equipment => equipment.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(equipment => equipment.FactoryId).HasColumnName("factory_id").IsRequired();
        builder.Property(equipment => equipment.LocationId).HasColumnName("location_id").IsRequired();
        builder.Property(equipment => equipment.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
        builder.Property(equipment => equipment.Tag).HasColumnName("tag").HasMaxLength(100).IsRequired();
        builder.Property(equipment => equipment.Description).HasColumnName("description").HasMaxLength(2000);
        builder.Property(equipment => equipment.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.Property(equipment => equipment.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.Ignore(equipment => equipment.DomainEvents);
        builder.HasIndex(equipment => new { equipment.FactoryId, equipment.Tag })
            .IsUnique()
            .HasDatabaseName("ux_equipment_factory_tag");
        builder.HasOne<Factory>()
            .WithMany()
            .HasForeignKey(equipment => equipment.FactoryId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_equipment_factories_factory_id");
        builder.HasOne<Location>()
            .WithMany()
            .HasForeignKey(equipment => new { equipment.LocationId, equipment.FactoryId })
            .HasPrincipalKey(location => new { location.Id, location.FactoryId })
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_equipment_locations_same_factory");
    }
}

internal sealed class DeviceConfiguration : IEntityTypeConfiguration<Device>
{
    public void Configure(EntityTypeBuilder<Device> builder)
    {
        builder.ToTable("devices");
        builder.HasKey(device => device.Id).HasName("pk_devices");
        builder.HasAlternateKey(device => new { device.Id, device.FactoryId })
            .HasName("ak_devices_id_factory_id");
        builder.Property(device => device.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(device => device.FactoryId).HasColumnName("factory_id").IsRequired();
        builder.Property(device => device.LocationId).HasColumnName("location_id").IsRequired();
        builder.Property(device => device.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
        builder.Property(device => device.Identifier).HasColumnName("identifier").HasMaxLength(100).IsRequired();
        builder.Property(device => device.Description).HasColumnName("description").HasMaxLength(2000);
        builder.Property(device => device.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.Property(device => device.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.Ignore(device => device.DomainEvents);
        builder.HasIndex(device => new { device.FactoryId, device.Identifier })
            .IsUnique()
            .HasDatabaseName("ux_devices_factory_identifier");
        builder.HasOne<Factory>()
            .WithMany()
            .HasForeignKey(device => device.FactoryId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_devices_factories_factory_id");
        builder.HasOne<Location>()
            .WithMany()
            .HasForeignKey(device => new { device.LocationId, device.FactoryId })
            .HasPrincipalKey(location => new { location.Id, location.FactoryId })
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_devices_locations_same_factory");
    }
}

internal sealed class DeviceEquipmentLinkConfiguration : IEntityTypeConfiguration<DeviceEquipmentLink>
{
    public void Configure(EntityTypeBuilder<DeviceEquipmentLink> builder)
    {
        builder.ToTable("device_equipment_links");
        builder.HasKey(link => link.Id).HasName("pk_device_equipment_links");
        builder.Property(link => link.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(link => link.FactoryId).HasColumnName("factory_id").IsRequired();
        builder.Property(link => link.DeviceId).HasColumnName("device_id").IsRequired();
        builder.Property(link => link.EquipmentId).HasColumnName("equipment_id").IsRequired();
        builder.Property(link => link.RelationshipType).HasColumnName("relationship_type").HasMaxLength(100).IsRequired();
        builder.Property(link => link.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.HasIndex(link => new { link.DeviceId, link.EquipmentId })
            .IsUnique()
            .HasDatabaseName("ux_device_equipment_links_device_equipment");
        builder.HasIndex(link => link.FactoryId).HasDatabaseName("ix_device_equipment_links_factory_id");
        builder.HasOne<Factory>()
            .WithMany()
            .HasForeignKey(link => link.FactoryId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_device_equipment_links_factories_factory_id");
        builder.HasOne<Device>()
            .WithMany()
            .HasForeignKey(link => new { link.DeviceId, link.FactoryId })
            .HasPrincipalKey(device => new { device.Id, device.FactoryId })
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_device_equipment_links_devices_same_factory");
        builder.HasOne<Equipment>()
            .WithMany()
            .HasForeignKey(link => new { link.EquipmentId, link.FactoryId })
            .HasPrincipalKey(equipment => new { equipment.Id, equipment.FactoryId })
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_device_equipment_links_equipment_same_factory");
    }
}

internal sealed class ManufacturerConfiguration : IEntityTypeConfiguration<Manufacturer>
{
    public void Configure(EntityTypeBuilder<Manufacturer> builder)
    {
        builder.ToTable("manufacturers");
        builder.HasKey(manufacturer => manufacturer.Id).HasName("pk_manufacturers");
        builder.Property(manufacturer => manufacturer.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(manufacturer => manufacturer.Code).HasColumnName("code").IsRequired();
        builder.Property(manufacturer => manufacturer.Name).HasColumnName("name").IsRequired();
        builder.Property(manufacturer => manufacturer.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .IsRequired();
        builder.Property(manufacturer => manufacturer.UpdatedAt)
            .HasColumnName("updated_at")
            .HasColumnType("timestamp with time zone")
            .IsRequired();
        builder.HasIndex(manufacturer => manufacturer.Code)
            .IsUnique()
            .HasDatabaseName("ux_manufacturers_code");
    }
}

internal sealed class DriveModelConfiguration : IEntityTypeConfiguration<DriveModel>
{
    public void Configure(EntityTypeBuilder<DriveModel> builder)
    {
        builder.ToTable("drive_models");
        builder.HasKey(model => model.Id).HasName("pk_drive_models");
        builder.Property(model => model.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(model => model.ManufacturerId).HasColumnName("manufacturer_id").IsRequired();
        builder.Property(model => model.Code).HasColumnName("code").IsRequired();
        builder.Property(model => model.Name).HasColumnName("name").IsRequired();
        builder.Property(model => model.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .IsRequired();
        builder.Property(model => model.UpdatedAt)
            .HasColumnName("updated_at")
            .HasColumnType("timestamp with time zone")
            .IsRequired();
        builder.HasIndex(model => new { model.ManufacturerId, model.Code })
            .IsUnique()
            .HasDatabaseName("ux_drive_models_manufacturer_code");
        builder.HasOne<Manufacturer>()
            .WithMany()
            .HasForeignKey(model => model.ManufacturerId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_drive_models_manufacturers_manufacturer_id");
    }
}

internal sealed class ParameterDefinitionConfiguration : IEntityTypeConfiguration<ParameterDefinition>
{
    public void Configure(EntityTypeBuilder<ParameterDefinition> builder)
    {
        builder.ToTable("parameter_definitions");
        builder.HasKey(definition => definition.Id).HasName("pk_parameter_definitions");
        builder.Property(definition => definition.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(definition => definition.Key).HasColumnName("key").IsRequired();
        builder.Property(definition => definition.Name).HasColumnName("name").IsRequired();
        builder.Property(definition => definition.Description).HasColumnName("description");
        builder.Property(definition => definition.DataType)
            .HasColumnName("data_type")
            .HasConversion<string>()
            .IsRequired();
        builder.Property(definition => definition.EngineeringUnit).HasColumnName("engineering_unit");
        var enumerationOptions = builder.Property(definition => definition.EnumerationOptions)
            .HasField("_enumerationOptions")
            .HasColumnName("enumeration_options")
            .HasConversion(CatalogValueConversions.ParameterEnumOptionsConverter)
            .HasColumnType("jsonb")
            .IsRequired();
        enumerationOptions.Metadata.SetValueComparer(CatalogValueConversions.ParameterEnumOptionsComparer);
        enumerationOptions.UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Property(definition => definition.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .IsRequired();
        builder.Property(definition => definition.UpdatedAt)
            .HasColumnName("updated_at")
            .HasColumnType("timestamp with time zone")
            .IsRequired();
        builder.HasIndex(definition => definition.Key)
            .IsUnique()
            .HasDatabaseName("ux_parameter_definitions_key");
    }
}

internal sealed class DriveProfileConfiguration : IEntityTypeConfiguration<DriveProfile>
{
    public void Configure(EntityTypeBuilder<DriveProfile> builder)
    {
        builder.ToTable("drive_profiles");
        builder.HasKey(profile => profile.Id).HasName("pk_drive_profiles");
        builder.Property(profile => profile.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(profile => profile.DriveModelId).HasColumnName("drive_model_id").IsRequired();
        builder.Property(profile => profile.Version).HasColumnName("version").IsRequired();
        builder.Property(profile => profile.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .IsRequired();
        builder.Property(profile => profile.DocumentationProvenance)
            .HasColumnName("documentation_provenance")
            .HasConversion(CatalogValueConversions.DatasheetProvenanceConverter)
            .HasColumnType("jsonb");
        builder.Property(profile => profile.ValidationEvidence)
            .HasColumnName("validation_evidence")
            .HasConversion(CatalogValueConversions.HardwareValidationEvidenceConverter)
            .HasColumnType("jsonb");
        builder.Property(profile => profile.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .IsRequired();
        builder.Property(profile => profile.UpdatedAt)
            .HasColumnName("updated_at")
            .HasColumnType("timestamp with time zone")
            .IsRequired();
        builder.HasIndex(profile => new { profile.DriveModelId, profile.Version })
            .IsUnique()
            .HasDatabaseName("ux_drive_profiles_model_version");
        builder.HasOne<DriveModel>()
            .WithMany()
            .HasForeignKey(profile => profile.DriveModelId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_drive_profiles_drive_models_drive_model_id");
        builder.HasMany(profile => profile.Parameters)
            .WithOne()
            .HasForeignKey(parameter => parameter.DriveProfileId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_drive_profile_parameters_drive_profiles_profile_id");
        builder.Navigation(profile => profile.Parameters)
            .HasField("_parameters")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

internal sealed class DriveProfileParameterConfiguration : IEntityTypeConfiguration<DriveProfileParameter>
{
    public void Configure(EntityTypeBuilder<DriveProfileParameter> builder)
    {
        builder.ToTable("drive_profile_parameters");
        builder.HasKey(parameter => parameter.Id).HasName("pk_drive_profile_parameters");
        builder.Property(parameter => parameter.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(parameter => parameter.DriveProfileId).HasColumnName("drive_profile_id").IsRequired();
        builder.Property(parameter => parameter.ParameterDefinitionId)
            .HasColumnName("parameter_definition_id")
            .IsRequired();
        builder.Property(parameter => parameter.MinimumEngineeringValue).HasColumnName("minimum_engineering_value");
        builder.Property(parameter => parameter.MaximumEngineeringValue).HasColumnName("maximum_engineering_value");
        var supportedCodes = builder.Property(parameter => parameter.SupportedEnumerationCodes)
            .HasField("_supportedEnumerationCodes")
            .HasColumnName("supported_enumeration_codes")
            .HasConversion(CatalogValueConversions.StringCollectionConverter)
            .HasColumnType("jsonb")
            .IsRequired();
        supportedCodes.Metadata.SetValueComparer(CatalogValueConversions.StringCollectionComparer);
        supportedCodes.UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Property(parameter => parameter.Notes).HasColumnName("notes");
        builder.Property<ParameterDataType>("_dataType")
            .HasField("_dataType")
            .HasColumnName("parameter_data_type")
            .HasConversion<string>()
            .IsRequired();
        var definedCodes = builder.Property<ReadOnlyCollection<string>>("_definedEnumerationCodes")
            .HasField("_definedEnumerationCodes")
            .HasColumnName("defined_enumeration_codes")
            .HasConversion(CatalogValueConversions.ReadOnlyStringCollectionConverter)
            .HasColumnType("jsonb")
            .IsRequired();
        definedCodes.Metadata.SetValueComparer(CatalogValueConversions.ReadOnlyStringCollectionComparer);
        definedCodes.UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Property(parameter => parameter.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .IsRequired();
        builder.Property(parameter => parameter.UpdatedAt)
            .HasColumnName("updated_at")
            .HasColumnType("timestamp with time zone")
            .IsRequired();
        builder.HasIndex(parameter => new { parameter.DriveProfileId, parameter.ParameterDefinitionId })
            .IsUnique()
            .HasDatabaseName("ux_drive_profile_parameters_profile_definition");
        builder.HasOne<ParameterDefinition>()
            .WithMany()
            .HasForeignKey(parameter => parameter.ParameterDefinitionId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_drive_profile_parameters_parameter_definitions_definition_id");
        builder.HasMany(parameter => parameter.Mappings)
            .WithOne()
            .HasForeignKey(mapping => mapping.DriveProfileParameterId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_register_mappings_drive_profile_parameters_parameter_id");
        builder.Navigation(parameter => parameter.Mappings)
            .HasField("_mappings")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

internal sealed class RegisterMappingConfiguration : IEntityTypeConfiguration<RegisterMapping>
{
    public void Configure(EntityTypeBuilder<RegisterMapping> builder)
    {
        builder.ToTable("register_mappings");
        builder.HasKey(mapping => mapping.Id).HasName("pk_register_mappings");
        builder.Property(mapping => mapping.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(mapping => mapping.DriveProfileParameterId)
            .HasColumnName("drive_profile_parameter_id")
            .IsRequired();
        builder.Property(mapping => mapping.Definition)
            .HasColumnName("definition")
            .HasConversion(CatalogValueConversions.RegisterMappingDefinitionConverter)
            .HasColumnType("jsonb")
            .IsRequired();
        builder.Property(mapping => mapping.FirmwareCompatibility)
            .HasColumnName("firmware_compatibility")
            .HasConversion(CatalogValueConversions.FirmwareCompatibilityConverter)
            .HasColumnType("jsonb")
            .IsRequired();
        builder.Property(mapping => mapping.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .IsRequired();
        builder.Property(mapping => mapping.DatasheetProvenance)
            .HasColumnName("datasheet_provenance")
            .HasConversion(CatalogValueConversions.DatasheetProvenanceConverter)
            .HasColumnType("jsonb");
        builder.Property(mapping => mapping.HardwareValidationEvidence)
            .HasColumnName("hardware_validation_evidence")
            .HasConversion(CatalogValueConversions.HardwareValidationEvidenceConverter)
            .HasColumnType("jsonb");
        builder.Property(mapping => mapping.RejectionReason).HasColumnName("rejection_reason");
        builder.Property(mapping => mapping.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .IsRequired();
        builder.Property(mapping => mapping.UpdatedAt)
            .HasColumnName("updated_at")
            .HasColumnType("timestamp with time zone")
            .IsRequired();
    }
}

internal static class CatalogValueConversions
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public static readonly ValueConverter<IReadOnlyCollection<ParameterEnumOption>, string>
        ParameterEnumOptionsConverter = new(
            options => JsonSerializer.Serialize(options, JsonOptions),
            json => DeserializeParameterEnumOptions(json));

    public static readonly ValueComparer<IReadOnlyCollection<ParameterEnumOption>>
        ParameterEnumOptionsComparer = new(
            (left, right) => left!.SequenceEqual(right!),
            options => options.Aggregate(0, (hash, option) => HashCode.Combine(hash, option.GetHashCode())),
            options => (IReadOnlyCollection<ParameterEnumOption>)Array.AsReadOnly(options.ToArray()));

    public static readonly ValueConverter<IReadOnlyCollection<string>, string>
        StringCollectionConverter = new(
            values => JsonSerializer.Serialize(values, JsonOptions),
            json => DeserializeStringCollection(json));

    public static readonly ValueComparer<IReadOnlyCollection<string>>
        StringCollectionComparer = new(
            (left, right) => left!.SequenceEqual(right!, StringComparer.Ordinal),
            values => values.Aggregate(
                0,
                (hash, value) => HashCode.Combine(hash, StringComparer.Ordinal.GetHashCode(value))),
            values => (IReadOnlyCollection<string>)Array.AsReadOnly(values.ToArray()));

    public static readonly ValueConverter<ReadOnlyCollection<string>, string>
        ReadOnlyStringCollectionConverter = new(
            values => JsonSerializer.Serialize(values, JsonOptions),
            json => DeserializeReadOnlyStringCollection(json));

    public static readonly ValueComparer<ReadOnlyCollection<string>>
        ReadOnlyStringCollectionComparer = new(
            (left, right) => left!.SequenceEqual(right!, StringComparer.Ordinal),
            values => values.Aggregate(
                0,
                (hash, value) => HashCode.Combine(hash, StringComparer.Ordinal.GetHashCode(value))),
            values => Array.AsReadOnly(values.ToArray()));

    public static readonly ValueConverter<DatasheetProvenance?, string>
        DatasheetProvenanceConverter = new(
            provenance => SerializeDatasheetProvenance(provenance),
            json => DeserializeDatasheetProvenance(json));

    public static readonly ValueConverter<HardwareValidationEvidence?, string>
        HardwareValidationEvidenceConverter = new(
            evidence => SerializeHardwareValidationEvidence(evidence),
            json => DeserializeHardwareValidationEvidence(json));

    public static readonly ValueConverter<FirmwareCompatibility, string>
        FirmwareCompatibilityConverter = new(
            compatibility => SerializeFirmwareCompatibility(compatibility),
            json => DeserializeFirmwareCompatibility(json));

    public static readonly ValueConverter<RegisterMappingDefinition, string>
        RegisterMappingDefinitionConverter = new(
            definition => SerializeRegisterMappingDefinition(definition),
            json => DeserializeRegisterMappingDefinition(json));

    private static IReadOnlyCollection<ParameterEnumOption> DeserializeParameterEnumOptions(string json)
    {
        return Array.AsReadOnly(Deserialize<ParameterEnumOption[]>(json));
    }

    private static IReadOnlyCollection<string> DeserializeStringCollection(string json)
    {
        return Array.AsReadOnly(Deserialize<string[]>(json));
    }

    private static ReadOnlyCollection<string> DeserializeReadOnlyStringCollection(string json)
    {
        return Array.AsReadOnly(Deserialize<string[]>(json));
    }

    private static string SerializeDatasheetProvenance(DatasheetProvenance? provenance)
    {
        ArgumentNullException.ThrowIfNull(provenance);
        return JsonSerializer.Serialize(
            new DatasheetProvenanceDocument(
                provenance.DocumentIdentifier,
                provenance.Revision,
                provenance.PageOrSection,
                provenance.Title,
                provenance.Publisher),
            JsonOptions);
    }

    private static DatasheetProvenance DeserializeDatasheetProvenance(string json)
    {
        var document = Deserialize<DatasheetProvenanceDocument>(json);
        return new DatasheetProvenance(
            document.DocumentIdentifier,
            document.Revision,
            document.PageOrSection,
            document.Title,
            document.Publisher);
    }

    private static string SerializeHardwareValidationEvidence(HardwareValidationEvidence? evidence)
    {
        ArgumentNullException.ThrowIfNull(evidence);
        return JsonSerializer.Serialize(
            new HardwareValidationEvidenceDocument(
                evidence.DriveModelId,
                evidence.FirmwareVersion,
                evidence.TransportDescription,
                evidence.ValidatedAt,
                evidence.EvidenceReference),
            JsonOptions);
    }

    private static HardwareValidationEvidence DeserializeHardwareValidationEvidence(string json)
    {
        var document = Deserialize<HardwareValidationEvidenceDocument>(json);
        return new HardwareValidationEvidence(
            document.DriveModelId,
            document.FirmwareVersion,
            document.TransportDescription,
            document.ValidatedAt,
            document.EvidenceReference);
    }

    private static string SerializeFirmwareCompatibility(FirmwareCompatibility compatibility)
    {
        return JsonSerializer.Serialize(
            new FirmwareCompatibilityDocument(
                compatibility.SupportedVersions.ToArray(),
                compatibility.ManufacturerNote),
            JsonOptions);
    }

    private static FirmwareCompatibility DeserializeFirmwareCompatibility(string json)
    {
        var document = Deserialize<FirmwareCompatibilityDocument>(json);
        return new FirmwareCompatibility(document.SupportedVersions, document.ManufacturerNote);
    }

    private static string SerializeRegisterMappingDefinition(RegisterMappingDefinition definition)
    {
        return JsonSerializer.Serialize(
            new RegisterMappingDefinitionDocument(
                definition.Protocol,
                definition.Address,
                definition.FunctionCode,
                definition.RegisterCount,
                definition.RawDataType,
                definition.IsSigned,
                definition.ByteOrder,
                definition.WordOrder,
                definition.Scale,
                definition.Offset,
                definition.EnumerationValueMappings
                    .Select(mapping => new RegisterEnumValueMappingDocument(
                        mapping.RawValue,
                        mapping.ParameterOptionCode))
                    .ToArray()),
            JsonOptions);
    }

    private static RegisterMappingDefinition DeserializeRegisterMappingDefinition(string json)
    {
        var document = Deserialize<RegisterMappingDefinitionDocument>(json);
        return new RegisterMappingDefinition(
            document.Protocol,
            document.Address,
            document.RawDataType,
            document.FunctionCode,
            document.RegisterCount,
            document.IsSigned,
            document.ByteOrder,
            document.WordOrder,
            document.Scale,
            document.Offset,
            document.EnumerationValueMappings
                .Select(mapping => new RegisterEnumValueMapping(
                    mapping.RawValue,
                    mapping.ParameterOptionCode)));
    }

    private static TDocument Deserialize<TDocument>(string json)
    {
        return JsonSerializer.Deserialize<TDocument>(json, JsonOptions)
            ?? throw new JsonException($"{typeof(TDocument).Name} cannot be null.");
    }

    private sealed record DatasheetProvenanceDocument(
        string DocumentIdentifier,
        string Revision,
        string PageOrSection,
        string? Title,
        string? Publisher);

    private sealed record HardwareValidationEvidenceDocument(
        Guid DriveModelId,
        string FirmwareVersion,
        string TransportDescription,
        DateTimeOffset ValidatedAt,
        string? EvidenceReference);

    private sealed record FirmwareCompatibilityDocument(string[] SupportedVersions, string? ManufacturerNote);

    private sealed record RegisterEnumValueMappingDocument(string RawValue, string ParameterOptionCode);

    private sealed record RegisterMappingDefinitionDocument(
        string Protocol,
        string Address,
        int? FunctionCode,
        int? RegisterCount,
        RegisterRawDataType RawDataType,
        bool? IsSigned,
        RegisterByteOrder? ByteOrder,
        RegisterWordOrder? WordOrder,
        decimal? Scale,
        decimal? Offset,
        RegisterEnumValueMappingDocument[] EnumerationValueMappings);
}
