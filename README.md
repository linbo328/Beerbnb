# Beerbnb

*This application is a work in progress.*

A modular monolith application for beer tourism — book boutique brewery accommodations, discover craft beers, and explore brewery tasting rooms. Built with Domain-Driven Design, CQRS, and event-driven architecture.

I manually coded the foundation with my desired aapproach to the core architecture of the application (Beerbnb.Common.*) and example implementation of foundation domains (Beerbnb.Identity and Beerbnb.Notification) to demonstrate how to handle idempotent messaging (command -> handler -> event flow with outbox and inbox), and then relied on AI (ChatGPT Codex and OpenCode + Deepseek) to introduce features by following the patterns established from the foundation.


## Technology Stack

| Category | Technology |
|----------|-----------|
| **Runtime** | .NET 10, C# |
| **Database (Write)** | SQL Server 2022 via Entity Framework Core |
| **Database (Query/Search)** | MongoDB for read-optimized search indexes |
| **Message Bus** | Wolverine with RabbitMQ transport |
| **Message Persistence** | Wolverine SQL Server durability agent (outbox/inbox) |
| **Scheduling** | Quartz.NET for outbox/inbox processing |
| **DI & Decoration** | Scrutor for handler scanning and decorator patterns |
| **Validation** | FluentValidation |
| **Query Side (SQL)** | Dapper for read-optimized queries |
| **Authentication** | Keycloak (OpenID Connect / JWT Bearer) |
| **API Style** | Minimal APIs with `IEndpoint` convention |
| **Observability** | OpenTelemetry (tracing), Serilog (structured logging), Seq |
| **Caching** | Redis (with in-memory fallback) |
| **Containerization** | Docker Compose |
| **Health Checks** | ASP.NET Core Health Checks (SQL Server, Redis, Keycloak) |

## Architecture

### Modular Monolith with Domain-Driven Design

The application is organized into 7 bounded contexts (domains), each with strict boundaries and its own data. Domains communicate exclusively through integration events — never through direct database access or synchronous RPC.

```
┌──────────────┐    Integration Events     ┌──────────────────┐
│   Identity   │────UserRegistered────────▶│ PropertyManagement│
│              │    UserProfileUpdated     │                  │
└──────────────┘                          └────────┬─────────┘
                                                   │
┌──────────────┐                          SiteCreated│
│   Booking    │                                   ▼
│              │                          ┌──────────────────┐
└──────────────┘                          │ BreweryOperations│
                                          │                  │
┌──────────────┐                          └────────┬─────────┘
│   Reviews    │                                   │
│              │    Listing/Brewery                │
└──────────────┘    events cascade         Beer/Brewery events
                     ▼                            ▼
              ┌──────────────────────────────────────┐
              │              Search (MongoDB)         │
              └──────────────────────────────────────┘

┌──────────────┐
│ Notification │──Email──▶ User
└──────────────┘
```

### Bounded Contexts

| Domain | Responsibility | Write Store | Read Store |
|--------|---------------|-------------|------------|
| **Identity** | User registration, authentication, profile management | SQL Server (`users` schema) | Dapper queries |
| **PropertyManagement** | Sites, BnbListings, BnbOwners | SQL Server (`property_management` schema) | — |
| **BreweryOperations** | Breweries, Beers, BeerOfferings, tasting room menus | SQL Server (`brewery_operations` schema) | — |
| **Booking** | Booking lifecycle (create, confirm, cancel, complete) | SQL Server (`bookings` schema) | — |
| **Reviews** | Bnb reviews and brewery reviews with ratings | SQL Server (`reviews` schema) | Dapper queries |
| **Notification** | Welcome emails, notification audit trail | SQL Server (`notification` schema) | — |
| **Search** | Full-text search for Bnbs and Breweries by location or beer | — | MongoDB (`search_documents` collection) |

### CQRS Pattern

Each domain follows **Command Query Responsibility Segregation**:

- **Commands** (`ICommand`, `ICommand<TResponse>`) modify state via domain aggregates
- **Queries** (`IQuery<TResponse>`) read state via Dapper (SQL) or MongoDB driver
- **Command Handlers** implement `ICommandHandler<T>` and are discovered by Scrutor
- **Query Handlers** implement `IQueryHandler<T, R>` and are discovered by Scrutor
- Commands and queries are dispatched directly via handler injection (no MediatR)

```
 HTTP Request
      │
      ▼
  Ingress (Minimal API, IEndpoint)
      │
      ▼
  ICommandHandler<T>  /  IQueryHandler<T,R>
      │                        │
      ▼                        ▼
  Domain Aggregate      Dapper / MongoDB
      │
      ▼
  EF Core DbContext (SQL Server)
```

### Event-Driven Communication

Integration events flow through Wolverine with RabbitMQ transport and SQL Server durability:

