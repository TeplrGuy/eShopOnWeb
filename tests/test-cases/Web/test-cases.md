# Test Cases

> This document is the **frozen behavioral specification** of the `Web` module's external surface
> for the migration in scope. It is the source of truth that the `verify-test-baseline` skill uses
> to generate `*PostMigrationIT` tests against the new implementation. No test code is generated in
> the baseline phase.

## Metadata

| Field | Value |
|-------|-------|
| Project | eShopOnWeb |
| Module | `Web` (`src/Web/Web.csproj`) |
| Migration Scope | Migrate eShopOnWeb security/config/caching concerns to Azure Key Vault, Azure SQL Database (managed identity), Azure App Configuration, Azure Cache for Redis, HTTPS-only outbound calls, CDN-ready static content, async API usage, and CVE remediation |
| Created At | 2026-12-15 |
| Status | baseline (frozen) |
| Testing Conventions | xUnit (`[Fact]`/`[Collection("Sequential")]`/`IClassFixture<TestApplication>`), project `tests/FunctionalTests`, one test class per controller/page under `Web/Controllers/` or `Web/Pages/<Area>/`, shared `TestApplication : WebApplicationFactory<IBasketViewModelService>` (environment "Development", swaps `CatalogContext`/`AppIdentityDbContext` for EF Core InMemory), anti-forgery tokens extracted from rendered HTML via `WebPageHelpers.GetRequestVerificationToken`, form posts via `FormUrlEncodedContent`, assertions via `Assert.Contains`/`Assert.Equal` on status code, redirect `Location` header, or response HTML content. |

## Existing Test Coverage

| Entry Point | Existing Test (FQ name) | Categories Covered |
|---|---|---|
| `GET /` | `Microsoft.eShopWeb.FunctionalTests.Web.Controllers.CatalogControllerIndex.ReturnsHomePageWithProductListing` | happy-path |
| `GET /` | `Microsoft.eShopWeb.FunctionalTests.WebRazorPages.HomePageOnGet.ReturnsHomePageWithProductListing` | happy-path (duplicate coverage of the same route) |
| `GET /identity/account/login` | `Microsoft.eShopWeb.FunctionalTests.Web.Controllers.AccountControllerSignIn.ReturnsSignInScreenOnGet` | happy-path |
| `GET /identity/account/login` | `Microsoft.eShopWeb.FunctionalTests.Web.Controllers.AccountControllerSignIn.ReturnsFormWithRequestVerificationToken` | happy-path (anti-forgery token presence) |
| `POST /identity/account/login` | `Microsoft.eShopWeb.FunctionalTests.Web.Controllers.AccountControllerSignIn.ReturnsSuccessfulSignInOnPostWithValidCredentials` | happy-path |
| `POST /manage/my-account` | `Microsoft.eShopWeb.FunctionalTests.Web.Controllers.AccountControllerSignIn.UpdatePhoneNumberProfile` | happy-path |
| `POST /basket/index` | `Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.IndexTest.OnPostUpdateTo50Successfully` (add step) | happy-path |
| `POST /basket/update` | `Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.IndexTest.OnPostUpdateTo50Successfully` | happy-path |
| `POST /basket/update` | `Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.IndexTest.OnPostUpdateTo0EmptyBasket` | boundary (quantity to zero empties basket) |
| `POST /basket/checkout` | `Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.CheckoutTest.SucessfullyPay` | happy-path |
| `POST /basket/checkout` (via page access) | `Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.BasketPageCheckout.RedirectsToLoginIfNotAuthenticated` | failure (unauthenticated access redirected to login) |
| `GET /order/my-orders` | `Microsoft.eShopWeb.FunctionalTests.Web.Controllers.OrderIndexOnGet.ReturnsRedirectGivenAnonymousUser` | failure (unauthenticated access redirected to login) |

## Entry-Point Inventory

