# VISION — Software Architecture

**Document status:** Initial Architecture  
**Version:** 1.0

---

## 1. Product Overview

VISION is an on-premise industrial monitoring platform designed to collect, process, store, and visualize industrial equipment data.

The initial focus is monitoring Variable Frequency Drives (VFDs).

Future capabilities may include:

- Energy meters
- PLCs and industrial sensors
- Industrial data collection
- Historical data analysis
- Alarms and notifications
- Energy and process analytics
- Predictive maintenance
- Advanced industrial monitoring

The system is designed for industrial environments where reliability, data accuracy, security, and long-term maintainability are essential.

## 2. Deployment Architecture

VISION is primarily designed for on-premise deployment.

The application runs on a local industrial server or computer connected to the factory network.

Users access the platform through a web browser on the local network.

Factory data remains local by default.

External cloud services are not required for the initial system.

## 3. Technology Stack

### Backend
- C#
- .NET 10 LTS
- ASP.NET Core Web API
- .NET Worker Services

### Frontend
- React
- TypeScript
- Vite

### Database
- PostgreSQL

### Infrastructure
- Docker Compose
- Serilog
- SignalR when required

Additional technologies must be introduced only when there is a clear technical need.

## 4. High-Level Architecture

VISION initially follows a modular monolith architecture with a separate background data collection process.

Main components:

### VISION.Web
Responsible for the user interface.

Responsibilities:
- Dashboard
- Device management
- Live monitoring
- Historical charts
- Alarm visualization
- Configuration interfaces

### VISION.Api
Responsible for HTTP communication between the frontend and backend.

Responsibilities:
- API endpoints
- Authentication and authorization
- Request validation
- Application service coordination

### VISION.Application
Contains application use cases and interfaces.

Responsibilities:
- Device management operations
- Monitoring workflows
- Data access contracts
- Application-level business operations

### VISION.Domain
Contains core business models and domain rules.

Responsibilities:
- Device concepts
- Device models and profiles
- Measurements
- Communication states
- Domain validation

### VISION.Infrastructure
Contains technical implementations.

Responsibilities:
- Database access
- Persistence
- External integrations
- Technical implementations of application interfaces

### VISION.Collector
Responsible for background industrial data collection.

Responsibilities:
- Device communication
- Polling
- Data acquisition
- Communication recovery
- Data quality handling
- Sending collected measurements to the application infrastructure

## 5. Industrial Communication Architecture

Initial communication protocols:

- Modbus RTU over RS-485
- Modbus TCP over Ethernet

The communication architecture must separate three concepts:

### Protocol Driver
Implements communication with devices using a specific protocol.

### Device Profile
Defines the technical characteristics of a specific device model.

A profile may contain:

- Register addresses
- Data types
- Scaling
- Units
- Parameter definitions
- Status and fault codes
- Communication settings
- Supported firmware versions

### Physical Device
Represents an actual device installed in a factory.

It contains its identity, location, connection settings, selected device profile, and monitoring configuration.

Different device models must never be assumed to share identical register maps.

All register information must be verified against reliable manufacturer documentation.

## 6. Data Collection Flow

The intended data flow is:

1. The Collector loads the configured devices.
2. Each device is associated with a verified device profile.
3. The appropriate protocol driver establishes communication.
4. The Collector reads the required parameters.
5. Received values are decoded and scaled using the device profile.
6. Data quality and timestamps are assigned.
7. Valid measurements are passed to the application infrastructure.
8. Measurements are stored for current monitoring and historical analysis.
9. The API provides data to the frontend.
10. The frontend displays device status, values, and trends.

Communication failures must be recorded separately from valid measurements.

## 7. Initial Monitoring Scope

The first version is strictly READ-ONLY.

The system may read device parameters and operating information.

It must not:

- Change drive parameters
- Start or stop motors
- Change operating frequency
- Send control commands
- Modify PLC programs

Future control functionality requires a separate safety and security architecture and explicit approval.

## 8. Data and Reliability Requirements

The system must eventually support:

- Multiple factories and devices
- Configurable polling intervals
- Communication timeouts
- Retry and reconnect mechanisms
- Concurrent device polling
- Measurement timestamps
- Data quality indicators
- Historical data storage
- Device communication logs
- System and application logs
- Backup and restore

One unavailable device must not interrupt monitoring of other devices.

## 9. Security Requirements

- On-premise operation by default
- No unnecessary external data transfer
- Secure credential storage
- Authentication and authorization
- Least-privilege access
- Audit logging for important operations
- Network segmentation
- No direct exposure of Modbus to the internet

Licensing must never stop industrial processes or destroy customer data.

## 10. Frontend Design Direction

VISION uses a professional industrial monitoring visual identity.

Design characteristics:

- Dark navy and near-black foundation
- Electric blue and cyan accents
- Subtle glassmorphism
- Modern editorial layout
- Restrained futuristic appearance
- Strong readability and contrast
- Clear industrial status indicators

The interface must prioritize operational clarity over decorative effects.

## 11. Development Strategy

Development is divided into phases.

### Phase 0 — Foundation
- Repository setup
- Solution structure
- Development environment
- Architecture documentation
- Copilot instructions

### Phase 1 — Core Models
- Device
- Device model
- Device profile
- Factory and device organization
- Communication configuration

### Phase 2 — Communication
- Modbus RTU
- Modbus TCP
- Device simulators
- Initial verified device profiles
- Hardware testing

### Phase 3 — Data Collection
- Polling engine
- Concurrent collection
- Error handling
- Data quality
- Historical storage

### Phase 4 — Monitoring Interface
- Dashboard
- Live values
- Device status
- Historical charts
- Logs and alarms

### Phase 5 — Device Expansion
- Additional VFD models
- Energy meters
- PLCs
- Additional protocols when justified

### Phase 6 — Deployment
- On-premise packaging
- Docker Compose
- Backup and restore
- Licensing
- Installation and maintenance procedures

Advanced analytics and AI are future capabilities, not requirements for the initial release.

## 12. Architectural Change Policy

The architecture should evolve based on actual product requirements.

Major changes require explicit review.

Avoid premature:
- Microservices
- Kubernetes
- Distributed messaging systems
- Complex cloud dependencies
- Unnecessary abstractions

Maintain modularity without introducing unnecessary complexity.

---

**VISION — Industrial Monitoring Platform**

## Project Documentation Maintenance

- After any meaningful change to architecture, Domain, Application, Infrastructure, API, Collector, or Frontend, update the related documentation in the same task.
- Record settled architectural decisions in `docs/architecture.md`.
- Keep `docs/project-context.md` aligned with the actual implementation, completed capabilities, layer responsibilities, and known limitations.
- Keep `docs/progress.md` aligned with completed milestones, tests actually executed, current Git state, and the exact next step.
- Report or record only test results that were actually run and observed.
- Never describe planned, proposed, partial, or unpersisted functionality as completed.
- Reconcile documentation with the code and actual Git state; preserve pre-existing user changes.
- Do not defer relevant documentation changes until the end of a milestone; make them alongside the implementation change.
- Documentation work must not be used to expand or alter code, architecture, or task scope.