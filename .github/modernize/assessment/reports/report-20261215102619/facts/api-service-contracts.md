# API & Service Communication Contracts

eShopOnWeb exposes a small REST surface of 10 endpoints across two ASP.NET Core applications (a minimal-API/FastEndpoints `PublicApi` and a server-side `Web` app), consumed primarily by a Blazor WebAssembly admin client over synchronous HTTP/JSON.

## Service Catalog

| Service | Port | Category | Purpose |
|---|---|---|---|
| Web (`eshopwebmvc`) | 5106→8080 (Docker), 5000/5001 (local) | API Layer / Business | Razor Pages + MVC storefront; hosts the Blazor Admin WASM client and server-side Blazor Admin prerendering; also exposes `UserController` (JWT/claims lookup) and health endpoints |
| PublicApi (`eshoppublicapi`) | 5200→8080 (Docker), 5098/5099 (local) | API Layer | Minimal-API/FastEndpoints-style REST API for catalog management (items, brands, types) and authentication/token issuance; backs the Blazor Admin client |
| BlazorAdmin | N/A (hosted inside Web, standalone launch 58126 for dev) | Business (client) | Blazor WebAssembly admin UI; calls `PublicApi` for catalog CRUD via `HttpService`/`CatalogLookupDataService` |
| sqlserver | 1433 | Infrastructure | Third-party container (`mcr.microsoft.com/azure-sql-edge`) backing both `CatalogContext` and `AppIdentityDbContext` |

Key framework dependencies: ASP.NET Core 8, MinimalApi.Endpoint (FastEndpoints-style route registration), Ardalis.ApiEndpoints, MediatR (CQRS for Web features), AutoMapper, Swashbuckle/Swagger, ASP.NET Core Identity + JWT Bearer.

## API Endpoints Inventory

| Service | Method | Path | Request Type | Response Type |
|---|---|---|---|---|
| PublicApi | POST | `api/authenticate` | `AuthenticateRequest` (username/password) | `AuthenticateResponse` (token, lockout/2FA flags) |
| PublicApi | GET | `api/catalog-items/{catalogItemId}` | `GetByIdCatalogItemRequest` (path param) | `GetByIdCatalogItemResponse` → `CatalogItemDto` or 404 |
| PublicApi | GET | `api/catalog-items` | `ListPagedCatalogItemRequest` (query: pageSize, pageIndex, catalogBrandId, catalogTypeId) | `ListPagedCatalogItemResponse` (paged `CatalogItemDto[]`) |
| PublicApi | POST | `api/catalog-items` | `CreateCatalogItemRequest` (body) — `[Authorize(Roles=Administrators)]` JWT | `CreateCatalogItemResponse` → 201 Created or 409 Conflict (duplicate name) |
| PublicApi | PUT | `api/catalog-items` | `UpdateCatalogItemRequest` (body) — `[Authorize(Roles=Administrators)]` JWT | `UpdateCatalogItemResponse` or 404 |
| PublicApi | DELETE | `api/catalog-items/{catalogItemId}` | `DeleteCatalogItemRequest` (path param) — `[Authorize(Roles=Administrators)]` JWT | `DeleteCatalogItemResponse` or 404 |
| PublicApi | GET | `api/catalog-brands` | none | `ListCatalogBrandsResponse` (`CatalogBrandDto[]`) |
| PublicApi | GET | `api/catalog-types` | none | `ListCatalogTypesResponse` (`CatalogTypeDto[]`) |
| Web | GET | `/User` | none (cookie auth) | `UserInfo` (claims, JWT token) — `[AllowAnonymous]` with inline auth check |
| Web | POST | `/User/Logout` | none | 200 OK; signs out cookie auth, caches logout marker |
| Web | GET/POST | `/Order/MyOrders`, `/Order/Detail/{orderId}` | route/path params | Razor `View()` — MVC HTML views, not JSON APIs, dispatched via MediatR (`GetMyOrders`, `GetOrderDetails`) |
| Web | GET/POST | `/Manage/*` (MyAccount, ChangePassword, 2FA, external logins, etc.) | form-bound view models | Razor `View()` / redirects — account-management UI, not a JSON API |