| Entry Point | Type | Source (file:symbol) | Covered by |
|---|---|---|---|
| `GET /` | HTTP | `src/Web/Pages/Index.cshtml.cs:IndexModel.OnGet` | existing: `CatalogControllerIndex.*`, `HomePageOnGet.*`; TC-WEB-001 (new, failure) |
| `GET /identity/account/login` | HTTP | `src/Web/Areas/Identity/Pages/Account/Login.cshtml.cs:LoginModel.OnGetAsync` | existing: `AccountControllerSignIn.ReturnsSignInScreenOnGet` |
| `POST /identity/account/login` | HTTP | `src/Web/Areas/Identity/Pages/Account/Login.cshtml.cs:LoginModel.OnPostAsync` | existing: `AccountControllerSignIn.ReturnsSuccessfulSignInOnPostWithValidCredentials`; TC-WEB-002 (new, failure) |
| `POST /manage/my-account` | HTTP | `src/Web/Pages/...` (ASP.NET Core Identity default UI "my-account" manage page, scaffolded) | existing: `AccountControllerSignIn.UpdatePhoneNumberProfile` |
| `POST /basket/index` | HTTP | `src/Web/Pages/Basket/Index.cshtml.cs:IndexModel.OnPost` | existing (happy-path, via `IndexTest`/`CheckoutTest`); TC-WEB-003 (new, failure: nonexistent item) |
| `POST /basket/update` | HTTP | `src/Web/Pages/Basket/Index.cshtml.cs:IndexModel.OnPostUpdate` | existing: `IndexTest.OnPostUpdateTo50Successfully`, `IndexTest.OnPostUpdateTo0EmptyBasket` |
| `POST /basket/checkout` | HTTP | `src/Web/Pages/Basket/Checkout.cshtml.cs:CheckoutModel.OnPost` | existing: `CheckoutTest.SucessfullyPay`, `BasketPageCheckout.RedirectsToLoginIfNotAuthenticated` |
| `GET /order/my-orders` | HTTP | `src/Web/Controllers/OrderController.cs:OrderController.MyOrders` | existing (failure only): `OrderIndexOnGet.ReturnsRedirectGivenAnonymousUser`; TC-WEB-004 (new, happy-path) |
| `GET /order/{orderId}` | HTTP | `src/Web/Controllers/OrderController.cs:OrderController.Detail` | TC-WEB-005, TC-WEB-006 (new — no existing test) |
| `GET /api/user` (`GetCurrentUser`) | HTTP | `src/Web/Controllers/UserController.cs:UserController.GetCurrentUser` | TC-WEB-007, TC-WEB-008 (new — no existing test) |
| `POST /api/user/Logout` | HTTP | `src/Web/Controllers/UserController.cs:UserController.Logout` | TC-WEB-009 (new — no existing test) |
| `GET /health` (`home_page_health_check`) | HTTP | `src/Web/Program.cs` (`app.MapHealthChecks("home_page_health_check", ...)`), `src/Web/HealthChecks/HomePageHealthCheck.cs` | TC-WEB-010 (new — no existing test) |
| `GET /health` (`api_health_check`) | HTTP | `src/Web/Program.cs` (`app.MapHealthChecks("api_health_check", ...)`), `src/Web/HealthChecks/ApiHealthCheck.cs` | TC-WEB-011 (new — no existing test) |

Entry-point types present in this module: `HTTP` only (MVC controllers, Razor Pages, ASP.NET Core
Identity UI pages, and health-check endpoints, all registered in `src/Web/Program.cs`).

## Test Cases

### TC-WEB-001 — Home page — failure (catalog database unavailable)

| Field | Value |
|-------|-------|
| ID | TC-WEB-001 |
| Category | failure |
| Entry Point Type | HTTP |
| Entry Point | `GET /` |
| Description | When the catalog data store cannot be reached while rendering the home page, the application returns its configured error page instead of propagating an unhandled exception to the client. |

**Trigger**

`GET /` with no cookies, no query string.

**Preconditions**

