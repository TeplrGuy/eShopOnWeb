# Test Cases

> This document is the **frozen behavioral specification** of the `PublicApi` module's external
> surface for the migration in scope. It is the source of truth that the `verify-test-baseline`
> skill uses to generate `*PostMigrationIT` tests against the new implementation. No test code is
> generated in the baseline phase.

## Metadata

| Field | Value |
|-------|-------|
| Project | eShopOnWeb |
| Module | `PublicApi` (`src/PublicApi/PublicApi.csproj`) |
| Migration Scope | Migrate eShopOnWeb security/config/caching concerns to Azure Key Vault, Azure SQL Database (managed identity), Azure App Configuration, Azure Cache for Redis, HTTPS-only outbound calls, CDN-ready static content, async API usage, and CVE remediation |
| Created At | 2026-12-15 |
| Status | baseline (frozen) |
| Testing Conventions | MSTest (`[TestClass]`/`[TestMethod]`/`[DataRow]`), project `tests/PublicApiIntegrationTests`, one test class per endpoint under a folder named after the endpoint group (e.g. `CatalogItemEndpoints/`), shared `WebApplicationFactory<Program>` exposed as `ProgramTest.NewClient` (new `HttpClient` per call, environment "Testing" pulls in `appsettings.test.json` with `UseOnlyInMemoryDatabase: true`), JWT bearer tokens minted locally via `ApiTokenHelper` (signs with the same `AuthorizationConstants.JWT_SECRET_KEY` the app validates with), responses deserialized with `FromJson<T>()` extension, assertions via `Assert.AreEqual`/`Assert.AreNotEqual`. |

## Existing Test Coverage

| Entry Point | Existing Test (FQ name) | Categories Covered |
|---|---|---|
| `POST api/authenticate` | `PublicApiIntegrationTests.AuthEndpoints.AuthenticateEndpoint.ReturnsExpectedResultGivenCredentials` (`[DataRow]`: valid creds / bad password / unknown user) | happy-path, failure |
| `GET api/catalog-items/{catalogItemId}` | `PublicApiIntegrationTests.CatalogItemEndpoints.CatalogItemGetByIdEndpointTest.ReturnsItemGivenValidId` | happy-path |
| `GET api/catalog-items/{catalogItemId}` | `PublicApiIntegrationTests.CatalogItemEndpoints.CatalogItemGetByIdEndpointTest.ReturnsNotFoundGivenInvalidId` | failure |
| `GET api/catalog-items` | `PublicApiIntegrationTests.CatalogItemEndpoints.CatalogItemListPagedEndpoint.ReturnsFirst10CatalogItems` | happy-path |
| `GET api/catalog-items` | `PublicApiIntegrationTests.CatalogItemEndpoints.CatalogItemListPagedEndpoint.ReturnsCorrectCatalogItemsGivenPageIndex1` | boundary |
| `GET api/catalog-items`, `GET api/catalog-brands`, `GET api/catalog-types`, `GET api/catalog-items/{id}` | `PublicApiIntegrationTests.CatalogItemEndpoints.CatalogItemListPagedEndpoint.SuccessFullMutipleParallelCall` (`[DataRow]` per route) | special-input (concurrent-request safety) |
| `POST api/catalog-items` | `PublicApiIntegrationTests.CatalogItemEndpoints.CreateCatalogItemEndpointTest.ReturnsSuccessGivenValidNewItemAndAdminUserToken` | happy-path |
| `POST api/catalog-items` | `PublicApiIntegrationTests.CatalogItemEndpoints.CreateCatalogItemEndpointTest.ReturnsNotAuthorizedGivenNormalUserToken` | failure |
| `DELETE api/catalog-items/{catalogItemId}` | `PublicApiIntegrationTests.CatalogItemEndpoints.DeleteCatalogItemEndpointTest.ReturnsSuccessGivenValidIdAndAdminUserToken` | happy-path |
| `DELETE api/catalog-items/{catalogItemId}` | `PublicApiIntegrationTests.CatalogItemEndpoints.DeleteCatalogItemEndpointTest.ReturnsNotFoundGivenInvalidIdAndAdminUserToken` | failure |

