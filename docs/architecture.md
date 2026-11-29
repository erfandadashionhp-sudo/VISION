# VISION Architecture

## Deployment boundary

VISION's deployment target is a local-first industrial monitoring application. Each factory installation is intended to run its own API, Collector and PostgreSQL database on the site's network; equipment data remains local, and normal operation must not require cloud services. This complete runtime is not yet implemented: Compose currently provisions PostgreSQL, the API has no VISION business endpoints, and the Collector worker is a placeholder.

The future central ecosystem is a separate boundary. Customer account management, licensing, remote fleet operations and synchronization are not implemented. Local IDs are application-generated GUIDs and do not depend on a server hostname or database sequence; a future integration can exchange stable IDs through explicit APIs without sharing installation databases.

## Ownership and domain model

The current ownership hierarchy is:

```text
Customer
└── Factory
    └── Location (arbitrarily nested within the same factory)
        ├── Equipment
        └── Device
            └── DeviceEquipmentLink ── Equipment
```

- **Customer** is the local persisted owner of factory installations. It is not a cloud identity, user account, or authentication principal.
- **Factory** belongs to exactly one Customer.
- **Location** belongs to a Factory; its optional parent must be in that same Factory.
- **Equipment** is a physical asset such as a motor or pump.
- **Device** is a communication endpoint such as a VFD, PLC, meter, or sensor. Devices and Equipment are independent concepts.
- **DeviceEquipmentLink** represents the many-to-many relationship. It carries the owning Factory ID so database composite foreign keys can enforce that both ends belong to the same Factory.

Domain entities own their validation and state changes; persistence and navigation properties remain outside Domain. The Customer hierarchy is a breaking source-level change for Factory construction: all factories must now be created with a Customer ID. There was no prior Infrastructure implementation or database migration, so no populated database needs a compatibility backfill; the new initial migration creates the schema from scratch.

### Drive Model and Parameter Catalog foundation

The current working tree contains a Domain/Application foundation for reusable drive catalog data. It is not persisted yet; the existing Infrastructure model, PostgreSQL schema and initial migration do not include these catalog types.

```text
Manufacturer
└── DriveModel
    └── DriveProfile (versioned)
        └── DriveProfileParameter ── ParameterDefinition
            └── RegisterMapping(s)
```

- `Manufacturer` and `DriveModel` describe reusable manufacturer/model identities. A physical `Device` is separate and is not the owner of model parameter definitions.
- `DriveProfile` belongs to one `DriveModel` and has a version and lifecycle: `Draft`, `Review`, `Documented`, `HardwareValidated`, `Deprecated`, `Retired`. Profile content can only be edited while Draft. Documentation requires every associated parameter to have at least one mapping and every included mapping to be Documented or HardwareVerified. HardwareValidated requires each included mapping to be HardwareVerified and evidence bound to the same `DriveModelId`.
- `ParameterDefinition` holds protocol-independent meaning: stable key, name, optional description, data type, engineering unit where applicable, and semantic enumeration options. Model-specific engineering bounds, supported enum options and notes belong to the profile association.
- `RegisterMappingDefinition` holds protocol-specific read mapping data: protocol identifier, address, optional function code/register count, raw data type, signedness, byte/word order, scale, offset and explicit raw-to-semantic enum values where applicable. It is not a Modbus driver or decoder.
- Mappings retain firmware compatibility as exact, explicit identifiers; unknown, empty or unlisted firmware is not compatible. A manufacturer note does not establish a compatibility rule. Datasheet provenance retains document identifier, revision and page/section. Hardware evidence records canonical `DriveModelId`, firmware, transport and validation time.
- Mapping statuses are `Draft`, `Documented`, `HardwareVerified`, `Rejected` and `Deprecated`. Only documented/verified mappings on a Documented/HardwareValidated profile, with an exact compatible firmware and a supported protocol, are eligible according to the Domain predicate. This is not a Collector or acquisition implementation.
- Catalog identity strings are trimmed and compared ordinally (case-sensitive). Repository duplicate checks are in Application; database uniqueness and concurrency guarantees are pending persistence work.

## Application validation

`VISION.Application` coordinates use cases through asynchronous repository contracts and a Unit of Work. In addition to Customer/Factory/Location ownership checks and duplicate Device-Equipment link checks, it has catalog services and repository contracts for Manufacturer, DriveModel, DriveProfile, profile-parameter associations, ParameterDefinition and RegisterMapping. Catalog operations go through the `DriveProfile` aggregate so its Domain invariants apply; Application performs existence and duplicate checks. These repository contracts have no Infrastructure implementations yet.

