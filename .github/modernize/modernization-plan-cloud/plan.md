# Modernization Plan: eShopOnWeb Cloud Readiness and .NET 10 Upgrade

**Project**: eShopOnWeb

## Technical Framework

- **Language**: C#
- **Framework**: .NET 8 / ASP.NET Core 8 (`net8.0`)
- **Build tool**: MSBuild and NuGet Central Package Management
- **Database**: SQL Server / Azure SQL, using Entity Framework Core
- **Key dependencies**: ASP.NET Core, EF Core, Azure Identity, Azure Key Vault
- **Assessment**: `.NET AppCAT CLI`, cloud-readiness and security domains,
  report `report-20261215102619`; ten projects, six issue rules, 75 incidents

## Overview

This plan proposes upgrading the solution's .NET runtime and addressing the
verified cloud-readiness findings while preserving existing application
behavior and data contracts. The proposed runtime target is .NET 10 LTS.
Existing local development and test configuration remains usable; cloud
settings and media are separated from application artifacts, and actual
runtime secrets are removed from source code.

The assessment is evidence for planning, not authorization to change code,
provision Azure resources, or deploy. Existing Azure SQL, Key Vault, and
App Service configuration are retained unless a separately approved decision
changes them.

## Migration Impact Summary

| Component | Current | Proposed | Access | Change |
|---|---|---|---|---|
| .NET projects | .NET 8 | .NET 10 | existing | upgrade candidate |
| Product images | app files | Blob | public URLs | externalize |
| Web settings | appsettings | App Config | managed identity | non-secret only |
| Secrets | source | Key Vault | managed ID | rotate |

## Hosting and Runtime Decision

- **Web**: Azure App Service is the existing target in `azure.yaml`; no hosting
  migration or deployment is included.
- **BlazorAdmin**: currently delivered as part of the Web application; no
  separate hosting target is proposed.
- **PublicApi**: no hosting target is declared in `azure.yaml`; preserve the
  current arrangement and confirm its intended Azure host before executing
  API-specific cloud configuration work.
- **Runtime**: propose `net10.0` for all ten projects. .NET SDK `10.0.404` is
  installed in the assessment environment; `global.json` currently selects
  .NET 8. .NET 8 support ended on November 10, 2026, per the
  [official .NET support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core).
  API/package, workload, and target host compatibility remain to be validated
  by the upgrade task.

## .NET Compatibility Evidence

The project TFMs below are centrally set to `net8.0` in
`Directory.Packages.props`. The cloud-readiness report is not a .NET
compatibility assessment, so API and package compatibility for `net10.0` is
explicitly unassessed and must be checked before approval of code changes. No
.NET Framework projects were found, so a Framework replatform comparison is
not applicable to this solution.

| Project | Current TFM | Proposed TFM | Selected SDK | API/package compatibility | Evidence status |
|---|---|---|---|---|---|
| `src/ApplicationCore` | `net8.0` | `net10.0` | `10.0.404` | unassessed | plan; verify |
| `src/BlazorAdmin` | `net8.0` | `net10.0` | `10.0.404` | unassessed | plan; verify |
| `src/BlazorShared` | `net8.0` | `net10.0` | `10.0.404` | unassessed | plan; verify |
| `src/Infrastructure` | `net8.0` | `net10.0` | `10.0.404` | unassessed | plan; verify |
| `src/PublicApi` | `net8.0` | `net10.0` | `10.0.404` | unassessed | plan; verify |
| `src/Web` | `net8.0` | `net10.0` | `10.0.404` | unassessed | plan; verify |
| `tests/FunctionalTests` | `net8.0` | `net10.0` | `10.0.404` | unassessed | plan; verify |
| `tests/IntegrationTests` | `net8.0` | `net10.0` | `10.0.404` | unassessed | plan; verify |
| `tests/PublicApiIntegrationTests` | `net8.0` | `net10.0` | `10.0.404` | unassessed | plan; verify |
| `tests/UnitTests` | `net8.0` | `net10.0` | `10.0.404` | unassessed | plan; verify |

