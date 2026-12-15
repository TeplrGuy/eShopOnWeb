# Data Architecture & Persistence Layer

The data layer uses EF Core with separate catalog and ASP.NET Core Identity contexts. The core model covers catalog items, baskets, and orders, with SQL Server used for persistent profiles and in-memory providers available for tests and local setup.

## Database Configuration

| Service / Module | DB Type | Profile | Driver | Connection | Migration Tool |
|---|---|---|---|---|---|
| Web / Infrastructure | SQL Server | Development/default | EF Core SQL Server 8.0.2 | LocalDB connection settings | EF Core migrations |
| PublicApi / Infrastructure | SQL Server | Development/default | EF Core SQL Server 8.0.2 | LocalDB connection settings | EF Core migrations |
| Web and PublicApi | Azure SQL / SQL Server | Docker | EF Core SQL Server 8.0.2 | Compose SQL Server service; credentials masked | EF Core migrations |
| Web | Azure SQL / SQL Server | Production | EF Core SQL Server 8.0.2 | Connection settings resolved through Azure Key Vault | EF Core migrations |
| Web / PublicApi | EF Core InMemory | Tests and optional local mode | EF Core InMemory 8.0.2 | Named in-memory stores | Not applicable |

Catalog and identity schemas have EF Core migrations. Application startup seeds catalog and identity data. Connection-property names and environment overrides are listed in `configuration-inventory.md`.

## Data Ownership per Service

| Service | Tables / Entities Owned | ORM Framework | Caching | Notes |
|---|---|---|---|---|
| Infrastructure / CatalogContext | CatalogItem, CatalogBrand, CatalogType, Basket, BasketItem, Order, OrderItem | EF Core | None in persistence layer | Shared by Web and PublicApi through repository interfaces |
| Infrastructure / AppIdentityDbContext | ASP.NET Core Identity users, roles, claims, logins, and tokens | EF Core Identity | Identity framework/cache services | Separate context and migration history |
| ApplicationCore | Domain aggregates and repository abstractions | No direct ORM | None | Business rules and specifications; persisted by Infrastructure |
| Web / Blazor Admin | No independently owned database tables | EF Core via shared services / HTTP | IMemoryCache and browser local storage | Catalog view caching only |

## Entity Model

```mermaid
erDiagram
    CatalogBrand ||--o{ CatalogItem : "brands"
    CatalogType ||--o{ CatalogItem : "classifies"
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
        string Name
        decimal Price
        int CatalogBrandId FK
        int CatalogTypeId FK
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
    }
    Order {
        int Id PK
        string BuyerId
        datetime OrderDate
        string ShipToAddress
    }
    OrderItem {
        int Id PK
        int OrderId FK
        int CatalogItemId
        int Units
    }
```

`OrderItem` stores a snapshot of ordered catalog data through an owned value object, and `Order` owns its shipping address. `BuyerId` values associate baskets and orders with identity users logically; no explicit EF foreign-key relationship to the Identity context was identified. `BasketItem.CatalogItemId` and the order's item snapshot are not modeled as catalog foreign keys.

## Key Repository Methods

| Service | Repository / Query | Notable Methods | Purpose |
|---|---|---|---|
| Infrastructure | `EfRepository<T>` implementing `IRepository<T>` | Inherited `GetByIdAsync`, `ListAsync`, `FirstOrDefaultAsync`, `AddAsync`, `UpdateAsync`, `DeleteAsync` | Generic EF Core repository operations over `CatalogContext` |
| ApplicationCore | `BasketWithItemsSpecification` | Query by basket ID or buyer ID, including basket items | Basket load/update and checkout |
| ApplicationCore | `CatalogItemsSpecification` | List by a set of catalog item IDs | Resolves catalog snapshots for an order |
| ApplicationCore | Catalog filter/pagination specifications | Brand/type filtering and paging | Catalog browsing |
| Infrastructure | `BasketQueryService` | `CountTotalBasketItems(username)` | Basket count for presentation |

The generic repository inherits standard operations; custom query shapes are primarily represented by specification classes.

## Caching Strategy

The Web application uses `IMemoryCache` for catalog view data with a 30-second sliding expiration. Blazor Admin stores catalog lists in browser local storage and refreshes entries after one minute or following a catalog change. A separate in-memory cache is used for authentication revocation markers. No distributed cache, database query cache, or second-level EF cache was identified.

## Data Ownership Boundaries

Catalog, basket, and order data share the catalog database, while identity data uses a separate database/context. Web and PublicApi share repository implementations and therefore access the same application data store; there is no database-per-microservice boundary or cross-service database API. The Blazor Admin composes catalog screens from PublicApi responses, but there is no multi-service data aggregation.

### Data Classification & Sensitivity

| Entity | Sensitive Fields | Classification | Controls in Place |
|---|---|---|---|
| Identity user | User name and email address | PII | ASP.NET Core Identity password hashing; no field-level encryption or masking configured in application source |
| Order | Buyer identifier and shipping address | PII | Authorization applies to order views; no explicit field-level encryption or masking configured |
| Basket | Buyer identifier | PII-linked identifier | No explicit field-level encryption or masking configured |
| Payment data | No payment-card entity or card fields detected | None / no PCI data found | No card-data handling detected |
| Catalog entities | Product descriptions, names, prices, image URI | None identified | No sensitive data controls required by the discovered model |
