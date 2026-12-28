# Data Architecture & Persistence Layer

The application defines catalog, basket, and order entities persisted with Entity Framework Core, plus a separate ASP.NET Core Identity context. SQL Server is the primary persistent database; in-memory database providers are also supported for local and test scenarios.

## Database Configuration

| Service or module | DB type | Profile or environment | Driver | Connection behavior | Migration tool |
|---|---|---|---|---|---|
| Infrastructure `CatalogContext` | SQL Server | Development and Docker; production Web configuration uses Azure SQL | EF Core SQL Server 8.0.2 | Catalog connection is supplied through application configuration; production Web loads it from Key Vault | EF Core migrations; startup seeding adds initial catalog data |
| Infrastructure `AppIdentityDbContext` | SQL Server | Development and Docker; production Web configuration uses Azure SQL | EF Core SQL Server 8.0.2 | Identity connection is supplied through application configuration; production Web loads it from Key Vault | ASP.NET Core Identity EF Core migrations; startup seeding creates roles and demo accounts |
| Both contexts | In-memory database | When the in-memory option is enabled and in test configurations | EF Core InMemory 8.0.2 | Named in-memory stores; no external connection | No schema migration required |

The catalog and identity contexts use separate databases. The repository contains EF Core migrations for the catalog context and the Identity context. See `configuration-inventory.md` for the detailed environment settings.

## Data Ownership per Service

| Service or module | Tables or entity groups | ORM framework | Caching | Notes |
|---|---|---|---|---|
| Infrastructure `CatalogContext` | Baskets, basket items, catalog items, brands, types, orders, order items | EF Core | None at the context | Owns the catalog and commerce aggregate persistence |
| Infrastructure `AppIdentityDbContext` | ASP.NET Core Identity users, roles, claims, logins, and tokens | EF Core Identity | None at the context | Identity schema uses the framework model |
| Web | No separate tables; consumes both contexts through registered services | EF Core through Infrastructure | In-memory catalog/view and logout-related cache | Reads and writes shared application stores |
| Public API | No separate tables; consumes both contexts through registered services | EF Core through Infrastructure | In-memory cache registered | Uses the same catalog and identity context registrations |
| ApplicationCore | Domain model and repository abstractions; no direct table ownership | None | None | Defines aggregates, entities, and query specifications |

## Entity Model

```mermaid
erDiagram
    CatalogBrand ||--o{ CatalogItem : "categorizes"
    CatalogType ||--o{ CatalogItem : "categorizes"
    Basket ||--o{ BasketItem : "contains"
    Order ||--o{ OrderItem : "contains"

    CatalogBrand {
        int Id PK
        string Brand
    }
    CatalogType {
        int Id PK
        string Type
    }
    CatalogItem {
        int Id PK
        int CatalogBrandId FK
        int CatalogTypeId FK
        string Name
        string Description
        decimal Price
        string PictureUri
    }
    Basket {
        int Id PK
        string BuyerId
    }
    BasketItem {
        int Id PK
        int BasketId FK
        int CatalogItemId
        int Quantity
        decimal UnitPrice
    }
    Order {
        int Id PK
        string BuyerId
        datetime OrderDate
        string ShipToStreet
        string ShipToCity
        string ShipToState
        string ShipToCountry
        string ShipToZipCode
    }
    OrderItem {
        int Id PK
        int OrderId FK
        int CatalogItemId
        string ProductName
        string PictureUri
        int Units
        decimal UnitPrice
    }
    ApplicationUser {
        string Id PK
        string UserName
        string Email
    }
```

`CatalogItem` has required foreign-key relationships to `CatalogBrand` and `CatalogType`; `BasketItem` and `OrderItem` are aggregate children. `Order.ShipToAddress` and `OrderItem.ItemOrdered` are EF Core owned value objects stored with their owners. `CatalogItemOrdered` captures an order-time product snapshot. The diagram shows the core persisted model; ASP.NET Identity's framework-owned tables are summarized as `ApplicationUser`. Entity definitions are under `src/ApplicationCore/Entities/`; context and EF mappings are under `src/Infrastructure/Data/` and `src/Infrastructure/Identity/`.

