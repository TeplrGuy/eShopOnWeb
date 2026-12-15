# Data Architecture & Persistence Layer

The solution uses Entity Framework Core 8 against two SQL Server databases (catalog/ordering and ASP.NET Identity), accessed through a generic Ardalis.Specification repository pattern across 10 core entities.

## Database Configuration

| Service/Module | DB Type | Profile | Driver | Connection | Migration Tool |
|---|---|---|---|---|---|
| Web (`CatalogContext`) | SQL Server (LocalDB) | Development / Docker | `Microsoft.EntityFrameworkCore.SqlServer` | `ConnectionStrings:CatalogConnection` — `(localdb)\mssqllocaldb`, DB `Microsoft.eShopOnWeb.CatalogDb` | EF Core Migrations (`src/Infrastructure/Data/Migrations`) |
| Web (`AppIdentityDbContext`) | SQL Server (LocalDB) | Development / Docker | `Microsoft.EntityFrameworkCore.SqlServer` | `ConnectionStrings:IdentityConnection` — `(localdb)\mssqllocaldb`, DB `Microsoft.eShopOnWeb.Identity` | EF Core Migrations (`src/Infrastructure/Identity/Migrations`) |
| Web (`CatalogContext` / `AppIdentityDbContext`) | SQL Server (Azure SQL) | Production (non-Development, non-Docker) | `Microsoft.EntityFrameworkCore.SqlServer` | Connection string resolved indirectly via Azure Key Vault secret names `AZURE_SQL_CATALOG_CONNECTION_STRING_KEY` / `AZURE_SQL_IDENTITY_CONNECTION_STRING_KEY`, retry-on-failure enabled (`EnableRetryOnFailure`) | EF Core Migrations applied against Azure SQL |
| Web/PublicApi (`Dependencies.ConfigureServices`) | EF Core InMemory | `UseOnlyInMemoryDatabase=true` (test/dev override) | `Microsoft.EntityFrameworkCore.InMemory` | In-memory databases named `Catalog` / `Identity` | None (schema created in-memory) |
| FunctionalTests / IntegrationTests | EF Core InMemory | Test | `Microsoft.EntityFrameworkCore.InMemory` | In-memory DBs (`InMemoryDbForTesting`, `Identity`, `DbForPublicApi`, `IdentityDbForPublicApi`, `TestCatalog`) | None |

Schema is fully EF Core-managed (code-first) via `OnModelCreating` + `IEntityTypeConfiguration<T>` classes; no raw DDL scripts. Seed data is applied programmatically at startup via `CatalogContextSeed.SeedAsync` and `AppIdentityDbContextSeed.SeedAsync` (not SQL scripts). See `configuration-inventory.md` for the full set of connection-string and Key Vault property keys.

## Data Ownership per Service

| Service | Tables Owned | ORM Framework | Caching | Notes |
|---|---|---|---|---|
| Web / PublicApi (`CatalogContext`) | `CatalogItems`, `CatalogBrands`, `CatalogTypes`, `Baskets`, `BasketItems`, `Orders`, `OrderItems` | EF Core 8 (code-first, `Ardalis.Specification.EntityFrameworkCore`) | `IMemoryCache` (Web only, catalog lookups) | Single shared `CatalogContext`; Basket/Order/Catalog aggregates co-located in one database |
| Web (`AppIdentityDbContext`) | ASP.NET Identity tables (`AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`, `AspNetUserClaims`, `AspNetUserLogins`, `AspNetUserTokens`, `AspNetRoleClaims`) | EF Core 8 (`Microsoft.AspNetCore.Identity.EntityFrameworkCore`) | None | Separate `AppIdentityDbContext`/database, isolated from catalog/order data |
| BlazorAdmin | None (no direct DB access) | N/A | Local storage (`Blazored.LocalStorage`) client-side only | Consumes PublicApi over HTTP; no direct persistence |

## Entity Model