No API versioning scheme is present (no URL/header/query version segment). All PublicApi routes are flat, unversioned paths.

## Management & Observability Endpoints

| Service | Endpoint | Custom Metrics |
|---|---|---|
| Web | `/health` | Custom JSON `ResponseWriter` summarizing `ApiHealthCheck` + `HomePageHealthCheck` status/errors (no Prometheus/metrics export) |
| Web | `/home_page_health_check`, `/api_health_check` (tag-filtered health check endpoints) | Filtered by `HealthCheckOptions.Predicate` tags |
| Web | `/allservices` | Ardalis.ListStartupServices diagnostic page listing registered DI services (dev/Docker only) |
| PublicApi | `/swagger`, `/swagger/v1/swagger.json` | Swashbuckle Swagger UI/spec with JWT Bearer security scheme defined |
| PublicApi | none | No health-check endpoints registered in `PublicApi/Program.cs` |

## DTOs & Contracts

PublicApi request/response types follow an `IEndpoint<TResult, TRequest, ...>` pattern (MinimalApi.Endpoint) with paired `*Request`/`*Response` classes per endpoint (e.g., `GetByIdCatalogItemRequest`/`Response`, `CreateCatalogItemRequest`/`Response`, `AuthenticateRequest`/`Response`). All responses derive from `BaseResponse` and carry a `CorrelationId`; requests derive from `BaseRequest`.

- **Service-level domain DTOs**: `CatalogItemDto`, `CatalogBrandDto`, `CatalogTypeDto` — flat projections of `ApplicationCore` entities, mapped via AutoMapper (`MappingProfile`); field/ORM detail is documented in `data-architecture.md`.
- **No gateway-aggregation DTOs exist** — PublicApi is a single backend with no composition/fan-out across multiple downstream services; each endpoint maps 1:1 to a single repository call.
- **BlazorAdmin shared contracts** (`BlazorShared.Models`): `CatalogItem`, `CatalogBrand`, `CatalogType`, `CreateCatalogItemRequest`, `EditCatalogItemResult`, `PagedCatalogItemResponse`, `ErrorDetails`, `UserInfo`/`ClaimValue` — shared between Web and BlazorAdmin projects as the client-side contract mirror of the PublicApi DTOs.
- None of the DTOs are immutable records; all are standard mutable C# classes with settable properties.
- OpenAPI/Swagger spec is auto-generated by Swashbuckle (`AddSwaggerGen`/`EnableAnnotations`) in PublicApi only; no `.proto` or GraphQL schemas exist.
- Serialization: `System.Text.Json` throughout (`JsonSerializer` in `HttpService`, `GetFromJsonAsync` in `CatalogLookupDataService`), case-insensitive property matching on the client.

## Communication Patterns

- **Synchronous**: All inter-process calls are plain REST/JSON over `HttpClient` — BlazorAdmin's `HttpService` and `CatalogLookupDataService<T>` call PublicApi directly using `BaseUrlConfiguration.ApiBase`; no gRPC.
- **Asynchronous**: None detected — no message queue, event bus, or pub/sub integration (Kafka/RabbitMQ/Service Bus) in the codebase. Internal CQRS-style dispatch uses MediatR in-process (`IMediator.Send`) within the Web app (e.g., `OrderController` → `GetMyOrders`/`GetOrderDetails` handlers) — this is an in-process pattern, not network communication.
- **Resilience patterns**: No Polly, Resilience4j-equivalent, retry, circuit breaker, or timeout policy is configured around the PublicApi `HttpClient` calls from BlazorAdmin — failures surface directly as `null` responses or toast error messages (`HttpService`). The only retry behavior found is EF Core's `EnableRetryOnFailure()` on SQL Server connections (database-level, not API-level).
- **Service discovery**: None — PublicApi's base URL is a hardcoded/configured value (`BaseUrlConfiguration.ApiBase`), not resolved via a discovery mechanism (no Eureka/Consul/K8s DNS lookup logic).
- **API gateway / aggregation**: No API gateway exists. BlazorAdmin calls PublicApi endpoints directly and performs its own client-side composition (e.g., `CatalogItemService.GetById` fans out `_brandService.List()`, `_typeService.List()`, and the item GET in parallel via `Task.WhenAll`, then merges brand/type names into the item on the client) — this is client-side composition, not a server-side gateway.
- **Startup dependency chain**: Both Web and PublicApi depend on `sqlserver` via `depends_on` in `docker-compose.yml`; each seeds its own DbContext (`CatalogContext`, `AppIdentityDbContext`) at startup before accepting traffic. See `configuration-inventory.md` for full container startup/wait details.
- **Security posture**: PublicApi uses JWT Bearer authentication (`AddJwtBearer`) with role-based `[Authorize(Roles = Administrators)]` on mutating catalog endpoints (Create/Update/Delete); read endpoints (list/get, brands, types) are unauthenticated. CORS is restricted to the configured Web base origin. Web uses cookie-based ASP.NETCore Identity authentication for MVC/Razor Pages (`[Authorize]` on `OrderController`/`ManageController`). HTTPS redirection (`UseHttpsRedirection`) is enabled in both apps, though PublicApi's JWT validation sets `RequireHttpsMetadata = false`. No API versioning or rate limiting is implemented.

