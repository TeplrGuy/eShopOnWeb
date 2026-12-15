# API & Service Communication Contracts

The application exposes catalog and authentication endpoints through the Public API, alongside MVC/Razor storefront routes. Blazor Admin calls the Public API synchronously over HTTP; the Web storefront otherwise uses in-process application services and repositories.

## Service Catalog

| Service | Port | Category | Purpose |
|---|---:|---|---|
| Web | 5000 / 5001 local; 5106 Docker host | API Layer / Web UI | Storefront, account flows, checkout, health checks, and hosted Blazor client |
| PublicApi | 5098 / 5099 local; 5200 Docker host | API Layer | Catalog operations, authentication, Swagger |
| Blazor Admin | Hosted by Web; no separate deployment port | Presentation module | Catalog administration UI |
| SQL Server | LocalDB default; 1433 Docker | Infrastructure | Catalog and identity database storage |

## API Endpoints Inventory

| Service | Method | Path | Request Type | Response Type |
|---|---|---|---|---|
| PublicApi | GET | `/api/catalog-items` | Query: page size/index, brand ID, type ID | `ListPagedCatalogItemResponse` with catalog DTOs |
| PublicApi | GET | `/api/catalog-items/{catalogItemId}` | Path: integer catalog item ID | `GetByIdCatalogItemResponse`; 404 when absent |
| PublicApi | POST | `/api/catalog-items` | `CreateCatalogItemRequest` JSON body | Create response with the created item |
| PublicApi | PUT | `/api/catalog-items` | Update catalog item JSON body | Update response |
| PublicApi | DELETE | `/api/catalog-items/{catalogItemId}` | Path: integer catalog item ID | Delete response |
| PublicApi | GET | `/api/catalog-brands` | None | `CatalogBrandListEndpoint` response |
| PublicApi | GET | `/api/catalog-types` | None | `CatalogTypeListEndpoint` response |
| PublicApi | POST | `/api/authenticate` | `AuthenticateRequest` JSON body | `AuthenticateResponse`; token on successful authentication |
| Web | MVC/Razor | Controller and page routes | Route, form, and query values | MVC views, Razor pages, or JSON controller responses |

Catalog mutation endpoints require administrator authorization. API paths do not include an explicit version segment or header-based version scheme.

## Management & Observability Endpoints

| Service | Endpoint | Custom Metrics |
|---|---|---|
| Web | `/health` | Health-check JSON for registered checks |
| Web | `/home_page_health_check` | Home-page availability check |
| Web | `/api_health_check` | Public API availability check |
| Web | `/allservices` | Development service-registration diagnostics |
| PublicApi | `/swagger` | Swagger UI and OpenAPI document in the configured development pipeline |

No custom metrics exporter or metric registration was identified.

## DTOs & Contracts

The API uses endpoint-specific request and response types, including `CreateCatalogItemRequest`, `AuthenticateRequest`, `AuthenticateResponse`, `CatalogItemDto`, `GetByIdCatalogItemResponse`, and `ListPagedCatalogItemResponse`. These are mutable C# classes rather than immutable records. Catalog domain entities are mapped to API DTOs; there is no gateway-level response aggregation. API documentation is generated through Swashbuckle. No protobuf or GraphQL schemas were found. JSON uses .NET `System.Text.Json` defaults and property annotations where specified.

## Communication Patterns

- **Synchronous communication:** Blazor Admin uses `HttpClient` to call the Public API. Web MVC and Razor flows call ApplicationCore services directly in-process. Services access persistence through repository interfaces.
- **Asynchronous communication:** No message broker, event bus, or asynchronous service-to-service messaging was identified.
- **Resilience:** Web's production SQL Server setup enables EF Core retry-on-failure. No API-client retry, circuit breaker, or bulkhead configuration was identified.
- **Service discovery / gateway:** No service registry or API gateway is configured. Docker service names and configured base URLs identify the API and SQL Server.
- **Authentication and transport:** Web uses ASP.NET Core Identity cookie authentication and configures cookies as HttpOnly, Secure, and SameSite=Lax. PublicApi uses its configured JWT authentication scheme; catalog writes require administrator authorization. HTTPS redirection is configured by the hosts, while Docker base URLs use HTTP inside the Compose network.
- **Startup:** Docker Compose starts the Web and PublicApi containers with SQL Server dependencies. The Compose dependency declaration provides startup ordering but no readiness wait was identified.

## Service Technology Matrix

| Service | Web | Data Access | Discovery | Gateway | Health | Cache | Metrics |
|---|---|---|---|---|---|---|---|
| Web | MVC, Razor, hosted Blazor | EF Core repositories | None | No | ASP.NET health checks | IMemoryCache; Blazor local storage | None identified |
| PublicApi | Minimal API and endpoint handlers | EF Core repositories | None | No | Swagger/OpenAPI | Framework memory cache | None identified |
| Blazor Admin | Blazor WebAssembly | Via PublicApi | None | No | None | Browser local storage | None identified |
| SQL Server | Database engine | SQL Server | None | No | Container dependency only | N/A | None identified |

## Service Communication Sequence

```mermaid
sequenceDiagram
    participant Admin as "Admin Browser"
    participant Web as "Web Host"
    participant Api as "PublicApi"
    participant Core as "Application Services"
    participant Repo as "EF Repository"
    participant Db as "Catalog Database"

    Admin->>Web: Load hosted Blazor Admin
    Admin->>Api: GET /api/catalog-items
    Api->>Core: Apply catalog request and specification
    Core->>Repo: Query catalog items
    Repo->>Db: EF Core query
    Db-->>Repo: Catalog entities
    Repo-->>Core: Catalog entity list
    Core-->>Api: Map results to response DTO
    Api-->>Admin: 200 ListPagedCatalogItemResponse
    Admin->>Api: POST or PUT catalog item (authorized)
    Api->>Core: Validate and persist catalog change
    Core->>Repo: Add or update entity
    Repo->>Db: EF Core save
    Db-->>Repo: Save result
    Repo-->>Api: Operation completed
    Api-->>Admin: Typed response
```
