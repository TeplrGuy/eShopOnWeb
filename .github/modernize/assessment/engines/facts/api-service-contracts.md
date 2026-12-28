# API & Service Communication Contracts

The application exposes a catalog REST API, web account and order routes, and management endpoints. Requests are handled synchronously; no asynchronous service-to-service messaging was identified.

## Service Catalog

| Service or module | Port | Category | Purpose |
|---|---|---|---|
| `Web` / `eshopwebmvc` | 5000/5001 locally; 5106 in Docker | API Layer | Storefront, Razor Pages, account and order routes, Blazor host, health checks |
| `PublicApi` / `eshoppublicapi` | 5098/5099 locally; 5200 in Docker | API Layer | Catalog REST endpoints and JWT authentication |
| `BlazorAdmin` | Delivered by `Web`; local launch profile shares 5000/5001 | API Layer | Administrative browser client that calls the Public API |
| `ApplicationCore` | — | Business | Shared domain services, entities, specifications, and contracts |
| `Infrastructure` | — | Infrastructure | EF Core repositories, catalog persistence, and identity persistence |
| `sqlserver` | 1433 | Infrastructure | Third-party Azure SQL Edge container used by the Docker Compose setup |

`docker-compose.yml` builds the Web and Public API projects and runs the SQL Edge container. `ApplicationCore` and `Infrastructure` are libraries, not separately hosted services.

## API Endpoints Inventory

| Service | Method | Path | Request type | Response type |
|---|---|---|---|---|
| Public API | POST | `/api/authenticate` | `AuthenticateRequest` body | `AuthenticateResponse` |
| Public API | GET | `/api/catalog-brands` | None | `ListCatalogBrandsResponse` |
| Public API | GET | `/api/catalog-types` | None | `ListCatalogTypesResponse` |
| Public API | GET | `/api/catalog-items` | Query: `pageSize`, `pageIndex`, `catalogBrandId`, `catalogTypeId` | `ListPagedCatalogItemResponse` |
| Public API | GET | `/api/catalog-items/{catalogItemId}` | Path: `catalogItemId` | `GetByIdCatalogItemResponse`; 404 when absent |
| Public API | POST | `/api/catalog-items` | `CreateCatalogItemRequest` body | `CreateCatalogItemResponse`; 201 on creation |
| Public API | PUT | `/api/catalog-items` | `UpdateCatalogItemRequest` body | `UpdateCatalogItemResponse`; 404 when absent |
| Public API | DELETE | `/api/catalog-items/{catalogItemId}` | Path: `catalogItemId` | `DeleteCatalogItemResponse`; 404 when absent |
| Web | GET | `/User` | Authenticated principal | `UserInfo` |
| Web | POST | `/User/Logout` | Cookie session | 200 response |
| Web | GET | `/Order/MyOrders` | Cookie session | My-orders view |
| Web | GET | `/Order/Detail/{orderId}` | Path: `orderId` | Order detail view; 400 when the order is unavailable to the user |
| Web `ManageController` | GET/POST | `/Manage/{action}` | Action-specific form or query input | Account and security management views or redirects; includes account, password, external-login, and two-factor actions |

The Public API routes are not URL-versioned; its OpenAPI document is labeled `v1`. The management row groups the controller's action routes; its POST forms use anti-forgery validation.

## Management & Observability Endpoints

| Service | Endpoint | Custom metrics |
|---|---|---|
| Web | `/health` | None identified |
| Web | `/home_page_health_check` | None identified |
| Web | `/api_health_check` | None identified |
| Public API | `/swagger` and `/swagger/v1/swagger.json` | OpenAPI/Swagger documentation; no custom metrics identified |

## DTOs & Contracts

The Public API request and response contracts include `AuthenticateRequest`/`AuthenticateResponse`, `ListCatalogBrandsResponse`, `ListCatalogTypesResponse`, `ListPagedCatalogItemRequest`/`ListPagedCatalogItemResponse`, `GetByIdCatalogItemRequest`/`GetByIdCatalogItemResponse`, and the create, update, and delete catalog-item request/response pairs. Catalog response payloads use `CatalogItemDto`, `CatalogBrandDto`, and `CatalogTypeDto`; shared correlation metadata is represented by `BaseRequest`, `BaseResponse`, and `BaseMessage`.

These are mutable C# classes with settable properties rather than immutable records. `CatalogItemDto` is a service-level API contract, not a gateway aggregation model. Swashbuckle generates the OpenAPI document, and the API configures System.Text.Json through the ASP.NET Core defaults. No protobuf or GraphQL schemas were found.

## Communication Patterns

- **Synchronous communication:** The browser calls the Web application and Public API over HTTP(S). The Blazor Admin client uses an HTTP client for API calls; within each server process, controllers/endpoints call application services and repository interfaces directly.
- **Asynchronous communication:** No message broker, event bus, or asynchronous service-to-service channel was identified.
- **Resilience:** Production Web DbContexts enable EF Core `EnableRetryOnFailure`; the shared local configuration and Public API do not configure an explicit retry or circuit-breaker policy. No explicit HTTP timeout, bulkhead, or fallback policy was identified.
- **Discovery and gateway:** There is no service registry or API gateway. API base URLs are configured per environment, and Docker Compose connects the source-built services by configured container/host URLs.
- **Startup dependencies:** The Web and Public API both seed catalog and identity data during startup and use the SQL Server service in the Docker setup.
- **Security posture:** The Public API issues JWTs from `/api/authenticate`; catalog write operations require the administrators role and JWT scheme, while catalog reads are public. The Web application configures cookie authentication and authorizes account/order flows. Both applications redirect to HTTPS in their middleware, while the Docker Compose ports are configured for HTTP; JWT token validation has `RequireHttpsMetadata` set to false.

## Service Technology Matrix

| Service | Web | Data access | Discovery | Gateway | Health checks | Cache | Metrics |
|---|---|---|---|---|---|---|---|
| Web | ASP.NET Core MVC, Razor Pages, Blazor Server | EF Core SQL Server | None; configured base URLs | None | ASP.NET Core health checks | Framework in-memory cache | No custom exporter identified |
| Public API | ASP.NET Core controllers and endpoint classes | EF Core SQL Server | None; configured base URLs | None | No dedicated health check registration identified | Framework in-memory cache | No custom exporter identified |
| Blazor Admin | Blazor WebAssembly | Calls Public API | Configured API base URL | None | — | — | — |
| ApplicationCore | — | Repository abstractions | — | — | — | — | — |
| Infrastructure | — | EF Core repositories and DbContexts | — | — | — | — | — |

## Service Communication Sequence

```mermaid
sequenceDiagram
    participant Client as "Browser"
    participant Admin as "Blazor Admin"
    participant Api as "Public API"
    participant Endpoint as "Catalog endpoint"
    participant Core as "Repository abstraction"
    participant Db as "SQL Server"

    Client->>Admin: Request catalog page
    Admin->>Api: GET /api/catalog-items with page and filter query
    Api->>Endpoint: Dispatch request
    Endpoint->>Core: Count and list matching catalog items
    Core->>Db: Entity Framework Core queries
    Db-->>Core: Catalog records
    Core-->>Endpoint: Catalog items and count
    Endpoint-->>Api: ListPagedCatalogItemResponse
    Api-->>Admin: 200 response
    Admin-->>Client: Render catalog page
```
