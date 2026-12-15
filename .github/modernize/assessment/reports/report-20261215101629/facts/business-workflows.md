# Core Business Workflows

eShopOnWeb supports browsing a product catalog, managing a shopping basket, and checking out into a customer order. Administrators maintain catalog entries through the hosted Blazor UI and Public API.

## Domain Entities

| Entity | Service / Bounded Context | Description | Key Relationships |
|---|---|---|---|
| CatalogItem | Catalog | A product offered for sale | Classified by CatalogType and CatalogBrand |
| CatalogBrand | Catalog | Product brand grouping | Has many catalog items |
| CatalogType | Catalog | Product category/type | Has many catalog items |
| Basket | Shopping | A buyer's current, changeable selection | Contains BasketItems; identified by buyer ID |
| BasketItem | Shopping | Quantity and price for one basket line | Belongs to a Basket |
| Order | Order Management | A submitted purchase with shipping details | Contains OrderItems; associated with a buyer ID |
| OrderItem | Order Management | A purchased line retaining a snapshot of catalog details | Belongs to an Order |
| ApplicationUser | Identity | A registered shopper or administrator | Buyer ID is stored by baskets and orders |

## Service-to-Domain Mapping

| Service | Domain Context | Owned Entities | External Dependencies |
|---|---|---|---|
| Web | Storefront and checkout | No separate entities; orchestrates application services | ApplicationCore, Infrastructure, Identity |
| PublicApi | Catalog and authentication | No separate entities; API contracts map shared domain entities | ApplicationCore, Infrastructure, Identity |
| ApplicationCore | Catalog, Shopping, Order Management | Domain entities and aggregates | Repository abstractions |
| Infrastructure | Persistence and Identity | EF Core contexts and data mapping | SQL Server / EF Core |
| Blazor Admin | Catalog administration | API DTOs/client state | PublicApi over HTTP |

The Web and PublicApi share a single catalog repository/data boundary. Blazor Admin uses PublicApi for catalog operations; no distributed event or cross-service database flow was identified.

## Primary Workflows

### Workflow 1: Browse and filter the catalog

1. A visitor opens the storefront catalog.
2. The Web presentation service requests catalog items using the selected page and filters.
3. ApplicationCore specifications filter by brand/type and page the result.
4. Infrastructure reads catalog items and related brand/type data from the catalog database.
5. The Web layer maps the results for display; catalog view results may be served from a short-lived cache.

### Workflow 2: Maintain catalog items

1. An administrator uses the hosted Blazor Admin UI.
2. The client calls PublicApi endpoints to list, create, update, or delete catalog items.
3. The API requires administrator authorization for mutations and uses the shared repository to persist changes.
4. The client refreshes its local catalog cache after a successful mutation.

### Workflow 3: Submit a checkout

1. The customer must be authenticated to access checkout.
2. Checkout applies submitted basket quantities and asks OrderService to create an order.
3. OrderService loads the basket and rejects a missing or empty basket.
4. It loads current catalog items for the basket lines, creates order-line snapshots, and persists the order with shipping details.
5. After successful order creation, CheckoutModel deletes the basket and redirects to the success page.

The checkout handler currently constructs a fixed sample shipping address. No payment authorization or payment processor call was identified.

### Workflow 4: Transfer an anonymous basket

When an anonymous visitor signs in, the basket service locates the anonymous basket, creates or loads the user basket, copies the lines, persists the user basket, and deletes the anonymous basket.

## Cross-Service Data Flows

Blazor Admin requests catalog data from PublicApi and renders the returned DTOs; catalog mutations also go through the API. Web storefront and checkout flows call ApplicationCore in-process. There is no multi-service aggregation, asynchronous messaging, or downstream service fallback. All core catalog, basket, and order persistence is through the shared Infrastructure repository layer.

## Business Workflow Sequence

```mermaid
sequenceDiagram
    participant Customer
    participant Web as "Web Checkout"
    participant BasketSvc as "BasketService"
    participant OrderSvc as "OrderService"
    participant Repo as "EF Repository"
    participant Db as "Catalog Database"

    Customer->>Web: Open authenticated checkout
    Web->>BasketSvc: Load current basket
    BasketSvc->>Repo: Read basket and basket items
    Repo->>Db: Query basket
    Db-->>Repo: Basket contents
    Repo-->>BasketSvc: Current basket
    BasketSvc-->>Web: Basket view model
    Customer->>Web: Submit checkout quantities
    Web->>BasketSvc: Set basket quantities
    BasketSvc->>Repo: Update basket
    Repo->>Db: Save quantity updates
    Web->>OrderSvc: Create order for basket
    OrderSvc->>Repo: Load basket and catalog items
    Repo->>Db: Query basket and products
    Db-->>Repo: Basket and catalog data
    Repo-->>OrderSvc: Current data
    alt Basket has items
        OrderSvc->>OrderSvc: Create order and item snapshots
        OrderSvc->>Repo: Persist order
        Repo->>Db: Insert order and order lines
        Db-->>Repo: Order saved
        Web->>BasketSvc: Delete submitted basket
        BasketSvc->>Repo: Remove basket
        Repo->>Db: Delete basket
        Web-->>Customer: Redirect to order success
    else Basket is empty
        OrderSvc-->>Web: EmptyBasketOnCheckoutException
        Web-->>Customer: Return to basket
    end
```

## Business Rules & Decision Logic

- Checkout is authorized and rejects an empty basket before order creation.
- Basket quantity updates and anonymous-to-user transfer are handled by BasketService.
- Orders copy product identity/name/image data into order-line snapshots so the order retains the purchase-time presentation data.
- Catalog filtering and paging use specifications; product brand/type relationships are maintained by EF Core mappings.
- Identity roles distinguish administrators for catalog mutations; account and two-factor operations are handled by ASP.NET Core Identity.
- Order creation is persisted before the submitted basket is deleted. No payment state machine, distributed transaction, or compensating event flow was found.
