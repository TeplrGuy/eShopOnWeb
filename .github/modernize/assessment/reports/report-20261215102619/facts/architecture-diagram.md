# Architecture Diagram

eShopOnWeb is a modular monolith .NET 8 reference e-commerce application composed of an ASP.NET Core MVC/Razor Pages web front end, a Blazor WebAssembly admin SPA, a separate minimal-API backed Public API, and shared Application Core / Infrastructure layers backed by SQL Server via Entity Framework Core.

## Application Architecture

```mermaid
flowchart TD
    subgraph Client["Client Layer"]
        Browser["Web Browser"]
        BlazorWasm["Blazor WebAssembly Admin SPA"]
    end
    subgraph WebApp["Web Application - ASP.NET Core 8"]
        MVC["MVC Controllers + Razor Pages + Views"]
        Identity["ASP.NET Core Identity (Cookie Auth)"]
        HealthChecks["Health Checks"]
    end
    subgraph ApiApp["PublicApi - ASP.NET Core 8 Minimal API"]
        Endpoints["Minimal API Endpoints (Catalog, Order, Auth)"]
        JwtAuth["JWT Bearer Authentication"]
        Swagger["Swagger / OpenAPI"]
    end
    subgraph Core["Application Core (Domain + Business Logic)"]
        Services["Domain Services (Basket, Order, Catalog)"]
        Entities["Aggregate Roots and Entities"]
        Specs["Ardalis Specifications"]
    end
    subgraph Infra["Infrastructure Layer"]
        EfRepo["EfRepository (Ardalis.Specification + EF Core)"]
        CatalogCtx["CatalogContext (EF Core)"]
        IdentityCtx["AppIdentityDbContext (EF Core)"]
    end
    subgraph Data["Data Storage"]
        CatalogDb[("SQL Server - Catalog DB")]
        IdentityDb[("SQL Server - Identity DB")]
    end
    subgraph External["External Services"]
        KeyVault["Azure Key Vault (prod secrets)"]
        AzureIdentity["Azure Managed Identity / AZ CLI Credential"]
    end

    Browser -->|"HTTPS requests"| MVC
    Browser -->|"loads"| BlazorWasm
    BlazorWasm -->|"REST calls"| Endpoints
    MVC --> Identity
    MVC -->|"delegates"| Services
    Endpoints --> JwtAuth
    Endpoints -->|"delegates"| Services
    Endpoints --> Swagger
    Services -->|"uses"| Entities
    Services -->|"queries via"| Specs
    Specs -->|"executed by"| EfRepo
    EfRepo -->|"SQL queries"| CatalogCtx
    Identity -->|"user store"| IdentityCtx
    CatalogCtx -->|"ADO.NET / TDS"| CatalogDb
    IdentityCtx -->|"ADO.NET / TDS"| IdentityDb
    WebApp -.->|"prod only"| KeyVault
    KeyVault -.-> AzureIdentity
```

### Technology Stack Summary

| Layer | Technology | Version | Purpose |
|-------|-----------|---------|---------|
| Client | Razor Views / Bootstrap | - | Server-rendered storefront UI |
| Client | Blazor WebAssembly | .NET 8 | Admin single-page application |
| Presentation (Web) | ASP.NET Core MVC + Razor Pages | .NET 8 | Storefront controllers, checkout pages |
| Presentation (API) | ASP.NET Core Minimal API (MinimalApi.Endpoint) | .NET 8 | Catalog, order, auth REST endpoints |
| Security | ASP.NET Core Identity + Cookie Auth | .NET 8 | Web app authentication |
| Security | JWT Bearer | - | PublicApi stateless authentication |
| Business Logic | Application Core services | - | BasketService, OrderService, UriComposer |
| Data Access | EF Core + Ardalis.Specification | EF Core 8 | Repository/specification pattern (EfRepository) |
| Data Storage | SQL Server (LocalDB / Azure SQL) | - | CatalogContext, AppIdentityDbContext |
| API Docs | Swashbuckle / Swagger | - | OpenAPI documentation for PublicApi |
| Secrets (Prod) | Azure Key Vault + Managed Identity | - | Externalized connection strings/secrets |

### Data Storage & External Services

The solution uses two EF Core `DbContext`s against SQL Server: `CatalogContext` for product/catalog/basket/order data and `AppIdentityDbContext` for ASP.NET Core Identity users/roles. In Development/Docker, connection strings come from `appsettings.json`/local SQL Server; in production, the Web app resolves connection strings dynamically through Azure Key Vault using a `ChainedTokenCredential` (Azure Developer CLI or Managed Identity). No external message brokers or caches are present beyond ASP.NET Core in-memory caching.

### Key Architectural Decisions

- Clean/Onion architecture: `ApplicationCore` defines interfaces and domain logic with zero dependency on `Infrastructure`, which implements persistence via EF Core and the generic `EfRepository<T>` built on Ardalis.Specification.
- Two independently deployable front doors share the same Core/Infrastructure: the server-rendered `Web` project (cookie auth) and the `PublicApi` minimal-API project (JWT auth), each configuring its own DI/auth pipeline in `Program.cs`.
- The Blazor Admin SPA is hosted from the Web project but consumes the system exclusively through PublicApi's HTTP endpoints, keeping the SPA decoupled from direct DB access.

