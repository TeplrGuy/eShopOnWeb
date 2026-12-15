# Core Business Workflows

eShopOnWeb is a reference e-commerce storefront where shoppers browse a product catalog, build a shopping basket (as a guest or signed-in buyer), check out to place an order, and review past orders; administrators separately manage catalog content.

## Domain Entities

| Entity | Service / Bounded Context | Description | Key Relationships |
|---|---|---|---|
| CatalogItem | Catalog Management | A sellable product shown in the storefront | Belongs to one CatalogBrand and one CatalogType; referenced by BasketItem and CatalogItemOrdered |
| CatalogBrand | Catalog Management | Brand/manufacturer used to classify and filter products | Classifies many CatalogItems |
| CatalogType | Catalog Management | Product category used to classify and filter products | Classifies many CatalogItems |
| Basket (BasketAggregate root) | Basket Management | A shopper's in-progress basket, owned by either an anonymous cookie identity or an authenticated buyer | Aggregates BasketItems; identified by a buyer/anonymous username; converted into an Order at checkout |
| BasketItem | Basket Management | A line item in a basket capturing a chosen product, quantity, and price snapshot | Belongs to one Basket; references a CatalogItem by id |
| Buyer (BuyerAggregate root) | Buyer/Identity Management | The purchasing identity linked to an authenticated user account | Owns PaymentMethods; referenced by Order and Basket via BuyerId |
| PaymentMethod | Buyer/Identity Management | A stored payment method associated with a buyer | Belongs to one Buyer |
| Order (OrderAggregate root) | Order Management | A confirmed purchase created from a checked-out basket | Aggregates OrderItems; references BuyerId and a shipping Address |
| OrderItem | Order Management | A purchased line item preserving ordered quantity and unit price at time of sale | Belongs to one Order; embeds a CatalogItemOrdered snapshot |
| CatalogItemOrdered | Order Management | A denormalized snapshot of a catalog item (name/picture) at the moment of ordering, decoupling order history from future catalog changes | Embedded value object within OrderItem |
| Address | Order Management | Shipping address captured on an order | Embedded value object within Order |
| ApplicationUser (Identity) | Identity/Authentication | ASP.NET Core Identity user account used for authentication | Linked to a Buyer via IdentityGuid/username |

## Service-to-Domain Mapping

| Service | Domain Context | Owned Entities | External Dependencies |
|---|---|---|---|
| Web (Razor Pages/Blazor Admin host) | Storefront UX, Basket, Checkout orchestration, Admin catalog management | Basket (via IBasketService), read-only Catalog views, Order views (via MediatR queries) | ApplicationCore services/repositories, Infrastructure (EF Core), ASP.NET Core Identity |
| PublicApi | Catalog Management (CRUD), Authentication token issuance | CatalogItem, CatalogBrand, CatalogType | ApplicationCore repositories, Infrastructure (EF Core), Identity for auth tokens |
| ApplicationCore | Core business/domain logic shared by Web and PublicApi | Basket, Buyer, Order, CatalogItem/Brand/Type (domain model, services, specifications) | None (pure domain + abstractions; infrastructure injected via interfaces) |
| Infrastructure | Persistence and cross-cutting technical concerns | EF Core DbContext/repositories, Identity store, logging | SQL Server/SQLite via EF Core |

Note: eShopOnWeb is a modular monolith, not a microservices system. "Services" above are logical layers/bounded contexts within a single deployable solution (Web and PublicApi share the same ApplicationCore/Infrastructure domain and database), not independently deployed services.

## Primary Workflows

### Workflow 1: Browse Catalog and Add Item to Basket

1. Shopper (anonymous or signed-in) requests the catalog `Index` page; `CatalogViewModelService` (wrapped by `CachedCatalogViewModelService`) returns paged items filterable by brand/type, with results served from cache to reduce database load.
2. Shopper submits "Add to basket" (`POST /Basket` with `CatalogItemViewModel`). The page resolves the shopper's identity: if authenticated, the username is used; if anonymous, a persistent GUID basket cookie (`BASKET_COOKIENAME`) is read or created (10-year expiry).
3. `BasketService.AddItemToBasket` loads the shopper's basket via `BasketWithItemsSpecification`, creating a new `Basket` if none exists, then calls `Basket.AddItem`, which either increments quantity on an existing line (same `CatalogItemId`) or adds a new `BasketItem`.
4. Updated basket is persisted and the basket view is re-rendered showing total items.