```mermaid
erDiagram
    CatalogBrand ||--o{ CatalogItem : "categorizes"
    CatalogType ||--o{ CatalogItem : "categorizes"
    Basket ||--o{ BasketItem : "contains"
    Order ||--o{ OrderItem : "contains"
    Order ||--|| Address : "ships to (owned)"
    OrderItem ||--|| CatalogItemOrdered : "snapshot of (owned)"
    Buyer ||--o{ PaymentMethod : "has"

    CatalogItem {
        int Id PK
        string Name
        string Description
        decimal Price
        string PictureUri
        int CatalogTypeId FK
        int CatalogBrandId FK
    }
    CatalogBrand {
        int Id PK
        string Brand
    }
    CatalogType {
        int Id PK
        string Type
    }
    Basket {
        int Id PK
        string BuyerId "indexed by username/anonymous id"
    }
    BasketItem {
        int Id PK
        decimal UnitPrice
        int Quantity
        int CatalogItemId "logical FK to CatalogItem, no EF relationship"
        int BasketId FK
    }
    Order {
        int Id PK
        string BuyerId
        datetimeoffset OrderDate
    }
    OrderItem {
        int Id PK
        decimal UnitPrice
        int Units
        int OrderId FK
    }
    Address {
        string Street "owned value object"
        string City
        string State
        string Country
        string ZipCode
    }
    CatalogItemOrdered {
        int CatalogItemId "owned value object, snapshot"
        string ProductName
        string PictureUri
    }
    Buyer {
        int Id PK
        string IdentityGuid UK
    }
    PaymentMethod {
        int Id PK
        string Alias
        string CardId "token only; no PCI card data stored"
        string Last4
        int BuyerId FK
    }
```

> Note: `Buyer`/`PaymentMethod` are mapped entities in `ApplicationCore` but are not yet registered in `CatalogContext.OnModelCreating` via a dedicated `DbSet`/configuration class at the time of this scan; they are included here as part of the domain model. `BasketItem.CatalogItemId` and `OrderItem`'s `CatalogItemOrdered` snapshot are logical references to `CatalogItem`, not enforced EF Core foreign keys — this is intentional DDD aggregate boundary design (baskets/orders don't reference catalog rows directly so completed orders are immutable even if catalog data changes).

All aggregate roots (`CatalogItem`, `CatalogBrand`, `CatalogType`, `Basket`, `Order`, `Buyer`) implement marker interface `IAggregateRoot`; child entities (`BasketItem`, `OrderItem`, `PaymentMethod`) are accessed only through their aggregate root's encapsulated collection methods (e.g., `Basket.AddItem`, `Order` constructor), never persisted independently — private backing fields (`_items`, `_orderItems`) are exposed as `IReadOnlyCollection`/`IEnumerable`, with `PropertyAccessMode.Field` configured in `BasketConfiguration`/`OrderConfiguration` so EF Core materializes directly into the private fields (bidirectional in-memory navigation, unidirectional EF-exposed API). `Order.ShipToAddress` and `OrderItem.ItemOrdered` are modeled as EF Core owned types (`builder.OwnsOne`), not separate tables. No explicit `@Transactional`-equivalent attributes are used; `DbContext.SaveChangesAsync` implicitly wraps each repository `Add/Update/Delete` call in a transaction (unit-of-work per call, not per business operation).

## Key Repository Methods

| Service | Repository | Notable Methods | Purpose |
|---|---|---|---|
| ApplicationCore | `IRepository<T>` / `IReadRepository<T>` (generic, via `Ardalis.Specification`) | `FirstOrDefaultAsync(spec)`, `ListAsync(spec)`, `CountAsync(spec)`, `AddAsync`, `UpdateAsync`, `DeleteAsync` | Generic specification-based CRUD; business queries expressed as `Specification<T>` classes (e.g., `BasketWithItemsSpecification`, `CatalogFilterSpecification`, `OrderWithItemsByIdSpecification`) rather than custom repository methods |
| Infrastructure | `EfRepository<T>` (`src/Infrastructure/Data/EfRepository.cs`) | Inherits `RepositoryBase<T>` from Ardalis.Specification.EntityFrameworkCore | Concrete EF Core implementation of the generic repository for any `IAggregateRoot` |
| Infrastructure | `BasketQueryService` (`IBasketQueryService`) | `CountTotalBasketItems(string username)` — server-side `SumAsync` over `Baskets.Where(b => b.BuyerId == username).SelectMany(i => i.Items)` | Avoids loading full aggregate into memory just to compute a badge count; pushes aggregation to the database |
| ApplicationCore | `BasketService` (`IBasketService`) | `TransferBasketAsync(anonymousId, userName)`, `AddItemToBasket`, `SetQuantities`, `DeleteBasketAsync` | Merges anonymous-session basket into authenticated user's basket on login |
| ApplicationCore | `OrderService` (`IOrderService`) | `CreateOrderAsync` — loads basket via `BasketWithItemsSpecification`, then bulk-loads referenced catalog items via `CatalogItemsSpecification` across the basket's item IDs | Cross-aggregate read (Basket → CatalogItem) used to build immutable `OrderItem`/`CatalogItemOrdered` snapshots at checkout |