## Component Relationships

```mermaid
flowchart LR
    subgraph Presentation["Presentation - Web"]
        OrderCtrl["OrderController"]
        ManageCtrl["ManageController"]
        UserCtrl["UserController"]
        ApiCtrls["Api Controllers (Catalog, Basket)"]
    end
    subgraph PresentationApi["Presentation - PublicApi"]
        CatalogItemEp["CatalogItemEndpoints"]
        CatalogBrandEp["CatalogBrandEndpoints"]
        CatalogTypeEp["CatalogTypeEndpoints"]
        AuthEp["AuthEndpoints"]
    end
    subgraph BlazorUI["Blazor Admin SPA"]
        Pages["Blazor Pages"]
        HttpSvc["HttpService"]
    end
    subgraph Business["Application Core - Services"]
        BasketSvc["BasketService"]
        OrderSvc["OrderService"]
        UriComp["UriComposer"]
        TokenSvc["IdentityTokenClaimService"]
    end
    subgraph DataAccess["Data Access"]
        EfRepo["EfRepository (generic)"]
        CatalogCtx["CatalogContext"]
        IdentityCtx["AppIdentityDbContext"]
    end
    subgraph Infra["Infrastructure / Cross-cutting"]
        ExceptionMw["ExceptionMiddleware"]
        JwtAuthFilter["JWT Bearer Auth"]
        CookieAuthFilter["Cookie Auth"]
        AutoMapper["AutoMapper Profiles"]
    end

    OrderCtrl -->|"delegates"| OrderSvc
    ManageCtrl -->|"manages users"| TokenSvc
    UserCtrl -->|"delegates"| TokenSvc
    ApiCtrls -->|"delegates"| BasketSvc
    Pages -->|"HTTP calls"| HttpSvc
    HttpSvc -->|"REST"| CatalogItemEp
    CatalogItemEp -->|"queries"| EfRepo
    CatalogBrandEp -->|"queries"| EfRepo
    CatalogTypeEp -->|"queries"| EfRepo
    AuthEp -->|"issues JWT"| TokenSvc
    BasketSvc -->|"uses"| UriComp
    BasketSvc -->|"queries"| EfRepo
    OrderSvc -->|"queries"| EfRepo
    EfRepo -->|"ORM mapping"| CatalogCtx
    TokenSvc -->|"user store"| IdentityCtx
    ExceptionMw -.->|"wraps"| PresentationApi
    JwtAuthFilter -.->|"intercepts"| PresentationApi
    CookieAuthFilter -.->|"intercepts"| Presentation
    AutoMapper -.->|"maps DTOs"| PresentationApi
```

### Component Inventory

| Component | Layer | Type | Responsibility |
|-----------|-------|------|-----------------|
| OrderController | Presentation (Web) | MVC Controller | Displays order history/details |
| ManageController | Presentation (Web) | MVC Controller | Account management actions |
| UserController | Presentation (Web) | MVC Controller | User profile/token claims |
| Api Controllers | Presentation (Web) | API Controllers | Legacy catalog/basket API endpoints used by Blazor app |
| CatalogItemEndpoints | Presentation (PublicApi) | Minimal API Endpoint Group | CRUD for catalog items |
| CatalogBrandEndpoints | Presentation (PublicApi) | Minimal API Endpoint Group | CRUD for catalog brands |
| CatalogTypeEndpoints | Presentation (PublicApi) | Minimal API Endpoint Group | CRUD for catalog types |
| AuthEndpoints | Presentation (PublicApi) | Minimal API Endpoint Group | Issues JWT tokens for authentication |
| Blazor Pages | Blazor Admin SPA | Razor Components | Admin UI screens (catalog management) |
| HttpService | Blazor Admin SPA | Client Service | Wraps HttpClient calls to PublicApi |
| BasketService | Business Logic | Domain Service | Basket add/remove/checkout logic |
| OrderService | Business Logic | Domain Service | Order creation from basket |
| UriComposer | Business Logic | Helper Service | Builds absolute image/catalog URIs |
| IdentityTokenClaimService | Business Logic | Domain Service | Issues/validates token claims |
| EfRepository | Data Access | Generic Repository | Implements IRepository/IReadRepository via EF Core + Specifications |
| CatalogContext | Data Access | EF Core DbContext | Catalog, basket, and order persistence |
| AppIdentityDbContext | Data Access | EF Core DbContext | ASP.NET Identity user/role persistence |
| ExceptionMiddleware | Infrastructure | Middleware | Global exception handling for PublicApi |
| JWT Bearer Auth | Infrastructure | Auth Handler | Validates bearer tokens for PublicApi |
| Cookie Auth | Infrastructure | Auth Handler | Validates auth cookies for Web app |
| AutoMapper Profiles | Infrastructure | Mapping Config | Maps domain entities to API DTOs |
