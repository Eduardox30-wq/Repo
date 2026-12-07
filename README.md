# Navillus Construction Management Platform API

## Overview
RESTful API developed in C# (.NET 10) and ASP.NET Core for **Navillus Contracting** to support operational monitoring across construction sites and real-time traceability of field safety and quality inspections.

## Architecture & Technical Highlights
- **Domain-Driven Design (DDD):** Organized into `Construction`, `Inspections`, and `Shared` bounded contexts with `Domain`, `Application`, `Infrastructure`, and `Interfaces` layers.
- **CQRS & Event-Driven Integration:** Implements `Cortex.Mediator` to publish and idempotently handle `SiteInspectionProcessedEvent` inside atomic database transactions.
- **Anti-Corruption Layer (ACL):** Decouples `Inspections` from `Construction` when validating project operational status (`Operational` vs. `OutOfService`).
- **Persistence:** MySQL relational database (`navillus` schema) configured via Entity Framework Core Fluent API, automatic `CreatedAt`/`UpdatedAt` auditing, `snake_case` pluralized table naming conventions, and `UseAsyncSeeding`.
- **Localization:** Supports `Accept-Language` headers for English (`en`, `en-US` default) and Spanish (`es`, `es-PE`).

## Endpoints
- `GET /api/v1/projects` — Retrieves all construction projects with runtime-computed `ProjectStatus` and `IsReadyForWork` evaluation.
- `POST /api/v1/site-inspections` — Registers a new site inspection using strict `"yyyy-MM-dd HH:mm:ss"` timestamps and string enum values (`PASSED`, `FAILED`, `PENDING`).

## Author
- **Eduardo Martín Guillén Chávez** (Student Code: `u202421413`)