### Workflow 2: Update Basket Quantities

1. Shopper edits quantities in the basket page and submits `OnPostUpdate`.
2. `BasketService.SetQuantities` loads the basket, applies requested quantities per line item (`BasketItem.SetQuantity`), then calls `Basket.RemoveEmptyItems` to drop any line reduced to zero quantity.
3. Basket is persisted and the view model is refreshed.

### Workflow 3: Checkout and Place Order

This is the primary end-to-end business workflow, spanning basket finalization, order creation, and basket cleanup.

1. Shopper navigates to `Checkout` (requires authentication). The basket is resolved for the signed-in user (`GetOrCreateBasketForUser`).
2. On submit, quantities from the checkout form are applied via `BasketService.SetQuantities` (same update logic as Workflow 2).
3. `OrderService.CreateOrderAsync` is invoked with the basket id and a shipping address:
   - Loads the basket with items; **Guard Clause** rejects a null basket and enforces the "empty basket on checkout" business rule — checkout cannot proceed with zero items.
   - Loads full `CatalogItem` details for every basket line (price/name/picture) to build immutable `CatalogItemOrdered` snapshots, decoupling the order record from future catalog edits.
   - Constructs `OrderItem`s from the basket lines and catalog snapshots, then creates a new `Order` aggregate (buyer id, shipping address, items) and persists it.
4. On success, the originating basket is deleted (`DeleteBasketAsync`) and the shopper is redirected to the `Success` page.
5. On failure due to an empty basket, `EmptyBasketOnCheckoutException` is caught and the shopper is redirected back to the basket page instead of being shown a generic error — a business-relevant recovery path.

### Workflow 4: Sign In and Basket Transfer (Guest-to-Buyer Merge)

1. Anonymous shopper builds a basket under a cookie-based GUID identity, then logs in.
2. On successful login, if an anonymous basket cookie is present and is a valid GUID (not already a real username), `BasketService.TransferBasketAsync` merges the anonymous basket's items into the authenticated user's basket (creating one if needed), preserving quantities and prices, then deletes the anonymous basket.
3. The anonymous basket cookie is cleared so subsequent requests use the authenticated identity only.
4. This ensures no basket contents are lost when a shopper transitions from guest browsing to an authenticated session.

### Workflow 5: View Order History and Order Detail

1. Authenticated user requests `MyOrders`; `GetMyOrders` query (MediatR) returns a summarized list of the user's past orders (order date, total, item count) sourced from the Order aggregate.
2. User requests order `Detail` for a specific order id; `GetOrderDetails` query returns the full order (shipping address, line items, computed total) scoped to the requesting user — returning "not found" if the order does not belong to them, enforcing resource-ownership authorization.

### Other Workflows

- **Catalog administration (Admin area / PublicApi CRUD endpoints)**: Administrators create, update, and delete `CatalogItem`/brand/type records, including image validation on item pictures (`ImageValidators`). These are primarily CRUD operations with validation rather than multi-step business processes.
- **Authentication token issuance (PublicApi `AuthenticateEndpoint`)**: Exchanges user credentials for an identity token used by API clients; delegates to `ITokenClaimsService`/ASP.NET Identity rather than custom business logic.

## Cross-Service Data Flows

eShopOnWeb does not use a gateway-aggregation microservices pattern; Web and PublicApi both call directly into the shared `ApplicationCore` domain/services layer and a single relational database via `Infrastructure` repositories, so there is no network-level service composition or circuit-breaker fallback.

The business-relevant composition patterns that do exist are intra-process:

- **Order creation composition**: `OrderService.CreateOrderAsync` joins two sources before persisting — basket line items (quantity/price selected by the shopper) and current `CatalogItem` records (authoritative name/picture) — merging them into immutable `CatalogItemOrdered` snapshots on each `OrderItem`. This protects historical orders from later catalog changes (price/name/image edits).
- **Guest-to-buyer identity merge**: Basket data keyed by an anonymous cookie identity is merged into the authenticated buyer's basket at login time (Workflow 4), unifying two previously separate data owners (anonymous session vs. authenticated buyer) into one.
- **Cached catalog reads**: Catalog browsing reads (`CachedCatalogViewModelService`) are served from an in-memory cache in front of the catalog query service, reducing repeated database round-trips for brand/type/paged-item lookups; cache misses fall through transparently to the underlying service with no business-visible degradation.

