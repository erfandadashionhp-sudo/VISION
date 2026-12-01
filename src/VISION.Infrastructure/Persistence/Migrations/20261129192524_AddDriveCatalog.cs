using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VISION.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDriveCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "manufacturers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_manufacturers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "parameter_definitions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    key = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    data_type = table.Column<string>(type: "text", nullable: false),
                    engineering_unit = table.Column<string>(type: "text", nullable: true),
                    enumeration_options = table.Column<string>(type: "jsonb", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_parameter_definitions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "drive_models",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    manufacturer_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_drive_models", x => x.id);
                    table.ForeignKey(
                        name: "fk_drive_models_manufacturers_manufacturer_id",
                        column: x => x.manufacturer_id,
                        principalTable: "manufacturers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "drive_profiles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    drive_model_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    documentation_provenance = table.Column<string>(type: "jsonb", nullable: true),
                    validation_evidence = table.Column<string>(type: "jsonb", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_drive_profiles", x => x.id);
                    table.ForeignKey(
                        name: "fk_drive_profiles_drive_models_drive_model_id",
                        column: x => x.drive_model_id,
                        principalTable: "drive_models",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "drive_profile_parameters",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    drive_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    parameter_definition_id = table.Column<Guid>(type: "uuid", nullable: false),
                    minimum_engineering_value = table.Column<decimal>(type: "numeric", nullable: true),
                    maximum_engineering_value = table.Column<decimal>(type: "numeric", nullable: true),
                    supported_enumeration_codes = table.Column<string>(type: "jsonb", nullable: false),
                    notes = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    parameter_data_type = table.Column<string>(type: "text", nullable: false),
                    defined_enumeration_codes = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_drive_profile_parameters", x => x.id);
                    table.ForeignKey(
                        name: "fk_drive_profile_parameters_drive_profiles_profile_id",
                        column: x => x.drive_profile_id,
                        principalTable: "drive_profiles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_drive_profile_parameters_parameter_definitions_definition_id",
                        column: x => x.parameter_definition_id,
                        principalTable: "parameter_definitions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "register_mappings",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    drive_profile_parameter_id = table.Column<Guid>(type: "uuid", nullable: false),
                    definition = table.Column<string>(type: "jsonb", nullable: false),
                    firmware_compatibility = table.Column<string>(type: "jsonb", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    datasheet_provenance = table.Column<string>(type: "jsonb", nullable: true),
                    hardware_validation_evidence = table.Column<string>(type: "jsonb", nullable: true),
                    rejection_reason = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_register_mappings", x => x.id);
                    table.ForeignKey(
                        name: "fk_register_mappings_drive_profile_parameters_parameter_id",
                        column: x => x.drive_profile_parameter_id,
                        principalTable: "drive_profile_parameters",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ux_drive_models_manufacturer_code",
                table: "drive_models",
                columns: new[] { "manufacturer_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_drive_profile_parameters_parameter_definition_id",
                table: "drive_profile_parameters",
                column: "parameter_definition_id");

            migrationBuilder.CreateIndex(
                name: "ux_drive_profile_parameters_profile_definition",
                table: "drive_profile_parameters",
                columns: new[] { "drive_profile_id", "parameter_definition_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_drive_profiles_model_version",
                table: "drive_profiles",
                columns: new[] { "drive_model_id", "version" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_manufacturers_code",
                table: "manufacturers",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_parameter_definitions_key",
                table: "parameter_definitions",
                column: "key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_register_mappings_drive_profile_parameter_id",
                table: "register_mappings",
                column: "drive_profile_parameter_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "register_mappings");

            migrationBuilder.DropTable(
                name: "drive_profile_parameters");

            migrationBuilder.DropTable(
                name: "drive_profiles");

            migrationBuilder.DropTable(
                name: "parameter_definitions");

            migrationBuilder.DropTable(
                name: "drive_models");

            migrationBuilder.DropTable(
                name: "manufacturers");
        }
    }
}
