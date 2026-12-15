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
| Module | `PublicApi` |
| Migration Scope | Migrate eShopOnWeb security/config/caching concerns to Azure Key Vault, Azure SQL Database (managed identity), Azure App Configuration, Azure Cache for Redis, HTTPS-only outbound calls, CDN-ready static content, async API usage, and CVE remediation |
| Integration Test Environment | real (per `modernization-plan-local/plan.md` questionnaire: "Real mode, using the provisioned/repo-defined infrastructure under `infra/`") |
| Created At | 2026-12-15 |
| `infra/` Snapshot | infra-missing — `infra/` contains only unprovisioned Bicep IaC source (`main.bicep`, `core/security/keyvault.bicep`, `core/database/sqlserver/sqlserver.bicep`, `core/host/appservice.bicep`); no deployed endpoints, connection strings, or credentials exist anywhere in the repo or workspace (no `.azure/` environment, no `infra-config.md`, no `env.md`). No Redis or App Configuration resource is defined in `infra/` at all. The modernization plan explicitly states "No new infrastructure provisioning or deployment is in scope for this plan." |
| Status | baseline (frozen) |

## Decision Table

| Dependency | Infra Match | Decision | Auth Method | Reason |
|---|---|---|---|---|
| Azure SQL Database (catalog + identity databases, target of `CatalogConnection`/`IdentityConnection`) | No | mock | n/a | `infra/core/database/sqlserver/sqlserver.bicep` defines the resource shape but nothing is provisioned (no live endpoint/credential); consistent with existing tests (`appsettings.test.json`: `UseOnlyInMemoryDatabase: true`), which already substitute EF Core InMemory for SQL Server in this module. |
| Azure Key Vault (target of `AZURE_KEY_VAULT_ENDPOINT`) | No | mock | n/a | `infra/core/security/keyvault.bicep` defines the resource shape but nothing is provisioned; `PublicApi`'s `Program.cs` never calls `AddAzureKeyVault` (only `Web/Program.cs` does), so this module does not call Key Vault directly today — recorded for completeness ahead of the planned Key Vault migration task. |
| Azure Cache for Redis | No | mock | n/a | No Redis resource exists in `infra/` at all (`infra-missing` for this dependency); `PublicApi` currently uses `IMemoryCache` (in-process), to be migrated to Redis later in the plan. |
| Azure App Configuration | No | mock | n/a | No App Configuration resource exists in `infra/` at all (`infra-missing` for this dependency); `PublicApi` currently reads configuration from `appsettings*.json` / environment variables only. |

### Notes

- `PublicApi` has no cross-module service dependency and no third-party HTTP dependency in its
  current entry points; the dependency list above covers every resource named in the migration
  scope that this module's code can reach (directly today, or will reach after the planned
  migration tasks).
- All rows resolve to `mock` under the `real`-mode decision rules because `infra/` holds IaC
  source only, with no provisioned endpoint or credential recorded anywhere — this matches the
  skill's rule "If the confirmed mode is `real` and a dependency is not present in `infra/`, mark
  it `mock` at the SDK / HTTP boundary and record that it is not provisioned," and, for Redis/App
  Configuration, the `infra-missing` rule (no resource defined in `infra/` at all).
- This decision is consistent with the project's existing test conventions, which already run
  entirely against EF Core InMemory rather than real/testcontainer SQL Server
  (`tests/IntegrationTests/IntegrationTests.csproj` references `Microsoft.EntityFrameworkCore.InMemory`;
  `tests/PublicApiIntegrationTests/appsettings.test.json` sets `UseOnlyInMemoryDatabase: true`;
  `tests/FunctionalTests/Web/TestApplication.cs` swaps in `UseInMemoryDatabase`).
