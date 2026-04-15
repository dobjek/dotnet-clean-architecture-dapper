# .NET Clean Architecture Template (Dapper)

**When you need full SQL control.**

A production-ready .NET 10 Clean Architecture template using **Dapper** for data access, **NanoMediator** for CQRS, **FluentValidation** for input validation, and a custom **ConnectionScope** middleware for per-request transaction management.

This template is the Dapper counterpart to the [EF Core version](https://github.com/dobjek/dotnet-clean-architecture-ef). Use this when you want raw SQL control, maximum query performance, and zero ORM overhead.

---

## Architecture

```
┌────────────────────────────────────────────────┐
│                   API Layer                     │
│  Minimal API Endpoints + IEndpoint Discovery    │
│  DbScopeMiddleware (auto-transaction)           │
├────────────────────────────────────────────────┤
│              Application Layer                  │
│  Commands / Queries (CQRS via NanoMediator)     │
│  Handlers + FluentValidation                    │
│  Result<T> pattern (no exceptions for flow)     │
├────────────────────────────────────────────────┤
│             Infrastructure Layer                │
│  Dapper repositories (raw SQL)                  │
│  NpgsqlConnectionFactory + ConnectionScope      │
│  PostgreSQL via NpgsqlDataSource                │
├────────────────────────────────────────────────┤
│               Domain Layer                      │
│  Entities (POCOs, no ORM attributes)            │
│  Zero dependencies                              │
└────────────────────────────────────────────────┘
```

### Dependency Rules

| Layer          | May Reference                          |
|----------------|----------------------------------------|
| Domain         | Nothing                                |
| Application    | Domain                                 |
| Infrastructure | Application, Domain                    |
| API            | Application, Infrastructure (DI only)  |

---

## Key Patterns

### ConnectionScope

`ConnectionScope` is a lightweight, per-request wrapper around `NpgsqlConnection` and an optional `NpgsqlTransaction`. It implements `IAsyncDisposable` and follows the "complete or rollback" pattern:

```csharp
// Created by DbScopeMiddleware, stored in HttpContext.Items
await using var scope = await ConnectionScope.BeginAsync(dataSource, useTransaction: true);

// ... do work via repositories ...

await scope.CompleteAsync();  // commits transaction
// If CompleteAsync() is never called, DisposeAsync() rolls back
```

This gives you **explicit transaction control** without polluting your repositories with transaction management code.

### DbScopeMiddleware

The middleware automatically determines whether a request needs a transaction based on the HTTP method:

| Method                      | Transaction |
|-----------------------------|-------------|
| GET, HEAD, OPTIONS          | No          |
| POST, PUT, PATCH, DELETE    | Yes         |

On success (no exception), the transaction commits. On failure, the scope disposes and the transaction rolls back. Repositories never need to manage connections or transactions directly.

### CQRS with NanoMediator

Commands and queries are separated using marker interfaces:

```csharp
// Command (write operation) — returns Result<T>
public sealed record CreateProductCommand(string Name, decimal Price) : ICommand<ProductResponse>;

// Query (read operation) — returns Result<T>
public sealed record GetProductByIdQuery(Guid ProductGuid) : IQuery<ProductResponse>;
```

Both flow through a `ValidationBehavior<TRequest, TResponse>` pipeline that runs FluentValidation validators before the handler executes. Invalid requests never reach the handler.

### Result Pattern

Handlers return `Result<T>` instead of throwing exceptions for expected failures:

```csharp
// Success
return Result<ProductResponse>.Success(response);

// Failure (validation, not found, conflict, etc.)
return ResultFactory.NotFound<ProductResponse>("Product", productGuid);
```

The `ApiResultHelper` extension converts `Result<T>` to appropriate HTTP responses:

| ErrorType    | HTTP Status |
|--------------|-------------|
| Validation   | 400         |
| NotFound     | 404         |
| Conflict     | 409         |
| Unauthorized | 401         |
| Forbidden    | 403         |
| Failure      | 500         |

### IEndpoint Auto-Discovery

Endpoints implement `IEndpoint` and are discovered at startup via reflection:

```csharp
public sealed class ProductEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products").WithTags("Products");
        group.MapGet("/", GetAll);
        group.MapPost("/", Create);
    }
}
```

No manual endpoint registration needed. Add a class, implement `IEndpoint`, done.

### Dapper Repositories

Raw SQL with full control. Column aliasing maps snake_case DB columns to PascalCase C# properties:

```csharp
const string sql = """
    SELECT id, product_guid AS ProductGuid, name, category, price, created_at_utc AS CreatedAtUtc
    FROM products
    WHERE product_guid = @ProductGuid
    """;

using var connection = await connectionFactory.CreateConnectionAsync(ct);
return await connection.QuerySingleOrDefaultAsync<Product>(
    new CommandDefinition(sql, new { ProductGuid = productGuid }, cancellationToken: ct));
```

---

## When to Use Dapper vs EF Core

| Criteria                        | Dapper (this template)        | EF Core                        |
|---------------------------------|-------------------------------|--------------------------------|
| Query performance               | Maximum (raw SQL)             | Good (with tuning)             |
| SQL control                     | Full                          | Limited (LINQ translation)     |
| Migration management            | External (Flyway, dbmate)     | Built-in (EF Migrations)       |
| Complex joins / CTEs / window   | Natural                       | Awkward or impossible          |
| Rapid prototyping               | Slower (write SQL)            | Faster (conventions)           |
| Change tracking                 | None (you manage state)       | Automatic                      |
| Learning curve                  | SQL knowledge required        | LINQ knowledge required        |
| Bulk operations                 | Straightforward               | Requires workarounds           |

**Use Dapper when**: you need maximum query performance, complex SQL (CTEs, window functions, lateral joins), or your team prefers SQL over LINQ.

**Use EF Core when**: you want rapid development, automatic change tracking, built-in migrations, and convention-based mapping.

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [PostgreSQL](https://www.postgresql.org/download/) (local or Docker)

### Database Setup

Create the database and products table:

```sql
CREATE DATABASE clean_arch_demo;

\c clean_arch_demo

CREATE TABLE products (
    id              SERIAL PRIMARY KEY,
    product_guid    UUID NOT NULL DEFAULT gen_random_uuid(),
    name            VARCHAR(200) NOT NULL,
    category        VARCHAR(100) NOT NULL,
    price           DECIMAL(18, 2) NOT NULL,
    created_at_utc  TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE UNIQUE INDEX ix_products_guid ON products (product_guid);
```

### Run

```bash
cd src/Api
dotnet run
```

### API Documentation

Open [http://localhost:5000/scalar/v1](http://localhost:5000/scalar/v1) for interactive API docs (Scalar).

### Endpoints

| Method | URL                              | Description             |
|--------|----------------------------------|-------------------------|
| GET    | `/api/products`                  | List all products       |
| GET    | `/api/products/{productGuid}`    | Get product by GUID     |
| POST   | `/api/products`                  | Create a new product    |

### Example: Create a Product

```bash
curl -X POST http://localhost:5000/api/products \
  -H "Content-Type: application/json" \
  -d '{"name": "Wireless Sensor", "category": "Electronics", "price": 49.99}'
```

---

## Project Structure

```
dotnet-clean-architecture-dapper/
├── src/
│   ├── Domain/                          # Entities, value objects, zero dependencies
│   │   └── Entities/
│   │       ├── Product.cs
│   │       └── Category.cs
│   ├── Application/                     # Use cases, CQRS, validation, Result pattern
│   │   ├── Abstractions/
│   │   │   ├── Messaging/               # ICommand<T>, IQuery<T>
│   │   │   └── Data/                    # IDbConnectionFactory, IProductRepository
│   │   ├── Common/
│   │   │   ├── Error/                   # Error, ErrorType, Result<T>, ResultFactory
│   │   │   └── Behaviors/              # ValidationBehavior (pipeline)
│   │   └── Products/                    # Create, GetById, GetAll
│   ├── Infrastructure/                  # Dapper repos, Npgsql, middleware
│   │   ├── Database/                    # NpgsqlConnectionFactory, ConnectionScope
│   │   ├── Middleware/                  # DbScopeMiddleware
│   │   └── Repositories/               # ProductRepository (raw SQL)
│   └── Api/                             # Composition root, endpoints, Scalar
│       ├── Abstractions/                # IEndpoint
│       ├── Extensions/                  # EndpointExtensions, ApiResultHelper
│       └── Endpoints/                   # ProductEndpoints
├── CleanArchitectureDapper.sln
└── README.md
```

---

## Tech Stack

| Component        | Library                                                     |
|------------------|-------------------------------------------------------------|
| Framework        | .NET 10                                                     |
| Data Access      | [Dapper](https://github.com/DapperLib/Dapper) + raw SQL    |
| Database Driver  | [Npgsql](https://www.npgsql.org/) (NpgsqlDataSource)       |
| CQRS / Mediator  | [NanoMediator](https://www.nuget.org/packages/NanoMediator) |
| Validation       | [FluentValidation](https://fluentvalidation.net/)           |
| API Docs         | [Scalar](https://scalar.com/)                               |

---

## License

MIT

---

Built by [Eugene Dobrenko](https://github.com/dobjek)