## Caching Strategy

| Layer | Provider | Pattern | TTL | Rationale |
|---|---|---|---|---|
| Web catalog lookups | `IMemoryCache` (`Microsoft.Extensions.Caching.Memory`, in-process) | Cache-aside via `GetOrCreateAsync` in `CachedCatalogViewModelService` (decorator over `CatalogViewModelService`) | Sliding expiration of 30 seconds (`CacheHelpers.DefaultCacheDuration`) | Brands/types/catalog item pages are read far more often than written; short TTL balances freshness after admin edits against read load on `CatalogContext` |
| PublicApi / BlazorAdmin | None detected | — | — | No `IMemoryCache`/`IDistributedCache`/Redis usage found in PublicApi or BlazorAdmin projects |
| EF Core second-level cache | Not used | — | — | No Hibernate-equivalent second-level query cache; each request issues fresh EF Core queries except where wrapped by `IMemoryCache` above |

Cache keys are deterministic and parameterized (`GenerateCatalogItemCacheKey(pageIndex, itemsPage, brandId, typeId)`, `GenerateBrandsCacheKey()`, `GenerateTypesCacheKey()`) but there is no explicit cache invalidation (`CacheEvict`-equivalent) on catalog writes — staleness is bounded only by the 30-second sliding expiration.

## Data Ownership Boundaries

The application uses a **shared-database-per-bounded-context** topology rather than database-per-microservice: `CatalogContext` is a single physical SQL Server database holding three distinct aggregates (Catalog, Basket, Order) that are logically separated only by EF Core entity/table boundaries, not physical database isolation. Identity data is the one genuinely isolated store, living in its own `AppIdentityDbContext` database. Both Web (MVC/Razor Pages + Blazor Admin host) and PublicApi (minimal/REST API project) connect directly to the same `CatalogContext` database using the same connection string — there is no service-to-service REST call for data access between them; this is direct-database-access coupling rather than API-mediated cross-service calls. BlazorAdmin itself has no direct database access and depends entirely on PublicApi over HTTP. Within `CatalogContext`, cross-aggregate reads (e.g., `OrderService` loading `CatalogItem` rows to snapshot into `OrderItem`) are done via in-process repository/specification queries rather than bulk REST aggregation endpoints, since all aggregates share one process and one database. No CQRS separation is implemented — `BasketQueryService` is the only dedicated read-side query class, used purely as a performance optimization (SQL-side aggregation) rather than as part of a formal CQRS architecture.

### Data Classification & Sensitivity

| Entity | Sensitive Fields | Classification | Controls in Place |
|---|---|---|---|
| `ApplicationUser` (ASP.NET Identity, `AppIdentityDbContext`) | Email, UserName, PasswordHash, PhoneNumber | PII | Password values are hashed (ASP.NET Identity `PasswordHasher`); no field-level encryption-at-rest or masking configured beyond Identity's built-in hashing |
| `Order.ShipToAddress` (owned `Address`) | Street, City, State, Country, ZipCode | PII | No encryption-at-rest or masking configured; stored as plain columns via EF Core owned-type mapping |
| `Buyer` / `Basket` | `BuyerId` (maps to Identity username/email or anonymous GUID) | PII (indirect identifier) | No masking; used as a plain lookup key |
| `PaymentMethod` | `Alias`, `CardId`, `Last4` | PCI-adjacent | By design, **no actual card data is stored** — code comment confirms "actual card data must be stored in a PCI compliant system, like Stripe"; only a tokenized `CardId` and last-4 digits are persisted, avoiding full PCI scope |
| `CatalogItem`, `CatalogBrand`, `CatalogType`, `Order`, `OrderItem` | None | None | Not applicable |

No encryption-at-rest, column-level masking, or row-level security is configured in EF Core model configuration for any entity; protection relies on underlying SQL Server/Azure SQL platform defaults (e.g., Azure SQL transparent data encryption) and Azure Key Vault for connection secrets, not in-application controls.