## Business Workflow Sequence

```mermaid
sequenceDiagram
    participant Shopper
    participant BasketPage as "Basket/Checkout Page"
    participant BasketSvc as "Basket Service"
    participant OrderSvc as "Order Service"
    participant Catalog as "Catalog Repository"
    participant DB as "Database"

    Shopper->>BasketPage: Add items to basket
    BasketPage->>BasketSvc: AddItemToBasket(username, item, price, qty)
    BasketSvc->>DB: Load or create basket
    BasketSvc->>BasketSvc: Basket.AddItem (merge qty on duplicate item)
    BasketSvc->>DB: Save basket
    BasketSvc-->>BasketPage: Updated basket

    Shopper->>BasketPage: Submit checkout (shipping address)
    BasketPage->>BasketSvc: SetQuantities(basketId, quantities)
    BasketSvc->>BasketSvc: RemoveEmptyItems (qty = 0)
    BasketSvc->>DB: Save updated basket

    BasketPage->>OrderSvc: CreateOrderAsync(basketId, address)
    OrderSvc->>DB: Load basket with items
    alt Basket has items
        OrderSvc->>Catalog: Load CatalogItems for basket lines
        Catalog-->>OrderSvc: Current price/name/picture
        OrderSvc->>OrderSvc: Build CatalogItemOrdered snapshots + OrderItems
        OrderSvc->>OrderSvc: Create Order aggregate (BuyerId, Address, Items)
        OrderSvc->>DB: Persist Order
        OrderSvc-->>BasketPage: Order created
        BasketPage->>BasketSvc: DeleteBasketAsync(basketId)
        BasketSvc->>DB: Delete basket
        BasketPage-->>Shopper: Redirect to Success page
    else Basket is empty
        OrderSvc-->>BasketPage: EmptyBasketOnCheckoutException
        Note over BasketPage: Business rule - checkout blocked with no items
        BasketPage-->>Shopper: Redirect to Basket page
    end
```

## Business Rules & Decision Logic

**Business Rules:**
- **Empty basket guard**: Checkout cannot proceed when the basket has zero items; `Guard.Against.EmptyBasketOnCheckout` throws `EmptyBasketOnCheckoutException`, which the Checkout page catches to redirect the shopper back to their basket instead of failing hard.
- **Required identity/address guards**: `Buyer` requires a non-empty identity, `Order` requires a non-empty `BuyerId`; `Guard.Against.Null`/`NullOrEmpty` enforce these invariants at construction time.
- **Basket line consolidation**: Adding a catalog item already present in the basket increments its quantity rather than creating a duplicate line (`Basket.AddItem`).
- **Zero-quantity pruning**: Setting a basket line's quantity to zero removes it from the basket (`Basket.RemoveEmptyItems`) rather than leaving an empty line.
- **Order price/name immutability**: Order line items snapshot the catalog item's name/picture/price at time of purchase (`CatalogItemOrdered`, `OrderItem`), so later catalog edits never retroactively change historical orders.
- **Computed order total**: `Order.Total()` derives the order total by summing `UnitPrice * Units` across order items rather than storing a persisted total.
- **Guest basket identity**: Anonymous shoppers are tracked via a long-lived GUID cookie; a basket's "username" is either this GUID or the authenticated user's username (`Basket.SetNewBuyerId` reassigns ownership during transfer/login).
- **Order ownership authorization**: Order detail lookups are scoped to the requesting user's identity; orders belonging to other users are not returned.

**Cross-Cutting Concerns:**
- **Transactions**: Each service method (`AddItemToBasket`, `SetQuantities`, `CreateOrderAsync`) performs its load/mutate/save sequence through repository calls backed by EF Core's unit-of-work `DbContext`, with changes committed per request.
- **Error handling**: Domain-specific exceptions (`EmptyBasketOnCheckoutException`, `BasketNotFoundException`, `DuplicateException`) communicate business-rule violations distinctly from generic errors, enabling targeted UI redirects (e.g., back to basket) rather than failure pages.
- **Authorization**: `OrderController` and `CheckoutModel` require authentication (`[Authorize]`); order history/detail queries are implicitly scoped to the authenticated username, preventing cross-buyer data access.
- **Audit/logging**: `IAppLogger` logs basket quantity changes and checkout failures (e.g., empty-basket warnings) for operational traceability.