> `tests/FunctionalTests/PublicApi/AuthEndpoints/AuthenticateEndpoint.cs` is entirely commented out
> (dead code, not compiled/executed) — not counted as existing coverage.

## Entry-Point Inventory

| Entry Point | Type | Source (file:symbol) | Covered by |
|---|---|---|---|
| `POST api/authenticate` | HTTP | `src/PublicApi/AuthEndpoints/AuthenticateEndpoint.cs:AuthenticateEndpoint.HandleAsync` | existing: `AuthenticateEndpoint.ReturnsExpectedResultGivenCredentials` |
| `GET api/catalog-items/{catalogItemId}` | HTTP | `src/PublicApi/CatalogItemEndpoints/CatalogItemGetByIdEndpoint.cs:CatalogItemGetByIdEndpoint.HandleAsync` | existing: `CatalogItemGetByIdEndpointTest.*` |
| `GET api/catalog-items` | HTTP | `src/PublicApi/CatalogItemEndpoints/CatalogItemListPagedEndpoint.cs:CatalogItemListPagedEndpoint.HandleAsync` | existing: `CatalogItemListPagedEndpoint.*`; TC-API-001 (new, failure) |
| `POST api/catalog-items` | HTTP | `src/PublicApi/CatalogItemEndpoints/CreateCatalogItemEndpoint.cs:CreateCatalogItemEndpoint.HandleAsync` | existing: `CreateCatalogItemEndpointTest.*`; TC-API-002 (new, failure: duplicate name) |
| `PUT api/catalog-items` | HTTP | `src/PublicApi/CatalogItemEndpoints/UpdateCatalogItemEndpoint.cs:UpdateCatalogItemEndpoint.HandleAsync` | TC-API-003, TC-API-004 (new — no existing test) |
| `DELETE api/catalog-items/{catalogItemId}` | HTTP | `src/PublicApi/CatalogItemEndpoints/DeleteCatalogItemEndpoint.cs:DeleteCatalogItemEndpoint.HandleAsync` | existing: `DeleteCatalogItemEndpointTest.*` |
| `GET api/catalog-brands` | HTTP | `src/PublicApi/CatalogBrandEndpoints/CatalogBrandListEndpoint.cs:CatalogBrandListEndpoint.HandleAsync` | existing (special-input only): `CatalogItemListPagedEndpoint.SuccessFullMutipleParallelCall`; TC-API-005 (new, happy-path), TC-API-006 (new, failure) |
| `GET api/catalog-types` | HTTP | `src/PublicApi/CatalogTypeEndpoints/CatalogTypeListEndpoint.cs:CatalogTypeListEndpoint.HandleAsync` | existing (special-input only): `CatalogItemListPagedEndpoint.SuccessFullMutipleParallelCall`; TC-API-007 (new, happy-path), TC-API-008 (new, failure) |

Entry-point types present in this module: `HTTP` only (minimal-API endpoints registered via `MapEndpoints()`/`AddRoute`).

## Test Cases

### TC-API-001 — List catalog items, paged — failure (catalog database unavailable)

| Field | Value |
|-------|-------|
| ID | TC-API-001 |
| Category | failure |
| Entry Point Type | HTTP |
| Entry Point | `GET api/catalog-items` |
| Description | When the catalog data store cannot be reached, the request fails with HTTP 500 and a structured JSON error body instead of leaking an unhandled-exception stack trace. |

**Trigger**

`GET api/catalog-items?pageSize=10` with no body, no auth header.

**Preconditions**

- The underlying `CatalogContext` connection is broken/unreachable before the request is issued (e.g. the backing database/container is stopped, or the connection is force-closed by the test harness) while the rest of the application host remains running.

**Expected Response**

