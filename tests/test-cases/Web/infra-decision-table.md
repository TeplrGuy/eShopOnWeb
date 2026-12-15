# Infra Decision Table

> This document is part of the **frozen baseline bundle**. It records, for every external
> dependency the migrated application talks to, whether the post-migration tests will exercise it
> as a **real** provisioned resource, a **testcontainer**-backed emulator/dependency, or a **mock**
> at the SDK / HTTP boundary. The decision is made once here and reused as-is by the
> `verify-test-baseline` skill.

## Metadata

| Field | Value |
|-------|-------|
| Project | eShopOnWeb |
| Module | `Web` |
| Migration Scope | Migrate eShopOnWeb security/config/caching concerns to Azure Key Vault, Azure SQL Database (managed identity), Azure App Configuration, Azure Cache for Redis, HTTPS-only outbound calls, CDN-ready static content, async API usage, and CVE remediation |
| Integration Test Environment | real (per `modernization-plan-local/plan.md` questionnaire: "Real mode, using the provisioned/repo-defined infrastructure under `infra/`") |
| Created At | 2026-12-15 |
| `infra/` Snapshot | infra-missing — `infra/` contains only unprovisioned Bicep IaC source (`main.bicep`, `core/security/keyvault.bicep`, `core/database/sqlserver/sqlserver.bicep`, `core/host/appservice.bicep`); no deployed endpoints, connection strings, or credentials exist anywhere in the repo or workspace (no `.azure/` environment, no `infra-config.md`, no `env.md`). No Redis or App Configuration resource is defined in `infra/` at all. The modernization plan explicitly states "No new infrastructure provisioning or deployment is in scope for this plan." |
| Status | baseline (frozen) |

## Decision Table

| Dependency | Infra Match | Decision | Auth Method | Reason |
|---|---|---|---|---|
| Azure SQL Database (catalog + identity databases, target of `AZURE_SQL_CATALOG_CONNECTION_STRING_KEY`/`AZURE_SQL_IDENTITY_CONNECTION_STRING_KEY`) | No | mock | n/a | `infra/core/database/sqlserver/sqlserver.bicep` defines the resource shape but nothing is provisioned (no live endpoint/credential); consistent with existing tests (`TestApplication` swaps `CatalogContext`/`AppIdentityDbContext` for EF Core InMemory via `UseInMemoryDatabase`). |
| Azure Key Vault (target of `AZURE_KEY_VAULT_ENDPOINT`, read via `builder.Configuration.AddAzureKeyVault` in `src/Web/Program.cs`'s non-Development/non-Docker branch) | No | mock | n/a | `infra/core/security/keyvault.bicep` defines the resource shape but nothing is provisioned; the `TestApplication` fixture runs the "Development" environment branch, which never calls `AddAzureKeyVault`, so the existing test suite already exercises this module without a real Key Vault — recorded for completeness ahead of the planned Key Vault migration task. |
| Azure Cache for Redis | No | mock | n/a | No Redis resource exists in `infra/` at all (`infra-missing` for this dependency); `Web` currently uses `IMemoryCache` (in-process, e.g. `CachedCatalogViewModelService`, `UserController`'s logout cache), to be migrated to Redis later in the plan. |
| Azure App Configuration | No | mock | n/a | No App Configuration resource exists in `infra/` at all (`infra-missing` for this dependency); `Web` currently reads configuration from `appsettings*.json` / environment variables only. |
| `PublicApi` module (cross-module HTTP dependency, `baseUrls.apiBase`, used by the health check `ApiHealthCheck` and by `BlazorAdmin` served through `Web`) | No | mock | n/a | Cross-module service dependency — per the skill's rule, calls from one in-scope module to another are always mocked at the service/HTTP boundary; each module's test suite is self-contained. |

### Notes

- `Web` has no third-party external HTTP dependency relevant to the migration scope beyond the
  intra-solution `PublicApi` dependency captured above (the "HTTPS-only outbound calls" and
  "CDN/Blob-ready static hosting" migration items affect how `Web`/`BlazorAdmin` call `PublicApi`
  and serve `wwwroot` assets, not a new external third-party dependency).
- All rows resolve to `mock` under the `real`-mode decision rules because `infra/` holds IaC
  source only, with no provisioned endpoint or credential recorded anywhere — this matches the
  skill's rule "If the confirmed mode is `real` and a dependency is not present in `infra/`, mark
  it `mock` at the SDK / HTTP boundary and record that it is not provisioned," and, for Redis/App
  Configuration, the `infra-missing` rule (no resource defined in `infra/` at all).
- This decision is consistent with the project's existing test conventions, which already run
  entirely against EF Core InMemory rather than real/testcontainer SQL Server
  (`tests/FunctionalTests/Web/TestApplication.cs` swaps in `UseInMemoryDatabase` for both
  `CatalogContext` and `AppIdentityDbContext`).
