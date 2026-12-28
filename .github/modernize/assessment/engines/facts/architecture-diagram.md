# Architecture Diagram

eShopOnWeb is a modular ASP.NET Core application with a web storefront, a separate REST API, shared business logic, and an infrastructure layer. The web application also hosts the Blazor administration experience.

## Application Architecture

```mermaid
flowchart TD
    subgraph Client["Client Layer"]
        Browser["Web Browser"]
    end
    subgraph Presentation["Presentation Layer"]
        Web["ASP.NET Core Web App - MVC, Razor Pages, Blazor Server"]
        Api["ASP.NET Core Public API"]
        Admin["Blazor WebAssembly Admin"]
    end
    subgraph Core["Application Layer"]
        AppCore["ApplicationCore - services, entities, specifications"]
        Shared["BlazorShared - shared contracts and models"]
    end
    subgraph Infrastructure["Infrastructure Layer"]
        Ef["Entity Framework Core repositories"]
        CatalogDbContext["CatalogContext"]
        IdentityDbContext["AppIdentityDbContext"]
    end
    subgraph Storage["Data Storage"]
        CatalogDb[("SQL Server catalog database")]
        IdentityDb[("SQL Server identity database")]
    end
    subgraph Cloud["Cloud Configuration"]
        KeyVault["Azure Key Vault"]
        AzureIdentity["Azure Identity credentials"]
    end

    Browser -->|"HTTPS and interactive UI"| Web
    Browser -->|"REST requests"| Api
    Web -->|"serves admin client and API calls"| Admin
    Web -->|"uses"| AppCore
    Api -->|"uses"| AppCore
    AppCore -->|"domain and shared contracts"| Shared
    Web -->|"registers data services"| Ef
    Api -->|"registers data services"| Ef
    Ef --> CatalogDbContext
    Ef --> IdentityDbContext
    CatalogDbContext -->|"Entity Framework Core SQL queries"| CatalogDb
    IdentityDbContext -->|"Identity persistence"| IdentityDb
    Web -->|"production configuration and secrets"| KeyVault
    Web -->|"obtains Azure credentials"| AzureIdentity
    AzureIdentity -->|"authenticates"| KeyVault
```

### Technology Stack Summary

| Layer | Technology | Version | Purpose |
|---|---|---|---|
| Presentation | ASP.NET Core MVC, Razor Pages, Blazor Server | .NET 8 target | Storefront, account and checkout flows, and server-hosted UI |
| Presentation | Blazor WebAssembly | .NET 8 target | Administrative catalog user interface |
| API | ASP.NET Core controllers and endpoint classes | .NET 8 target | Catalog-facing REST endpoints |
| Application | C# application core and shared projects | .NET 8 target | Domain entities, business services, and shared models |
| Data access | Entity Framework Core with SQL Server provider | Package versions centrally managed | Repository and DbContext-based persistence |
| Identity | ASP.NET Core Identity with EF Core | Package versions centrally managed | User and role persistence and cookie authentication |
| Cloud configuration | Azure Identity and Azure Key Vault configuration provider | Package versions centrally managed | Production credential acquisition and secret configuration |

### Data Storage & External Services

The application persists catalog and identity data in separate SQL Server databases through `CatalogContext` and `AppIdentityDbContext`. Development and Docker configurations use SQL Server connection strings (with optional in-memory providers); non-development startup loads database connection values from Azure Key Vault. The web application also registers an in-memory cache. No message broker or external business API was identified in the inspected startup and project configuration.

### Key Architectural Decisions

- Business logic is separated into `ApplicationCore`, with persistence implementations in `Infrastructure`.
- The storefront and catalog API are separate ASP.NET Core projects that share application-core services and repository abstractions.
- Production configuration retrieves secrets from Azure Key Vault using Azure Identity credentials, while local/Docker configuration supports local database settings.

## Component Relationships

```mermaid
flowchart LR
    subgraph Presentation["Presentation"]
        WebUi["Web MVC and Razor Pages"]
        AdminUi["Blazor Admin"]
        ApiEndpoints["Public API endpoints"]
    end
    subgraph Business["Business Logic"]
        BasketSvc["BasketService"]
        OrderSvc["OrderService"]
        ViewServices["Catalog and basket view services"]
        CoreRegistration["Core service registration"]
    end
    subgraph DataAccess["Data Access"]
        Repository["EfRepository"]
        CatalogContext["CatalogContext"]
        IdentityContext["AppIdentityDbContext"]
        SqlServer["SQL Server"]
    end
    subgraph CrossCutting["Cross-cutting"]
        Identity["ASP.NET Core Identity and cookie authentication"]
        Health["Health checks"]
        Cache["In-memory cache"]
        KeyVault["Azure Key Vault configuration"]
    end

    WebUi -->|"uses view services"| ViewServices
    WebUi -->|"uses"| BasketSvc
    WebUi -->|"uses"| OrderSvc
    AdminUi -->|"HTTP client calls"| ApiEndpoints
    ApiEndpoints -->|"repository abstractions"| Repository
    BasketSvc -->|"basket persistence"| Repository
    OrderSvc -->|"order persistence"| Repository
    ViewServices -->|"catalog queries"| Repository
    CoreRegistration -->|"registers services and repositories"| Business
    Repository -->|"catalog data"| CatalogContext
    Identity -->|"user and role persistence"| IdentityContext
    CatalogContext -->|"EF Core"| SqlServer
    IdentityContext -->|"EF Core"| SqlServer
    WebUi -.->|"authentication and authorization"| Identity
    WebUi -.->|"exposes endpoints"| Health
    ViewServices -.->|"decorates catalog reads"| Cache
    WebUi -.->|"production secrets"| KeyVault
```

### Component Inventory

| Component | Layer | Type | Responsibility |
|---|---|---|---|
| Web MVC and Razor Pages | Presentation | ASP.NET Core web UI | Renders storefront pages and handles account and checkout routes |
| Blazor Admin | Presentation | Blazor WebAssembly client | Provides administrative catalog UI and calls the API |
| Public API endpoints | Presentation | ASP.NET Core API endpoints | Handles catalog API operations |
| BasketService | Business Logic | Application service | Implements basket operations |
| OrderService | Business Logic | Application service | Implements order submission and retrieval |
| Catalog and basket view services | Business Logic | Web view services | Supplies catalog and basket data for storefront views |
| EfRepository | Data Access | Generic EF Core repository | Implements read/write repository abstractions |
| CatalogContext | Data Access | EF Core DbContext | Persists catalog entities |
| AppIdentityDbContext | Data Access | Identity EF Core DbContext | Persists users and roles |
| ASP.NET Core Identity and cookie authentication | Cross-cutting | Authentication/authorization | Authenticates users and protects routes |
| Health checks | Cross-cutting | ASP.NET Core health services | Exposes application and API health endpoints |
| In-memory cache | Cross-cutting | Cache service | Supports cached catalog/view service reads |
| Azure Key Vault configuration | Cross-cutting | Configuration provider | Supplies production secrets and connection configuration |