## Key Repository Methods

| Service | Repository or query | Notable methods/specifications | Purpose |
|---|---|---|---|
| Infrastructure | `IRepository<T>` and `IReadRepository<T>`; `src/ApplicationCore/Interfaces/` | Inherited `GetByIdAsync`, `ListAsync`, `CountAsync`, `AddAsync`, `UpdateAsync`, `DeleteAsync` via Ardalis.Specification | Standard specification-based CRUD and read operations implemented by `EfRepository<T>` |
| Infrastructure | `IBasketQueryService`; `src/ApplicationCore/Interfaces/IBasketQueryService.cs` | `CountTotalBasketItems(string username)` | Database-side sum of basket item quantities for a buyer |
| ApplicationCore | `BasketWithItemsSpecification`; `src/ApplicationCore/Specifications/BasketWithItemsSpecification.cs` | Select by basket ID or buyer ID and include items | Loads a basket aggregate with its child items |
| ApplicationCore | Catalog specifications; `src/ApplicationCore/Specifications/` | `CatalogFilterSpecification`, `CatalogFilterPaginatedSpecification`, `CatalogItemNameSpecification`, `CatalogItemsSpecification` | Filter and page catalog items, find an item by name, or select requested item IDs |
| ApplicationCore | Order specifications; `src/ApplicationCore/Specifications/` | `CustomerOrdersSpecification`, `CustomerOrdersWithItemsSpecification`, `OrderWithItemsByIdSpec` | Select orders by buyer or ID and include order items and their snapshots |

No separate custom repository implementation or raw SQL query was identified; custom query behavior is expressed through specifications and `BasketQueryService`.

## Caching Strategy

The Web application uses `IMemoryCache` for catalog view data with a 30-second sliding expiration, and uses an in-memory cache for logout-related data. The Blazor Admin client uses browser local storage for catalog items and lookup data with a one-minute age check; successful catalog mutations refresh the cached item list. These caches are process- or browser-local rather than distributed, so values are not shared across instances.

## Data Ownership Boundaries

The Web application and Public API share the Infrastructure contexts and logical catalog and identity stores; the code does not establish a database-per-service boundary. Catalog and identity use separate connection/database settings, though they may be hosted on the same SQL Server instance. The Web application and Public API query through shared repository abstractions; no cross-service database calls or service-level data aggregation were identified. Basket and order records store a buyer identifier but do not declare a foreign-key relationship to the Identity context. Basket item catalog IDs are stored as scalar values without an entity navigation. The model uses aggregate-oriented writes and specification-driven reads, with no explicit CQRS read store or outbox.

### Data Classification & Sensitivity

| Entity or data group | Sensitive fields | Classification | Controls identified |
|---|---|---|---|
| `ApplicationUser` and Identity records | Username, email, phone number and identity credentials | PII | ASP.NET Core Identity manages credential storage; no field-level encryption or masking was identified in application configuration |
| `Order` | Buyer identifier and shipping street, city, state, country, and postal code | PII | No field-level encryption or masking was identified in application configuration |
| `Basket` and `Order` | Buyer identifier | PII-linked identifier | No field-level encryption or masking was identified in application configuration |
| `PaymentMethod` domain model | Alias, external card identifier, and last four digits | PCI-related metadata | This model is not registered in the inspected `CatalogContext`; code comments direct actual card data to a PCI-compliant payment system |
| Catalog entities | Product names, descriptions, categories, and prices | None identified | No sensitive-data control requirement identified |

No PHI or full payment-card number field was identified in the persisted context model. Storage encryption-at-rest and masking are deployment/database concerns and were not evidenced by the inspected application settings.
