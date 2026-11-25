# VISION Domain Architecture

## Core entities

- **Factory** identifies a physical factory and holds required name and code values.
- **Location** belongs to a factory and supports arbitrary hierarchy depth through an optional parent location ID. Indirect-cycle and cross-factory consistency checks require Application context.
- **Equipment** represents a physical asset such as a motor, pump, panel or compressor.
- **Device** represents communication equipment such as a VFD, PLC, energy meter or sensor.
- **DeviceEquipmentLink** connects devices and equipment as a many-to-many association and stores a relationship type.

Equipment and Device are independent concepts. A link is required to associate them.

## Relationships and validation

Direct location self-parenting is rejected in the Location entity. Indirect cycles and parent/factory consistency require Application validation. Device and Equipment location changes preserve entity identity and do not alter historical measurements.

Duplicate DeviceEquipmentLink records cannot be detected without a collection or persistence context, so duplicate detection belongs in Application. A link rejects empty IDs and a device/equipment pair whose GUIDs are identical.

RelationshipType is a required, descriptive free-form string. VISION does not impose a hardcoded relationship-type list.

## Domain Events

Domain Events are small, immutable, framework-independent records with unique IDs and UTC occurrence timestamps. Device and Equipment raise location-change events containing the affected entity and previous/new location IDs.

Application code dispatches or interprets events. Infrastructure is responsible for reliable persistence of derived audit records. Domain Events are not durable audit logs.

## Separation of concerns

- **Historian:** time-series measurements such as current, voltage, temperature and frequency.
- **Audit Log:** user/system configuration actions and changes, including actor, timestamp, operation, affected entity and relevant before/after values. Audit records must never contain passwords, encryption keys or other secrets.
- **Device Events:** operational notifications reported by equipment or communication infrastructure, such as faults, alarms and communication loss.

## Application Layer

`VISION.Application` coordinates use cases through repository contracts and a Unit of Work; it references Domain only. It owns cross-entity checks that require repository context, including factory existence, parent/location factory consistency, Device-Equipment factory matching, duplicate relationship checks, and validating a destination location before a move.

Repositories expose asynchronous operations and domain entities, not query providers or persistence-specific types. Repository writes are staged until `IUnitOfWork.SaveChangesAsync`; an Infrastructure implementation must commit the unit atomically. Duplicate-link pre-checks provide clear application errors, while Infrastructure must also enforce pair uniqueness to protect against concurrent requests.

Application validation is performed before changing a Device or Equipment or staging a relationship, so rejected operations do not mutate domain state or stage writes. Location hierarchy and other references remain subject to these application-level checks; Domain retains only context-free invariants.
