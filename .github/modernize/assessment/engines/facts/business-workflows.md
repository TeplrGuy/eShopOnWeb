# Core Business Workflows

eShopOnWeb supports browsing a product catalog, managing a shopping basket, and placing orders. Administrators maintain catalog entries, while customers use account and order-management features.

## Domain Entities

| Entity | Service or bounded context | Description | Key relationships |
|---|---|---|---|
| CatalogItem | Catalog | A product offered for sale | Categorized by a brand and type; referenced by basket items and copied into order snapshots |
| CatalogBrand | Catalog | A catalog product brand | Classifies catalog items |
| CatalogType | Catalog | A catalog product category | Classifies catalog items |
| Basket | Shopping basket | A buyer's current collection of selected products | Contains basket items and is associated with a buyer identifier |
| BasketItem | Shopping basket | A product selection and quantity in a basket | Belongs to a basket and refers to a catalog item identifier |
| Order | Ordering | A submitted purchase with a shipping address | Contains order items and is associated with a buyer identifier |
| OrderItem | Ordering | A purchased line item | Belongs to an order and includes an order-time catalog snapshot |
| Buyer | Customer identity domain model | Represents a customer identity reference | Defines a relationship to payment methods in the domain model |
| PaymentMethod | Payment domain model | Represents a payment-method reference and limited card metadata | Belongs to a Buyer in the domain model; not registered in the inspected `CatalogContext` |
| ApplicationUser | Account management | An ASP.NET Core Identity user | User identity and account records used by protected Web flows |

## Service-to-Domain Mapping

| Service or module | Domain context | Owned entities | External dependencies |
|---|---|---|---|
| Web | Storefront, basket, ordering, and account management | No distinct persistence ownership; uses shared application services and contexts | Public API for Admin UI hosting/configured client interactions |
| Public API | Catalog and authentication contracts | No distinct persistence ownership; uses shared repositories and contexts | SQL Server contexts |
| Blazor Admin | Catalog administration client | No server-side entity ownership | Public API |
| ApplicationCore | Catalog, shopping basket, and ordering | Domain aggregates and service interfaces | Repository abstractions |
| Infrastructure | Catalog and identity persistence | EF-backed catalog, basket, order, and Identity records | SQL Server or configured in-memory providers |

The Web and Public API share repository abstractions and the same logical catalog and identity stores. The Blazor Admin browser client calls the Public API; there is no separate backend service-to-service composition layer.

## Primary Workflows

### Workflow 1: Add products and update a basket

1. A visitor selects a catalog item from the storefront and submits it to the basket page.
2. The Web application loads the catalog item and obtains the visitor's basket, creating an anonymous basket identifier when needed.
3. `BasketService` loads or creates the buyer's basket and adds the item. If the item is already present, its quantity is increased rather than creating another line.
4. Basket updates apply requested quantities and remove zero-quantity items. A signed-in user's basket can absorb an anonymous basket during account transition, after which the anonymous basket is removed.
5. The updated basket is mapped to the storefront view.

### Workflow 2: Place an order

1. An authenticated customer opens the checkout page and submits basket quantities.
2. The Web page validates the request model and applies the requested quantities.
3. `OrderService` loads the basket and rejects an empty basket with `EmptyBasketOnCheckoutException`.
4. The service loads catalog items for the basket, creates immutable order-time product snapshots, and constructs an `Order` with the buyer identifier, shipping address, and line items.
5. The order is saved; the basket is then deleted and the customer is redirected to the success page. An empty-basket error returns the customer to the basket page.

The current checkout page supplies a sample shipping address and does not invoke a payment service.

### Workflow 3: Maintain the catalog

1. The Blazor Admin client requests catalog items and lookup data from the Public API.
2. Administrators create, update, or delete items through catalog API operations protected by the administrator role.
3. The Public API checks for a duplicate name during creation, applies catalog entity rules when updating, persists changes through the repository, and returns a catalog response.
4. The Admin client refreshes its local catalog cache after a mutation.

## Cross-Service Data Flows

The Blazor Admin client is the only identified client-to-service flow: it calls the Public API for catalog reads and administrative changes. Web and Public API use shared repository and database abstractions rather than calling one another for catalog data. Orders retain a snapshot of product name and image information; basket lines store catalog item identifiers and prices. No gateway aggregation, cross-service batch lookup, broker, or circuit-breaker fallback was found.

## Business Workflow Sequence

```mermaid
sequenceDiagram
    participant Customer
    participant Web as "Web checkout"
    participant Basket as "BasketService"
    participant Orders as "OrderService"
    participant Catalog as "Catalog repository"
    participant Store as "SQL Server"

    Customer->>Web: Submit checkout and basket quantities
    Web->>Basket: Save requested quantities
    Basket->>Store: Update basket and remove zero lines
    Store-->>Basket: Updated basket
    Web->>Orders: Create order for basket
    Orders->>Store: Load basket with items
    Store-->>Orders: Basket contents
    alt Basket has no items
        Orders-->>Web: EmptyBasketOnCheckoutException
        Web-->>Customer: Return to basket
    else Basket has items
        Orders->>Catalog: Load matching catalog items
        Catalog->>Store: Read item snapshots
        Store-->>Catalog: Current product details
        Catalog-->>Orders: Items for order snapshots
        Orders->>Store: Save order with address and line items
        Store-->>Orders: Order persisted
        Web->>Basket: Delete submitted basket
        Basket->>Store: Remove basket
        Web-->>Customer: Redirect to order success
    end
```

## Business Rules & Decision Logic

- Adding a product already present in a basket increases its quantity; updating quantities removes lines with quantity zero.
- Checkout requires a non-empty basket. `EmptyBasketOnCheckoutException` routes the customer back to the basket.
- Product updates require non-empty name and description and a positive price; brand and type identifiers must be nonzero.
- Catalog creation checks for an existing item with the same name and raises a duplicate-item exception.
- An order requires a buyer identifier and stores the product name and image as an order-time snapshot. Its total is calculated from each line's unit price multiplied by units.
- Order history and account-management pages require authentication. Catalog write operations require the administrators role.
- The checkout flow has no payment authorization, shipment state machine, or external payment integration identified in the inspected code.
- The order save and basket deletion are separate repository operations; no explicit encompassing transaction or compensating workflow was identified.
- The API exception middleware handles API exceptions, while the Web checkout explicitly handles the empty-basket business exception. No business audit/event pipeline or message-driven workflow was identified.
