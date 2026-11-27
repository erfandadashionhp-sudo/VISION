using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VISION.Domain.Entities;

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
