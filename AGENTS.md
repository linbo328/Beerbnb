# AGENTS.md - BeerBnB

## Overview
A modular monolith application for beer tourism — book boutique brewery accommodations, discover craft beers, and explore brewery tasting rooms. Built with Domain-Driven Design, CQRS, and event-driven architecture.

## Tech Stack
- .NET 10, ASP.NET Core Minimal APIs
- Entity Framework Core 10 with SQL Server 2022 for commands
- Dapper for read-optimized queries
- Wolverine with RabbitMQ transport for messaging
- FluentValidation for command validation
- Swagger for OpenAPI documentation
- xUnit + FluentAssertions for testing
- Observability with OpenTelemetry (tracing), Serilog (structured logging), and Seq
- Authentication via Keycloak (OpenID Connect / JWT Bearer)
- Authorization is handled via custom policies based on claims in the JWT token and stored permissions in the database.

## Project Structure

Shared libraries in `src/Common/`:
- `Beerbnb.Common.Domain` — `AggregateRoot<T>`, `Entity<T>`, `ValueObject`, `Result<T>`, `Error`, `DomainEvent`
- `Beerbnb.Common.Application` — `ICommand`, `IQuery`, handler interfaces, `IEventBus`, behaviors (validation/logging/exception handling)
- `Beerbnb.Common.Infrastructure` — EF Core, Dapper, Wolverine, Quartz, Redis, OpenTelemetry, authentication, authorization
- `Beerbnb.Common.Ingress` — `IEndpoint`, endpoint registration, `ResultExtensions`, API problem details

Each bounded context (domain) follows a 7-project structure:
- `Beerbnb.{Domain}.Domain` — Aggregates, entities, value objects, domain events, repository interfaces
- `Beerbnb.{Domain}.Application` — Commands, queries, handlers, abstractions, DTOs
- `Beerbnb.{Domain}.Infrastructure` — EF Core DbContext, repositories, outbox/inbox jobs, module DI
- `Beerbnb.{Domain}.Integration` — Integration event classes (shared contracts)
- `Beerbnb.{Domain}.Ingress` — API endpoints (Minimal API IEndpoint), integration event handlers
- `Beerbnb.{Domain}.Tests` — Unit tests for the domain
- `Beerbnb.{Domain}.IntegrationTests` — Integration tests for the domain (if needed)


## Architecture Rules
- Domain layer has ZERO external dependencies
- Application layer defines interfaces, Infrastructure implements them
- All state mutations go through commands and aggregate roots, all reads go through queries
- Database access is encapsulated in repositories (commands) backed by EF Core.
- Queries use Dapper directly against the database for optimal performance and control over projections

## Code Conventions

### Naming
- Commands: *Action* + *Entity* + `Command` (e.g. `CreateBookingCommand`)
- Command Validators: *Command* + `Validator` (e.g. `CreateBookingCommandValidator`)
- Command Handlers: *Command* + `Handler` (e.g. `CreateBookingCommandHandler`)
- Queries: `Get` + *Entity* + `Query` (e.g. `GetAvailableRoomsQuery`)
- Query Handlers: *Query* + `Handler` (e.g. `GetAvailableRoomsQueryHandler`)
- Domain Events: *Entity* + *Action* + `DomainEvent` (e.g. `BookingCreatedDomainEvent`)
- Integration Events: *Entity* + *Action* + `IntegrationEvent` (e.g. `BookingCreatedIntegrationEvent`)
- Domain Event Handlers: *DomainEvent* + `Handler` (e.g. `BookingCreatedDomainEventHandler`)
- Integration Event Handlers: *IntegrationEvent* + `Handler` (e.g. `BookingCreatedIntegrationEventHandler`)
- Responses : *Entity* + `Response` (e.g. `BookingResponse`)

### Patterns We Use
- Primary constructors for DI
- Records for commands, queries, and responses
- File-scoped namespaces
- Always pass CancellationToken to async methods


## Validation
- All command validation in FluentValidation validators