```
Domain Event raised by Aggregate
      │
      ▼
InsertOutboxMessagesInterceptor (EF Core SaveChanges interceptor)
  → Writes to {schema}.outbox_messages in same DB transaction
      │
      ▼
Quartz ProcessOutboxJob (polls outbox)
  → Finds IDomainEventHandler via DomainEventHandlersFactory
  → Invokes handler (deduplicated via IdempotentDomainEventHandler)
      │
      ▼
Domain Event Handler publishes IntegrationEvent via IEventBus
      │
      ▼
Wolverine IMessageBus → RabbitMQ → Target domain
      │
      ▼
Target domain: IntegrationEventConsumer (Wolverine handler)
  → Writes to {schema}.inbox_messages
      │
      ▼
Quartz ProcessInboxJob (polls inbox)
  → Finds IIntegrationEventHandler via IntegrationEventHandlersFactory
  → Invokes handler (deduplicated via IdempotentIntegrationEventHandler)
      │
      ▼
Business logic executed in target domain
```

### Project Structure per Domain

Each bounded context follows a 5-project structure:

```
src/Contexts/{Domain}/
├── Beerbnb.{Domain}.Domain/          Aggregates, entities, value objects, domain events, repository interfaces
├── Beerbnb.{Domain}.Application/     Commands, queries, handlers, abstractions, DTOs
├── Beerbnb.{Domain}.Infrastructure/  EF Core DbContext, repositories, outbox/inbox jobs, module DI
├── Beerbnb.{Domain}.Integration/     Integration event classes (shared contracts)
└── Beerbnb.{Domain}.Ingress/         API endpoints (Minimal API IEndpoint), integration event handlers
```

Shared libraries in `src/Common/`:
- `Beerbnb.Common.Domain` — `AggregateRoot<T>`, `Entity<T>`, `ValueObject`, `Result<T>`, `Error`, `DomainEvent`
- `Beerbnb.Common.Application` — `ICommand`, `IQuery`, handler interfaces, `IEventBus`, behaviors (validation/logging/exception handling)
- `Beerbnb.Common.Infrastructure` — EF Core, Dapper, Wolverine, Quartz, Redis, OpenTelemetry, authentication, authorization
- `Beerbnb.Common.Ingress` — `IEndpoint`, endpoint registration, `ResultExtensions`, API problem details

### Key Design Decisions

| Decision | Rationale |
|----------|-----------|
| **Modular monolith over microservices** | Simpler deployment, shared process (no serialization overhead), domain boundaries enforced at code level |
| **Custom outbox/inbox over Wolverine built-in** | Full control over schema per domain, Quartz-based polling, idempotency via consumer tables |
| **No MediatR** | Direct handler injection is simpler, more explicit, and avoids magic dispatch |
| **Dapper for queries** | Raw SQL gives full control over projections, avoids EF Core overhead for reads |
| **MongoDB for search** | Document model fits denormalized search indexes, supports text search and geo-queries |
| **Static handler classes for Wolverine** | Wolverine discovers `public static class` handlers with `Handle(T)` methods — no marker interfaces needed |
| **Instance handler classes for outbox/inbox** | `DomainEventHandler<T>` and `IntegrationEventHandler<T>` base classes enable `ProcessOutboxJob`/`ProcessInboxJob` to resolve handlers from DI via `DomainEventHandlersFactory`/`IntegrationEventHandlersFactory` |

## Getting Started

### Prerequisites

- .NET 10 SDK
- Docker Desktop

### Run the Application

```bash
# Start infrastructure (SQL Server, RabbitMQ, Redis, Keycloak, MongoDB, Seq)
docker compose up -d

# Apply database migrations and start the API
dotnet run --project src/Api/Beerbnb.Api

# Seed test data (development only)
curl -X POST http://localhost:5000/dev/seed
```

### Infrastructure Services

| Service | Port | Credentials |
|---------|------|-------------|
| SQL Server | 1433 | `sa` / `Beerbnb(!)Dev` |
| RabbitMQ | 5672 (AMQP), 15672 (Management UI) | `guest` / `guest` |
| Redis | 6379 | — |
| Keycloak | 8080 | Admin: `admin` / `admin` |
| MongoDB | 27017 | `admin` / `admin` |
| Seq (logging) | 5341 | — |
| Papercut SMTP | 2525 | — |

### API Endpoints

| Domain | Sample Endpoints |
|--------|-----------------|
| Identity | `POST /users/register`, `POST /users/login`, `GET /users/profile`, `PUT /users/profile` |
| PropertyManagement | `POST /sites`, `PUT /sites/{id}`, `POST /listings`, `PUT /listings/{id}/price` |
| BreweryOperations | `POST /breweries`, `POST /beers`, `POST /breweries/{id}/beers` |
| Booking | `POST /bookings`, `PUT /bookings/{id}/confirm`, `PUT /bookings/{id}/cancel` |
| Reviews | `POST /reviews/bnb`, `POST /reviews/brewery`, `GET /reviews/{id}` |
| Search | `GET /search?q=&city=&type=&page=&pageSize=` |
| Development | `POST /dev/seed` (seed test data) |
| Health | `GET /health` |