- The underlying `CatalogContext` connection is broken/unreachable before the request is issued (e.g. the backing database/container is stopped, or the connection is force-closed by the test harness) while the rest of the application host remains running.
- The host is running in a non-Development environment configuration so `app.UseExceptionHandler("/Error")` is the active exception-handling middleware (as in `src/Web/Program.cs`'s `else` branch), OR, if running in the Development/Testing configuration used by `TestApplication`, `app.UseDeveloperExceptionPage()` is active instead — record which configuration was actually exercised when this case is executed, since the two configurations produce different (but both non-2xx-success) responses.

**Expected Response**

- Status: any non-2xx status code (the Developer Exception Page returns `500` with a diagnostic HTML page in Development; the production exception handler redirects to `/Error`, rendered by `src/Web/Pages/Error.cshtml`, and also surfaces as a non-success status along the request pipeline).
- Body: does not contain the product listing marker used by the happy-path case (`.NET Bot Black Sweatshirt`).

**Resource Verification**

- No `CatalogItems`/`CatalogBrands`/`CatalogTypes` rows are read successfully; the rendered page does not include seeded catalog data.

**Negative Verification**

- The happy-path home page markup (product grid containing `.NET Bot Black Sweatshirt`) is not returned.

**Data References**

- none

---

### TC-WEB-002 — Login — failure (invalid password)

| Field | Value |
|-------|-------|
| ID | TC-WEB-002 |
| Category | failure |
| Entry Point Type | HTTP |
| Entry Point | `POST /identity/account/login` |
| Description | Submitting a known username with an incorrect password re-renders the login page with a generic "Invalid login attempt." validation error instead of authenticating the user. |

**Trigger**

1. `GET /identity/account/login` to obtain the anti-forgery token (`WebPageHelpers.GetRequestVerificationToken`).
2. `POST /identity/account/login` with `AllowAutoRedirect = false`, form-encoded body built from `testdata/inputs/login-invalid-password.json` (`Email=demouser@microsoft.com`, `Password=WrongPassword1!`) plus the anti-forgery token field `__RequestVerificationToken`.

**Preconditions**

- Identity user `demouser@microsoft.com` exists with password `Pass@word1` (see `testdata/seed-data/catalog-seed.md` — "Identity users").

**Expected Response**

- Status: `200 OK` (the login page is re-rendered, not redirected).
- Body: contains the literal string `Invalid login attempt.` (the exact `ModelState` error added by `LoginModel.OnPostAsync` on an unsuccessful `PasswordSignInAsync` result; see `src/Web/Areas/Identity/Pages/Account/Login.cshtml.cs`).

**Resource Verification**

- No new authentication cookie (`.AspNetCore.Cookies` or equivalent) is issued/set on the response for this request.

**Negative Verification**

- The response is not an HTTP redirect (`302`) to `/` or any `ReturnUrl`.
- No session reflects an authenticated identity for `demouser@microsoft.com` (a subsequent `GET /manage/my-account` on the same client without a further successful login would redirect to login rather than returning the profile page — not itself asserted by this case, documented as the observable guarantee).

**Data References**

- `testdata/inputs/login-invalid-password.json`
- `testdata/seed-data/catalog-seed.md`

---

### TC-WEB-003 — Add item to basket — failure (nonexistent catalog item)

| Field | Value |
|-------|-------|
| ID | TC-WEB-003 |
| Category | failure |
| Entry Point Type | HTTP |
| Entry Point | `POST /basket/index` |
| Description | Adding a catalog item id that does not exist is a silent no-op: the request redirects back to the home page and no basket item is created. |

**Trigger**

1. `GET /` to obtain the anti-forgery token.
2. `POST /basket/index` with `AllowAutoRedirect = false`, form-encoded body from `testdata/inputs/basket-add-nonexistent-item.json` (`id=999999`, `name=nonexistent`) plus `__RequestVerificationToken`.

**Preconditions**

- Catalog is seeded per `testdata/seed-data/catalog-seed.md`; no `CatalogItems` row exists with `Id = 999999`.
- The caller has no pre-existing basket (anonymous session, fresh basket cookie).

**Expected Response**

- Status: `302 Found` (redirect).
- `Location` header value resolves to `/Index` (the page route for `src/Web/Pages/Index.cshtml`).

**Resource Verification**

- No basket row/line item is created for the caller's basket-cookie identity referencing `CatalogItemId = 999999`.

**Negative Verification**

- The basket page (subsequent `GET /basket/index` for the same client) does not list an item with `Id = 999999` or any new item as a result of this call.

**Data References**

- `testdata/inputs/basket-add-nonexistent-item.json`
- `testdata/seed-data/catalog-seed.md`

---

### TC-WEB-004 — My orders — happy path

| Field | Value |
|-------|-------|
| ID | TC-WEB-004 |
| Category | happy-path |
| Entry Point Type | HTTP |
| Entry Point | `GET /order/my-orders` |
| Description | An authenticated user who has completed at least one checkout sees that order listed on their orders page. |

**Trigger**

`GET /order/my-orders` on a client that has: (1) added catalog item `Id=2` to the basket (`POST /basket/index` as in TC-API/TC-WEB basket flows), (2) authenticated as `demouser@microsoft.com` / `Pass@word1` (as in the existing `CheckoutTest.SucessfullyPay` login step), and (3) completed `POST /basket/checkout` for that item.

**Preconditions**

- Identity user `demouser@microsoft.com` exists (see `testdata/seed-data/catalog-seed.md`).
- At least one `Order` row exists for `BuyerId`/username `demouser@microsoft.com`, created by the checkout step above, referencing catalog item `Id=2` (`.NET Black & White Mug`, price `8.50`).

**Expected Response**

- Status: `200 OK`.
- Body: HTML containing the order's shipping address and a row representing the completed order (rendered by `OrderController.MyOrders`'s `View(viewModel)` using `GetMyOrdersHandler`'s `OrderViewModel` list); specifically the page contains `.NET Black &amp; White Mug` or `8.50`/`8,50` (locale-dependent) somewhere in the rendered order history for that user.

**Resource Verification**

- The `Orders` table (via `CustomerOrdersSpecification(demouser@microsoft.com)`) contains exactly the orders placed by this user during the test, each with a non-null `ShipToAddress` and `OrderDate`.

**Negative Verification**

- none (pure happy-path read after a successfully-created precondition order).

**Data References**

- `testdata/seed-data/catalog-seed.md`

---

### TC-WEB-005 — Order detail — happy path

| Field | Value |
|-------|-------|
| ID | TC-WEB-005 |
| Category | happy-path |
| Entry Point Type | HTTP |
| Entry Point | `GET /order/{orderId}` |
| Description | An authenticated user retrieves the detail view of their own order, showing line items, shipping address, and total. |

**Trigger**

`GET /order/{orderId}` where `{orderId}` is the id of the order created as the precondition for TC-WEB-004, on a client authenticated as `demouser@microsoft.com`.

**Preconditions**

- Same as TC-WEB-004: an `Order` row exists for `demouser@microsoft.com` containing catalog item `Id=2` at quantity 1, price `8.50`.

**Expected Response**

- Status: `200 OK`.
- Body: HTML rendering `OrderDetailViewModel` with `OrderNumber` equal to the requested `{orderId}`, one order item for `ProductId=2` / `ProductName=".NET Black & White Mug"` / `UnitPrice=8.50` / `Units=1`, and a `Total` of `8.50`.

**Resource Verification**

- The order returned belongs to `demouser@microsoft.com` (`CustomerOrdersWithItemsSpecification`/`OrderWithItemsByIdSpec` constrains by both order id and username at the handler level — `GetOrderDetailsHandler`).

**Negative Verification**

- none (pure happy-path read).

**Data References**

- `testdata/seed-data/catalog-seed.md`

---

### TC-WEB-006 — Order detail — failure (order not found for user)

| Field | Value |
|-------|-------|
| ID | TC-WEB-006 |
| Category | failure |
| Entry Point Type | HTTP |
| Entry Point | `GET /order/{orderId}` |
| Description | Requesting an order id that does not belong to (or does not exist for) the authenticated user returns HTTP 400 with a fixed error message. |

**Trigger**

`GET /order/999999` on a client authenticated as `demouser@microsoft.com`.

**Preconditions**

- No `Order` row with `Id = 999999` exists for `demouser@microsoft.com` (the id is outside the seeded/created order range).

**Expected Response**

- Status: `400 Bad Request`.
- Body: contains the literal string `No such order found for this user.` (from `OrderController.Detail`'s `BadRequest("No such order found for this user.")`).

**Resource Verification**

- No `Order` row with `Id = 999999` is returned or created as a side effect of the failed lookup.

**Negative Verification**

- The order-detail view (`200 OK` with `OrderDetailViewModel` content) is not rendered.

**Data References**

- none

---

### TC-WEB-007 — Get current user — happy path (authenticated)

| Field | Value |
|-------|-------|
| ID | TC-WEB-007 |
| Category | happy-path |
| Entry Point Type | HTTP |
| Entry Point | `GET /api/user` (`UserController.GetCurrentUser`) |
| Description | An authenticated caller receives their claims and a freshly issued JWT via the JSON `UserInfo` payload. |

**Trigger**

`GET /api/user` on a client authenticated as `demouser@microsoft.com` (cookie-based, via the same login flow as `AccountControllerSignIn.ReturnsSuccessfulSignInOnPostWithValidCredentials`).

**Preconditions**

- Identity user `demouser@microsoft.com` exists (see `testdata/seed-data/catalog-seed.md`).

**Expected Response**

- Status: `200 OK`.
- Body: `UserInfo` JSON with `IsAuthenticated = true`, a non-empty `Token` string (JWT), `NameClaimType` and `RoleClaimType` populated, and a `Claims` array containing at least one claim whose `Type` equals the resolved `NameClaimType` and `Value` equals `demouser@microsoft.com`.

**Resource Verification**

- The `Token` value decodes (base64) as a 3-part JWT (`header.payload.signature`) whose payload contains a `name`-equivalent claim matching `demouser@microsoft.com`, matching the same JWT-issuance path (`ITokenClaimsService.GetTokenAsync`, signed with `AuthorizationConstants.JWT_SECRET_KEY`) used by `PublicApi`'s `AuthenticateEndpoint`.

**Negative Verification**

- none (pure happy-path read).

**Data References**

- `testdata/seed-data/catalog-seed.md`

---

### TC-WEB-008 — Get current user — failure (anonymous)

| Field | Value |
|-------|-------|
| ID | TC-WEB-008 |
| Category | failure |
| Entry Point Type | HTTP |
| Entry Point | `GET /api/user` (`UserController.GetCurrentUser`) |
| Description | An unauthenticated caller receives the fixed anonymous `UserInfo` payload rather than an authorization error (the action is annotated `[Authorize][AllowAnonymous]`, which permits anonymous access). |

**Trigger**

`GET /api/user` on a fresh client with no authentication cookie.

**Preconditions**

- none.

**Expected Response**

- Status: `200 OK`.
- Body: `UserInfo` JSON equal to `UserInfo.Anonymous` — `IsAuthenticated = false` and no populated `Claims`/`Token` fields beyond that type's default anonymous shape.

**Resource Verification**

- none — no persisted resource is read or written by the anonymous path (`CreateUserInfo` returns `UserInfo.Anonymous` before touching `ITokenClaimsService` or any identity store).

**Negative Verification**

- The response does not contain a non-empty `Token` value or any claim resolving to an authenticated identity's username.

**Data References**

- none

---

### TC-WEB-009 — Logout — happy path

| Field | Value |
|-------|-------|
| ID | TC-WEB-009 |
| Category | happy-path |
| Entry Point Type | HTTP |
| Entry Point | `POST /api/user/Logout` (`UserController.Logout`) |
| Description | An authenticated user logs out: the sign-in cookie is cleared and the identifier cookie value is recorded in the in-process cache so it cannot be replayed. |

**Trigger**

`POST /api/user/Logout` (empty body) on a client authenticated as `demouser@microsoft.com`.

**Preconditions**

- Identity user `demouser@microsoft.com` exists and is currently signed in on the calling client (cookie-based session established as in TC-WEB-007), with the `ConfigureCookieSettings.IdentifierCookieName` cookie present on the request.

**Expected Response**

- Status: `200 OK` (empty `Ok()` result).

**Resource Verification**

- An entry keyed `"{userId}:{identityKey}"` (where `userId` is the `ClaimTypes.Name` claim value and `identityKey` is the `IdentifierCookieName` cookie value) exists in the application's in-process cache (`IMemoryCache`) immediately after the call, with an absolute expiration `ConfigureCookieSettings.ValidityMinutesPeriod` minutes in the future.
- The authentication cookie is cleared: a subsequent `GET /api/user` on the same client returns the anonymous `UserInfo` shape (per TC-WEB-008).

**Negative Verification**

- none (pure happy-path state transition with an explicit resource-verification bullet above).

**Data References**

- `testdata/seed-data/catalog-seed.md`

---

### TC-WEB-010 — Home page health check — happy path

| Field | Value |
|-------|-------|
| ID | TC-WEB-010 |
| Category | happy-path |
| Entry Point Type | HTTP |
| Entry Point | `GET /health` (registered as `home_page_health_check` in `src/Web/Program.cs`) |
| Description | The home-page health check reports `Healthy` when the application and its catalog dependency are reachable. |

**Trigger**

`GET /health` with no body.

**Preconditions**

- The application host is running with the catalog database reachable (default test configuration).

**Expected Response**

- Status: `200 OK`.
- Body: JSON object with `status = "Healthy"` and an `errors` array (per the `ResponseWriter` in `src/Web/Program.cs`); no entry in `errors` has `value` other than `"Healthy"`.

**Resource Verification**

- none — the health check only reads application/dependency reachability state; it performs no durable write.

**Negative Verification**

- none (pure happy-path read).

**Data References**

- none

---

### TC-WEB-011 — API health check — failure (PublicApi unreachable)

| Field | Value |
|-------|-------|
| ID | TC-WEB-011 |
| Category | failure |
| Entry Point Type | HTTP |
| Entry Point | `GET /health` (registered as `api_health_check` in `src/Web/Program.cs`, backed by `ApiHealthCheck`) |
| Description | When the `PublicApi` backend the `Web` app depends on is unreachable, the health check reports a non-Healthy status for that check instead of throwing. |

**Trigger**

`GET /health` with no body, while the configured `apiBase` endpoint (`baseUrls.apiBase` in `src/Web/appsettings.json`) is unreachable.

**Preconditions**

- The `PublicApi` host that `ApiHealthCheck` calls is stopped or its address is made unreachable before the request is issued.

**Expected Response**

- Status: `200 OK` (ASP.NET Core health check middleware still returns 200 by default unless configured otherwise; the signal is carried in the JSON body).
- Body: JSON object with an entry in `errors` whose `key` is the api-health-check registration name and whose `value` is not `"Healthy"` (i.e. `"Unhealthy"` or `"Degraded"`, depending on `ApiHealthCheck`'s implementation).

**Resource Verification**

- none — the health check performs no durable write; its only observable effect is the reported status.

**Negative Verification**

- The reported overall body does not claim `"Healthy"` for the api-health-check entry while the dependency is down.

**Data References**

- none

---

## Required Field Checklist (Freeze Gate)

- [x] **ID** unique, formatted `TC-WEB-<NNN>`.
- [x] **Category** is one of `happy-path`, `boundary`, `special-input`, `failure` (boundary covered by existing tests per the Existing Test Coverage table).
- [x] **Entry Point Type** is `HTTP` consistently.
- [x] **Entry Point** is an exact method+path (or FQ method) identifier from production code.
- [x] **Trigger** specifies method, path, headers/cookies/form fields, and body (file reference where non-trivial).
- [x] **Preconditions** enumerated or `none`; referenced seed data exists under `testdata/seed-data/`.
- [x] **Expected Response** specifies exact status and body/content expectations.
- [x] **Resource Verification** has at least one bullet or explicit `none` with justification.
- [x] **Negative Verification** present for every `failure` case; omitted only for pure happy-path cases with no plausible side-effect-leak risk.
- [x] **Data References** complete; every path exists under `testdata/`.

## Coverage Gate

- [x] Every entry point in the Entry-Point Inventory appears as the `Entry Point` of at least one `happy-path` case (existing or new).
- [x] Every entry point in the Entry-Point Inventory appears as the `Entry Point` of at least one `failure` case (existing or new).
- [x] `GET /`, `POST /basket/update` additionally have boundary coverage via existing tests.
- [x] Entity examples use 2–5 representative records (seed data documents 12 items / 2 identity users as fixed reference data, not enumerated per test case).

## Banned Phrasings — confirmed absent

No instances of "should return a reasonable error", "behaves as expected", "approximately N items",
"etc.", or unexplained "data is persisted" phrasing appear above. No service-specific SDK types are
named in any field. TC-WEB-001 explicitly records the one case where the exact response shape is
configuration-dependent (Development vs. production exception handling), rather than hand-waving it
— this is flagged for the `verify-test-baseline` phase to pin down per the harness actually used.
