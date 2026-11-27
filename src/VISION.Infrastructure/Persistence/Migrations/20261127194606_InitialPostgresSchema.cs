using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VISION.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialPostgresSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "customers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_customers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "factories",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    customer_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_factories", x => x.id);
                    table.ForeignKey(
                        name: "fk_factories_customers_customer_id",
                        column: x => x.customer_id,
                        principalTable: "customers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "locations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    factory_id = table.Column<Guid>(type: "uuid", nullable: false),
                    parent_location_id = table.Column<Guid>(type: "uuid", nullable: true),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_locations", x => x.id);
                    table.UniqueConstraint("ak_locations_id_factory_id", x => new { x.id, x.factory_id });
                    table.CheckConstraint("ck_locations_not_own_parent", "parent_location_id IS NULL OR parent_location_id <> id");
                    table.ForeignKey(
                        name: "fk_locations_factories_factory_id",
                        column: x => x.factory_id,
                        principalTable: "factories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_locations_parent_same_factory",
                        columns: x => new { x.parent_location_id, x.factory_id },
                        principalTable: "locations",
                        principalColumns: new[] { "id", "factory_id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "devices",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    factory_id = table.Column<Guid>(type: "uuid", nullable: false),
                    location_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    identifier = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_devices", x => x.id);
                    table.UniqueConstraint("ak_devices_id_factory_id", x => new { x.id, x.factory_id });
                    table.ForeignKey(
                        name: "fk_devices_factories_factory_id",
                        column: x => x.factory_id,
                        principalTable: "factories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_devices_locations_same_factory",
                        columns: x => new { x.location_id, x.factory_id },
                        principalTable: "locations",
                        principalColumns: new[] { "id", "factory_id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "equipment",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    factory_id = table.Column<Guid>(type: "uuid", nullable: false),
                    location_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    tag = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_equipment", x => x.id);
                    table.UniqueConstraint("ak_equipment_id_factory_id", x => new { x.id, x.factory_id });
                    table.ForeignKey(
                        name: "fk_equipment_factories_factory_id",
                        column: x => x.factory_id,
                        principalTable: "factories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_equipment_locations_same_factory",
                        columns: x => new { x.location_id, x.factory_id },
                        principalTable: "locations",
                        principalColumns: new[] { "id", "factory_id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "device_equipment_links",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    factory_id = table.Column<Guid>(type: "uuid", nullable: false),
                    device_id = table.Column<Guid>(type: "uuid", nullable: false),
                    equipment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    relationship_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_device_equipment_links", x => x.id);
                    table.ForeignKey(
                        name: "fk_device_equipment_links_devices_same_factory",
                        columns: x => new { x.device_id, x.factory_id },
                        principalTable: "devices",
                        principalColumns: new[] { "id", "factory_id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_device_equipment_links_equipment_same_factory",
                        columns: x => new { x.equipment_id, x.factory_id },
                        principalTable: "equipment",
                        principalColumns: new[] { "id", "factory_id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_device_equipment_links_factories_factory_id",
                        column: x => x.factory_id,
                        principalTable: "factories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ux_customers_code",
                table: "customers",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_device_equipment_links_device_id_factory_id",
                table: "device_equipment_links",
                columns: new[] { "device_id", "factory_id" });

            migrationBuilder.CreateIndex(
                name: "IX_device_equipment_links_equipment_id_factory_id",
                table: "device_equipment_links",
                columns: new[] { "equipment_id", "factory_id" });

            migrationBuilder.CreateIndex(
                name: "ix_device_equipment_links_factory_id",
                table: "device_equipment_links",
                column: "factory_id");

            migrationBuilder.CreateIndex(
                name: "ux_device_equipment_links_device_equipment",
                table: "device_equipment_links",
                columns: new[] { "device_id", "equipment_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_devices_location_id_factory_id",
                table: "devices",
                columns: new[] { "location_id", "factory_id" });

            migrationBuilder.CreateIndex(
                name: "ux_devices_factory_identifier",
                table: "devices",
                columns: new[] { "factory_id", "identifier" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_equipment_location_id_factory_id",
                table: "equipment",
                columns: new[] { "location_id", "factory_id" });

            migrationBuilder.CreateIndex(
                name: "ux_equipment_factory_tag",
                table: "equipment",
                columns: new[] { "factory_id", "tag" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_factories_customer_code",
                table: "factories",
                columns: new[] { "customer_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_locations_parent_location_id_factory_id",
                table: "locations",
                columns: new[] { "parent_location_id", "factory_id" });

            migrationBuilder.CreateIndex(
                name: "ux_locations_factory_code",
                table: "locations",
                columns: new[] { "factory_id", "code" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "device_equipment_links");

            migrationBuilder.DropTable(
                name: "devices");

            migrationBuilder.DropTable(
                name: "equipment");

            migrationBuilder.DropTable(
                name: "locations");

            migrationBuilder.DropTable(
                name: "factories");

            migrationBuilder.DropTable(
                name: "customers");
        }
    }
}