The assessment found the .NET 8 SDK selection in `global.json`, CI, and Docker
build/runtime images. The upgrade task must check all of these alongside the
centrally managed packages. The selected SDK is locally available; this does
not establish target-platform, workload, or package compatibility.

## Assessment Findings and Scope

| Finding | Evidence and disposition |
|---|---|
| Local application configuration | Centralize non-secret production Web settings in Azure App Configuration. Retain local, test, and browser-visible settings where appropriate; do not put secrets in browser-delivered configuration. |
| Static content | Move product image assets out of the Web application package to Azure Blob Storage; validate CDN use and preserve image URL behavior. |
| Hardcoded sensitive data | Review the runtime signing key and other genuine runtime credentials; move approved production secrets to Key Vault and rotate exposed credentials. Keep test-only fixtures scoped to tests. |
| Hardcoded URLs | No migration task: the reported `catalogbaseurltobereplaced` URL is a sentinel used in seeded image paths and replaced through configured `CatalogBaseUrl`, not a live service endpoint. |
| Connection strings | No database migration task: checked-in local settings use LocalDB/Docker, while the existing Web production path resolves Azure SQL secrets from Key Vault. Preserve those environment-specific roles. |
| Environment variables | The reported `launchSettings.json` value is a local launch profile; no production environment-variable issue was established. |

The AppCAT security domain is not a NuGet advisory audit. No dependency audit
or .NET 10 package-compatibility check has been completed. The security task
requires an ecosystem-appropriate audit and records its results without
assuming the AI-generated assessment is a confirmed vulnerability.

## Ordered Work, Risks, and Rollback

The order is: .NET runtime upgrade; product media externalization; production
Web configuration externalization; runtime secret externalization; dependency
security audit/remediation. Detailed task requirements and dependencies are
tracked in `.metadata/tasks.json`.

Key risks are .NET API/package incompatibility, media URLs changing, unavailable
configuration or storage resources, and invalidating existing JWTs during key
rotation. Before any task starts, confirm Azure resources and the PublicApi
hosting boundary. Keep development/test settings and the existing data
platform intact. Validate image URLs before switching the configured origin;
retain a reversible origin setting for rollback. Use a staged key rotation and
planned token renewal; never roll back by restoring a committed signing key.
For runtime rollback, retain the last approved release artifact and its
compatible configuration while resolving failures.

## Acceptance Criteria

- All ten projects build and their existing tests pass after approved changes:
  `dotnet build ./eShopOnWeb.sln --configuration Release` and
  `dotnet test ./eShopOnWeb.sln --configuration Release`. Record exact test
  counts and outcomes; compare externally visible behavior with the
  pre-change results.
- Every project targets the approved TFM, and SDK, CI, and container settings
  agree with the selected .NET 10 SDK/runtime. API, package, workload, OS, CPU,
  and App Service compatibility checks are documented per project.
- Product image links retain their existing contract and resolve successfully
  from the approved storage origin. Validate CDN behavior only if CDN is
  selected and available.
- Production Web settings resolve from the approved App Configuration source;
  local/test configuration still works, and no secrets are exposed to the
  Blazor client.
- Approved runtime secrets are absent from source and retrieved using the
  approved identity. Existing authentication contracts are verified, and key
  rotation effects are documented.
- The direct and transitive NuGet advisory audit is run, findings are recorded,
  remediations are followed by the same audit, and the build/tests are rerun.
- No Azure resources are provisioned and no deployment occurs under this plan.
  Database-provider behavior, performance, and production health/telemetry are
  not claimed as validated by the current evidence.

## Approval Boundary

This is a plan only. Review and approve the scope, target hosting for
PublicApi, resource availability, and compatibility evidence before executing
any code or infrastructure task. No integration-test-generation task,
infrastructure provisioning task, or deployment task is included because
those were not explicitly requested.