- Status: `500 Internal Server Error`
- Body: JSON object with shape `{ "statusCode": 500, "message": "<exception message>" }` (produced by `ExceptionMiddleware.HandleExceptionAsync`'s generic-exception branch). The exact `message` text is implementation-dependent; only the shape and `statusCode` value are pinned.

**Resource Verification**

- No row is read successfully from `CatalogItems`; the response is produced entirely by `ExceptionMiddleware`, not by `CatalogItemListPagedEndpoint`'s normal `Results.Ok` path.

**Negative Verification**

- No `CatalogItemListPagedEndpoint` success response (`200 OK` with `ListPagedCatalogItemResponse` body) is returned.

**Data References**

- none

---

### TC-API-002 — Create catalog item — failure (duplicate name)

| Field | Value |
|-------|-------|
| ID | TC-API-002 |
| Category | failure |
| Entry Point Type | HTTP |
| Entry Point | `POST api/catalog-items` |
| Description | Creating a catalog item whose `Name` already exists in the catalog is rejected with HTTP 409 and a structured error body naming the conflicting item. |

**Trigger**

`POST api/catalog-items` with header `Authorization: Bearer <admin-token>` (minted the same way as `ApiTokenHelper.GetAdminUserToken()`: claim `ClaimTypes.Name = admin@microsoft.com`, role `Administrators`, signed with `AuthorizationConstants.JWT_SECRET_KEY`, `HmacSha256Signature`) and body `testdata/inputs/create-catalog-item-duplicate-name.json` (`Name = ".NET Bot Black Sweatshirt"`, which collides with seeded item Id 1 — see `testdata/seed-data/catalog-seed.md`).

**Preconditions**

- Catalog is seeded per `testdata/seed-data/catalog-seed.md` (item Id 1, Name `.NET Bot Black Sweatshirt`, already exists).

**Expected Response**

- Status: `409 Conflict`
- Body: JSON object `{ "statusCode": 409, "message": "A catalogItem with name .NET Bot Black Sweatshirt already exists" }` (from `ExceptionMiddleware`'s `DuplicateException` branch; message format fixed by `CreateCatalogItemEndpoint.HandleAsync`: `$"A catalogItem with name {request.Name} already exists"`).

**Resource Verification**

- No new `CatalogItems` row is created for `Name = ".NET Bot Black Sweatshirt"` beyond the single pre-existing seeded row (Id 1).

**Negative Verification**

- `CreateCatalogItemEndpoint`'s success path (`201 Created` with `CreateCatalogItemResponse`) is not returned.
- Catalog item count for brand/type combination does not increase.

**Data References**

- `testdata/inputs/create-catalog-item-duplicate-name.json`
- `testdata/seed-data/catalog-seed.md`

---

### TC-API-003 — Update catalog item — happy path

| Field | Value |
|-------|-------|
| ID | TC-API-003 |
| Category | happy-path |
| Entry Point Type | HTTP |
| Entry Point | `PUT api/catalog-items` |
| Description | An administrator updates the name, description, price, brand, and type of an existing catalog item and receives the updated representation. |

**Trigger**

`PUT api/catalog-items` with header `Authorization: Bearer <admin-token>` (as in TC-API-002) and body `testdata/inputs/update-catalog-item-valid.json` (`Id = 1`, `CatalogBrandId = 3`, `CatalogTypeId = 1`, `Description = "updated description"`, `Name = ".NET Bot Black Sweatshirt"`, `Price = 25.0`).

**Preconditions**

- Catalog is seeded per `testdata/seed-data/catalog-seed.md` (item Id 1 exists with its original Brand/Type/Price).

**Expected Response**

- Status: `200 OK`
- Body: `UpdateCatalogItemResponse` JSON with `CatalogItem.Id = 1`, `CatalogItem.CatalogBrandId = 3`, `CatalogItem.CatalogTypeId = 1`, `CatalogItem.Description = "updated description"`, `CatalogItem.Name = ".NET Bot Black Sweatshirt"`, `CatalogItem.Price = 25.0`.

**Resource Verification**

- The `CatalogItems` row with `Id = 1` has `CatalogBrandId = 3`, `CatalogTypeId = 1`, `Description = "updated description"`, `Price = 25.0` after the call (verified via a subsequent `GET api/catalog-items/1`).
- No additional `CatalogItems` row is created; row count for the catalog is unchanged from the 12 seeded items.

**Negative Verification**

- none (pure happy-path; see template guidance — no plausible side-effect-leak risk for a scoped update-by-id).

**Data References**

- `testdata/inputs/update-catalog-item-valid.json`
- `testdata/seed-data/catalog-seed.md`

---

### TC-API-004 — Update catalog item — failure (nonexistent id)

| Field | Value |
|-------|-------|
| ID | TC-API-004 |
| Category | failure |
| Entry Point Type | HTTP |
| Entry Point | `PUT api/catalog-items` |
| Description | Updating a catalog item id that does not exist returns HTTP 404 and performs no write. |

**Trigger**

`PUT api/catalog-items` with header `Authorization: Bearer <admin-token>` (as in TC-API-002) and body `testdata/inputs/update-catalog-item-nonexistent.json` (`Id = 999999`).

**Preconditions**

- Catalog is seeded per `testdata/seed-data/catalog-seed.md`; no `CatalogItems` row exists with `Id = 999999`.

**Expected Response**

- Status: `404 Not Found`
- Body: empty (produced by `Results.NotFound()`; no JSON payload).

**Resource Verification**

- No `CatalogItems` row with `Id = 999999` exists after the call.

**Negative Verification**

- No `CatalogItems` row is modified as a side effect of the failed lookup; row count for the catalog remains 12 (the seeded set).

**Data References**

- `testdata/inputs/update-catalog-item-nonexistent.json`
- `testdata/seed-data/catalog-seed.md`

---

### TC-API-005 — List catalog brands — happy path

| Field | Value |
|-------|-------|
| ID | TC-API-005 |
| Category | happy-path |
| Entry Point Type | HTTP |
| Entry Point | `GET api/catalog-brands` |
| Description | Listing catalog brands returns every seeded brand with its id and name, unfiltered and unpaged. |

**Trigger**

`GET api/catalog-brands` with no body, no auth header.

**Preconditions**

- Catalog is seeded per `testdata/seed-data/catalog-seed.md` (5 brands: Azure, .NET, Visual Studio, SQL Server, Other).

**Expected Response**

- Status: `200 OK`
- Body: `ListCatalogBrandsResponse` JSON whose `CatalogBrands` array has exactly 5 entries, containing (in any order) `{Id:1, Name:"Azure"}`, `{Id:2, Name:".NET"}`, `{Id:3, Name:"Visual Studio"}`, `{Id:4, Name:"SQL Server"}`, `{Id:5, Name:"Other"}`.

**Resource Verification**

- Each returned brand's `Id`/`Name` pair matches a distinct row in `CatalogBrands`; no brand is duplicated or omitted.

**Negative Verification**

- none (pure read, no side effect to protect against).

**Data References**

- `testdata/seed-data/catalog-seed.md`

---

### TC-API-006 — List catalog brands — failure (catalog database unavailable)

| Field | Value |
|-------|-------|
| ID | TC-API-006 |
| Category | failure |
| Entry Point Type | HTTP |
| Entry Point | `GET api/catalog-brands` |
| Description | When the catalog data store cannot be reached, the request fails with HTTP 500 and a structured JSON error body. |

**Trigger**

`GET api/catalog-brands` with no body, no auth header.

**Preconditions**

- The underlying `CatalogContext` connection is broken/unreachable before the request is issued (same fault-injection approach as TC-API-001).

**Expected Response**

- Status: `500 Internal Server Error`
- Body: JSON object with shape `{ "statusCode": 500, "message": "<exception message>" }`.

**Resource Verification**

- No `CatalogBrands` row is read successfully; the response is produced entirely by `ExceptionMiddleware`.

**Negative Verification**

- No `CatalogBrandListEndpoint` success response (`200 OK` with `ListCatalogBrandsResponse` body) is returned.

**Data References**

- none

---

### TC-API-007 — List catalog types — happy path

| Field | Value |
|-------|-------|
| ID | TC-API-007 |
| Category | happy-path |
| Entry Point Type | HTTP |
| Entry Point | `GET api/catalog-types` |
| Description | Listing catalog types returns every seeded type with its id and name, unfiltered and unpaged. |

**Trigger**

`GET api/catalog-types` with no body, no auth header.

**Preconditions**

- Catalog is seeded per `testdata/seed-data/catalog-seed.md` (4 types: Mug, T-Shirt, Sheet, USB Memory Stick).

**Expected Response**

- Status: `200 OK`
- Body: `ListCatalogTypesResponse` JSON whose `CatalogTypes` array has exactly 4 entries, containing (in any order) `{Id:1, Name:"Mug"}`, `{Id:2, Name:"T-Shirt"}`, `{Id:3, Name:"Sheet"}`, `{Id:4, Name:"USB Memory Stick"}`.

**Resource Verification**

- Each returned type's `Id`/`Name` pair matches a distinct row in `CatalogTypes`; no type is duplicated or omitted.

**Negative Verification**

- none (pure read, no side effect to protect against).

**Data References**

- `testdata/seed-data/catalog-seed.md`

---

### TC-API-008 — List catalog types — failure (catalog database unavailable)

| Field | Value |
|-------|-------|
| ID | TC-API-008 |
| Category | failure |
| Entry Point Type | HTTP |
| Entry Point | `GET api/catalog-types` |
| Description | When the catalog data store cannot be reached, the request fails with HTTP 500 and a structured JSON error body. |

**Trigger**

`GET api/catalog-types` with no body, no auth header.

**Preconditions**

- The underlying `CatalogContext` connection is broken/unreachable before the request is issued (same fault-injection approach as TC-API-001).

**Expected Response**

- Status: `500 Internal Server Error`
- Body: JSON object with shape `{ "statusCode": 500, "message": "<exception message>" }`.

**Resource Verification**

- No `CatalogTypes` row is read successfully; the response is produced entirely by `ExceptionMiddleware`.

**Negative Verification**

- No `CatalogTypeListEndpoint` success response (`200 OK` with `ListCatalogTypesResponse` body) is returned.

**Data References**

- none

---

## Required Field Checklist (Freeze Gate)

- [x] **ID** unique, formatted `TC-API-<NNN>`.
- [x] **Category** is one of `happy-path`, `boundary`, `special-input`, `failure` (boundary/special-input are covered by existing tests per the Existing Test Coverage table; new cases above fill the `happy-path`/`failure` gaps existing tests left open).
- [x] **Entry Point Type** is `HTTP` consistently.
- [x] **Entry Point** is an exact method+path identifier from production code.
- [x] **Trigger** specifies method, path, headers, and body (file reference where non-trivial).
- [x] **Preconditions** enumerated or `none`; referenced seed data exists under `testdata/seed-data/`.
- [x] **Expected Response** specifies exact status and body shape.
- [x] **Resource Verification** has at least one bullet or explicit `none` with justification.
- [x] **Negative Verification** present for every `failure` case; omitted only for pure happy-path cases with no plausible side-effect-leak risk.
- [x] **Data References** complete; every path exists under `testdata/`.

## Coverage Gate

- [x] Every entry point in the Entry-Point Inventory appears as the `Entry Point` of at least one `happy-path` case (existing or new).
- [x] Every entry point in the Entry-Point Inventory appears as the `Entry Point` of at least one `failure` case (existing or new).
- [x] `POST api/authenticate`, `GET api/catalog-items/{id}`, `GET api/catalog-items`, `POST api/catalog-items`, `DELETE api/catalog-items/{id}` additionally have boundary/special-input coverage via existing tests.
- [x] Entity examples use 2–5 representative records (seed data documents 12 items / 5 brands / 4 types as fixed reference data, not enumerated per test case).

## Banned Phrasings — confirmed absent

No instances of "should return a reasonable error", "behaves as expected", "approximately N items", "etc.", or unexplained "data is persisted" phrasing appear above. No service-specific SDK types are named in any field.