Factory-scoped retrieval is provided for customer ownership boundaries. Without authentication or an actor/tenant context, these services do not implement user authorization; API access control remains a future concern. Database constraints independently prevent cross-factory references even when data bypasses Application services.

Indirect Location hierarchy cycles require Application-level traversal. Direct self-parenting is rejected in Domain and by a database check constraint.

## Persistence

`VISION.Infrastructure` uses EF Core 10 and Npgsql. `VisionDbContext` maps domain entities with Fluent API configurations; no EF or provider dependency is added to Domain or Application. Repositories share the scoped DbContext and `SaveChangesAsync` is the Unit of Work boundary; EF wraps each save in a database transaction.

The initial PostgreSQL schema contains `customers`, `factories`, `locations`, `equipment`, `devices`, and `device_equipment_links`. GUID primary keys are client-generated and stable across database/server replacement. Important integrity rules include:

- Customer code unique; Factory code unique within a Customer.
- Location code, Equipment tag, and Device identifier unique within a Factory.
- Device-Equipment pairs unique.
- Composite foreign keys enforce same-Factory parent Locations, Device/Equipment Locations, and both ends of a Device-Equipment link.
- Foreign keys use `RESTRICT`; there are no deletion workflows.
- Application updates preserve entity identity and CreatedAt. Domain Events are transient and are not persisted by this schema.

The catalog foundation is not included in `VisionDbContext`, repository implementations, the PostgreSQL schema, or any migration. Do not treat the catalog repository interfaces as working persistence; a separate Infrastructure design and migration milestone is still required.

The migration is `InitialPostgresSchema`. The Infrastructure project includes a design-time DbContext factory. Its fallback connection string is a local, non-secret placeholder used only to construct migrations; runtime configuration must be supplied through `ConnectionStrings__VisionDatabase`.

### Local PostgreSQL development

Copy `.env.example` to `.env`, replace the placeholder password with a local-only value, and start PostgreSQL:

```powershell
Copy-Item .env.example .env
docker compose up -d --wait
```

Compose binds the configurable PostgreSQL port to `127.0.0.1` only and persists data in the `vision-postgres-data` named volume. The sample `.env` values are not real credentials and must not be used in production. To run the application locally, set the runtime connection string in the process environment, matching any customized `.env` values:

```powershell
$env:ConnectionStrings__VisionDatabase = "Host=localhost;Port=5432;Database=vision;Username=vision_dev;Password=<your-local-password>"
```

Apply the schema (the repository pins the EF CLI tool in `.config/dotnet-tools.json`):

```powershell
dotnet tool restore
dotnet ef database update --project src\VISION.Infrastructure\VISION.Infrastructure.csproj --startup-project src\VISION.Infrastructure\VISION.Infrastructure.csproj
```

Create future migrations with:

```powershell
dotnet ef migrations add <MigrationName> --project src\VISION.Infrastructure\VISION.Infrastructure.csproj --startup-project src\VISION.Infrastructure\VISION.Infrastructure.csproj --output-dir Persistence\Migrations
```

## Acquisition, history, and operational records

Physical Device configuration is separate from future **Data Collection Policies**, which will define what and how often the Collector reads. The current Domain predicate for mapping eligibility is a guard only; policy management, actual data acquisition and Modbus communication are not implemented.

The future **Historian** stores time-series measurements such as current, voltage, temperature, and frequency. It is separate from the current configuration database and is not implemented in this milestone.

**Device Events** are operational events reported by equipment or communication infrastructure, such as faults, alarms, and communication loss. **Domain Events** are in-memory notifications of successful domain state changes; they are not durable Audit Logs. Application may handle domain events, while a future Infrastructure audit implementation must persist user/system actions reliably, record actor/time/operation/entity and relevant before/after values, and never include passwords, encryption keys, or other secrets.

## Projects

- `VISION.Domain`: customer/factory/device organization, the unpersisted Manufacturer/DriveModel/Profile/Parameter Catalog foundation, validation and framework-independent domain events.
- `VISION.Application`: use cases and repository contracts for existing persisted entities and the unpersisted catalog foundation, cross-entity validation and Unit of Work.
- `VISION.Infrastructure`: PostgreSQL persistence, repositories, dependency-injection registration and EF migrations.
- `VISION.Api`: HTTP boundary; database connection configuration is supplied externally.
- `VISION.Collector`: separate worker boundary; industrial protocol implementation is out of scope.

The architecture remains a modular monolith with a separate Collector process. The Drive Model and Parameter Catalog currently stop at Domain/Application contracts. Catalog persistence, cloud synchronization, authentication, licensing, Historian storage and real Modbus acquisition remain unimplemented.
