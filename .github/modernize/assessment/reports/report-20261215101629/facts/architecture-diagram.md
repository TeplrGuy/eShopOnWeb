# Architecture Diagram

eShopOnWeb is a .NET e-commerce application with a server-rendered storefront, a hosted Blazor administration client, and a separate catalog/authentication API. The Web and API applications share application and infrastructure libraries and persist to SQL Server databases.

## Application Architecture

```mermaid
flowchart TD
    subgraph Client["Client Layer"]
        Browser["Customer or Admin Browser"]
    end
    subgraph Presentation["Presentation Layer"]
        Web["Web MVC and Razor App"]
        Blazor["Hosted Blazor Admin"]
        Api["Public API"]
    end
    subgraph Core["Application Layer"]
        Services["ApplicationCore Services and Specifications"]
        Repositories["Repository Interfaces"]
    end
    subgraph Data["Infrastructure Layer"]
        Ef["Entity Framework Core"]
        CatalogDb[("Catalog SQL Database")]
        IdentityDb[("Identity SQL Database")]
    end
    subgraph External["External Configuration"]
        KeyVault["Azure Key Vault in production Web environment"]
    end

    Browser -->|"storefront and administration requests"| Web
    Web -->|"serves"| Blazor
    Blazor -->|"catalog API HTTP requests"| Api
    Web -->|"in-process business operations"| Services
    Api -->|"catalog and authentication operations"| Services
    Services -->|"queries and commands"| Repositories
    Repositories -->|"implemented by Infrastructure"| Ef
    Ef -->|"catalog persistence"| CatalogDb
    Ef -->|"user and identity persistence"| IdentityDb
    Web -->|"loads production connection settings"| KeyVault
```

### Technology Stack Summary

| Layer | Technology | Version | Purpose |
|---|---|---:|---|
| Runtime | .NET / ASP.NET Core | .NET 8; ASP.NET Core 8.0.2 | Web and API hosting |
| Presentation | ASP.NET Core MVC, Razor Pages, hosted Blazor WebAssembly | .NET 8 | Storefront, account pages, and administration |
| API | Minimal API endpoints and ASP.NET Core endpoint handlers | .NET 8 | Catalog and authentication contracts |
| Application | Ardalis.Specification, MediatR | 7.0.0, 12.0.1 | Business services, query specifications, and request handling |
| Persistence | Entity Framework Core | 8.0.2 | SQL Server and in-memory persistence |
| Identity | ASP.NET Core Identity and JWT authentication | 8.0.2 / JWT 7.3.1 | User management, cookies, and API tokens |
| Database | SQL Server / Azure SQL Edge in Compose | SQL Server; Azure SQL Edge image | Catalog and identity storage |
| Configuration | ASP.NET Core configuration and Azure Key Vault | Azure.Identity 1.10.4 | Environment configuration and production secrets |

### Data Storage & External Services

The application uses separate catalog and identity `DbContext` instances, which can use SQL Server or in-memory databases. Local configuration targets SQL Server LocalDB; Docker Compose uses an Azure SQL Edge container. In the Web production path, database connection settings are resolved through Azure Key Vault using the configured credential chain. No payment processor or message broker integration was identified.

### Key Architectural Decisions

- The storefront and Public API are separate hosts but share ApplicationCore and Infrastructure code.
- Persistence is centralized behind repository interfaces and EF Core implementations; domain operations use specifications.
- Blazor Admin is hosted by the Web application and communicates with the Public API over HTTP.

## Component Relationships

```mermaid
flowchart LR
    subgraph Presentation["Presentation"]
        Razor["MVC and Razor Pages"]
        Admin["Blazor Admin Client"]
        Endpoints["Public API Endpoints"]
    end
    subgraph Business["Business Logic"]
        BasketSvc["BasketService"]
        OrderSvc["OrderService"]
        Queries["Application Specifications"]
    end
    subgraph Persistence["Data Access"]
        Repo["EfRepository"]
        Contexts["CatalogContext and AppIdentityDbContext"]
    end
    subgraph CrossCutting["Cross-Cutting"]
        Identity["ASP.NET Core Identity and JWT"]
        Cache["Memory Cache and Browser Local Storage"]
        Middleware["Authentication, Authorization, and Exception Middleware"]
    end

    Razor -->|"calls"| BasketSvc
    Razor -->|"checkout"| OrderSvc
    Admin -->|"HTTP"| Endpoints
    Endpoints -->|"uses"| Queries
    Endpoints -->|"catalog operations"| Repo
    BasketSvc -->|"loads basket specifications"| Queries
    BasketSvc -->|"persists basket"| Repo
    OrderSvc -->|"loads basket and catalog"| Repo
    OrderSvc -->|"persists order"| Repo
    Repo -->|"EF Core"| Contexts
    Identity -.->|"protects account and API operations"| Razor
    Identity -.->|"protects token endpoints"| Endpoints
    Cache -.->|"catalog and session data"| Razor
    Middleware -.->|"request pipeline"| Endpoints
```

### Component Inventory

| Component | Layer | Type | Responsibility |
|---|---|---|---|
| Web | Presentation | ASP.NET Core host | Storefront, account, checkout, health checks, and Blazor hosting |
| Blazor Admin | Presentation | Blazor WebAssembly client | Catalog administration through the Public API |
| PublicApi | Presentation | HTTP API host | Catalog queries/updates and user authentication |
| BasketService | Business Logic | Application service | Basket creation, updates, and anonymous-to-user transfer |
| OrderService | Business Logic | Application service | Builds and persists orders from basket contents |
| Specifications | Business Logic | Query specifications | Reusable catalog, basket, and order query shapes |
| EfRepository | Data Access | EF Core repository | Implements generic repository operations |
| CatalogContext | Data Access | EF Core DbContext | Catalog, basket, and order persistence |
| AppIdentityDbContext | Data Access | Identity DbContext | Identity user and role persistence |
| ASP.NET Core Identity/JWT | Cross-Cutting | Authentication | Web cookie identity and Public API bearer-token authentication |
| Cache services | Cross-Cutting | Memory/browser cache | Short-lived storefront and Blazor catalog caching |