## Service Technology Matrix

| Service | Web | Data Access | Discovery | Gateway | Health Checks | Cache | Metrics |
|---|---|---|---|---|---|---|---|
| Web | MVC + Razor Pages + Blazor Server/WASM hosting | EF Core (`CatalogContext`, `AppIdentityDbContext`) | — | — | ✔ `/health` + tagged checks | `IMemoryCache` | — |
| PublicApi | Minimal API / FastEndpoints-style | EF Core (`IRepository<T>`/`EfRepository<T>`) | — | — | — | `AddMemoryCache` (configured, unused by endpoints) | — |
| BlazorAdmin | Blazor WebAssembly (client-side) | — (HTTP client to PublicApi) | — | — | — | Local storage decorator cache (`CachedCatalogItemServiceDecorator`, `CachedCatalogLookupDataServiceDecorator`) | — |

## Service Communication Sequence

```mermaid
sequenceDiagram
    participant Admin as "Blazor Admin (WASM)"
    participant HttpSvc as "HttpService"
    participant Api as "PublicApi"
    participant Repo as "IRepository CatalogItem"
    participant DB as "SQL Server"

    Admin->>HttpSvc: Create/Edit/Delete CatalogItem
    HttpSvc->>Api: POST/PUT/DELETE api/catalog-items (JWT Bearer)
    alt Authorized (Administrators role)
        Api->>Repo: AddAsync/UpdateAsync/DeleteAsync
        Repo->>DB: EF Core SaveChanges
        DB-->>Repo: Persisted entity
        Repo-->>Api: CatalogItem
        Api-->>HttpSvc: 200/201 CatalogItemDto
        HttpSvc-->>Admin: Deserialized response
    else Unauthorized / Validation failure
        Api-->>HttpSvc: 401/409 ErrorDetails
        HttpSvc-->>Admin: Toast error (no retry)
    end

    Note over Admin,Api: No circuit breaker/retry configured - failures surface directly as null or toast errors

    Admin->>HttpSvc: ListPaged(pageSize)
    par Parallel lookups
        HttpSvc->>Api: GET api/catalog-brands
        Api->>Repo: ListAsync (CatalogBrand)
        Repo-->>Api: CatalogBrandDto[]
        Api-->>HttpSvc: ListCatalogBrandsResponse
    and
        HttpSvc->>Api: GET api/catalog-types
        Api-->>HttpSvc: ListCatalogTypesResponse
    and
        HttpSvc->>Api: GET api/catalog-items?PageSize=10
        Api->>Repo: ListAsync (paged + filter spec)
        Repo-->>Api: CatalogItemDto[]
        Api-->>HttpSvc: ListPagedCatalogItemResponse
    end
    HttpSvc->>HttpSvc: Merge brand/type names into items (client-side composition)
    HttpSvc-->>Admin: List of CatalogItem (with brand/type names)
```
