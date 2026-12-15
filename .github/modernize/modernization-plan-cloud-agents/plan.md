# Modernization Plan: eShopOnWeb Cloud Readiness and Security

**Project**: eShopOnWeb

## Technical Framework

- **Language**: C#
- **Current framework**: .NET 8 (`net8.0`) for all ten C# projects
- **Proposed framework**: .NET 10 LTS (`net10.0`), subject to compatibility
  verification before execution
- **Build tool**: MSBuild / .NET SDK;
  `/home/runner/work/eShopOnWeb/eShopOnWeb/global.json` declares `8.0.x`, while
  `dotnet --version` selected `11.0.100`; SDK selection needs to be deterministic
- **Hosting and database evidence**: repository IaC defines Linux Azure App
  Service and Azure SQL Server databases; Docker Compose uses Azure SQL Edge
- **Package management**: central package versions in
  `/home/runner/work/eShopOnWeb/eShopOnWeb/Directory.Packages.props`
- **Current major dependencies**: ASP.NET Core, EF Core SQL Server, AutoMapper,
  Azure.Identity, Azure Key Vault configuration

## Overview

This plan addresses the assessment's cloud-readiness findings and mandatory
security findings while retaining the application's externally visible
behavior. .NET 8 reached end of support on November 10, 2026; therefore, a
single .NET 10 LTS upgrade is included, with API, package, SDK, operating
system/architecture, workload, and hosting compatibility treated as gates
rather than assumed to be clean.

The planned work will:

- Bring the supported runtime and its SDK/build assets to a verified supported
  baseline.
- Prepare configuration, SQL connectivity, secrets/certificates, caching,
  outbound requests, and static content for the repository's existing Azure
  hosting design.
- Independently verify NuGet advisories, remediate confirmed findings, and
  run baseline and post-change behavior checks.

This is a plan only. The existing Bicep configuration is evidence of a
repository-defined target, not authorization to provision resources, deploy,
or change production. No deployment task or new infrastructure provisioning
is included. Azure App Configuration and Azure Cache for Redis do not appear
in the existing Bicep; use of either service requires an owner-approved
environment/resource decision outside this plan.

## Migration Impact Summary

| App | Current | Proposed target | Auth | Notes |
|---|---|---|---|---|
| Web/API | .NET 8/SQL | .NET 10/App Service | MI | Candidate |
| Config | Local files | App Config | MI | Pending |
| Secrets | App settings | Key Vault | MI | Verify API |
| Cache | In-process | Redis Cache | MI | Needs approval |
| Static assets | App-served | App Service | N/A | Review need |

## Evidence and Scope

### Assessment evidence

The evidence reviewed was the .NET AppCAT report at
`/home/runner/work/eShopOnWeb/eShopOnWeb/.github/modernize/assessment/reports/report-20261215101629/report.md`
and its accompanying `report.json`. The report lists ten cloud-readiness
categories and ten mandatory CVE claims. AppCAT labels its security content
AI-generated; it is not treated as an authoritative dependency audit.

Repository evidence includes the solution, all ten C# projects, central
package versions, `global.json`, Docker files, app settings, source locations
listed by the report, and existing IaC under
`/home/runner/work/eShopOnWeb/eShopOnWeb/infra/`. The IaC defines an App
Service runtime of .NET 8, Key Vault, and Azure SQL resources, but does not
prove resources are provisioned or that the Public API is hosted there.

### Independent NuGet audit

The command
`dotnet list eShopOnWeb.sln package --vulnerable --include-transitive`
reported vulnerable packages across all ten NuGet projects. Its overall
process returned nonzero because `docker-compose.dcproj` is not a
PackageReference project; that project is not a NuGet package scope. The audit
is therefore recorded as findings present, with per-project reruns required
for an unambiguous final audit.

Findings returned include AutoMapper 12.0.1; Azure.Identity 1.10.3/1.10.4;
Microsoft.AspNetCore.Components.WebAssembly.Server 8.0.2;
Microsoft.Extensions.Caching.Memory 8.0.0; Microsoft.Identity.Client 4.56.0; NuGet.Common and
NuGet.Protocol 6.3.1; NuGet.Packaging 6.3.1; System.Formats.Asn1 5.0.0; and
System.Text.Json 8.0.0/8.0.3. Reported severities include critical, high,
moderate, and low. The security task must retain package/advisory evidence,
verify applicable patched versions, and rerun the same audit; a successful
command exit alone is not proof of a clean result.

### .NET compatibility evidence (NET-01)

The repository's solution contains ten C# projects and one Docker Compose
project. Project files inherit `net8.0` centrally from
`/home/runner/work/eShopOnWeb/eShopOnWeb/Directory.Packages.props`. Proposed
`net10.0` is a candidate based on .NET 8 end of support, not a finding that
compatibility has already been established. SDK 10.0.404 is installed in the
assessment environment; the project's SDK resolution is inconsistent with
the checked-in `global.json` and requires correction and verification.

| Solution project | Current TFM | Proposed TFM | SDK selection | API/package findings | Evidence status |
|---|---|---|---|---|---|
| `/home/runner/work/eShopOnWeb/eShopOnWeb/src/Web/Web.csproj` | net8.0 | net10.0 candidate | Current resolution 11.0.100; .NET 10.0.404 installed | Vulnerable direct Azure.Identity 1.10.4 and ASP.NET Components Server 8.0.2; vulnerable transitives | NuGet audit findings; net10 compatibility unassessed |
| `/home/runner/work/eShopOnWeb/eShopOnWeb/src/PublicApi/PublicApi.csproj` | net8.0 | net10.0 candidate | Same repository SDK resolution | Vulnerable AutoMapper and shared transitives | NuGet audit findings; net10 compatibility unassessed |
| `/home/runner/work/eShopOnWeb/eShopOnWeb/src/ApplicationCore/ApplicationCore.csproj` | net8.0 | net10.0 candidate | Same repository SDK resolution | System.Text.Json 8.0.3 has high-severity advisories | NuGet audit findings; net10 compatibility unassessed |
| `/home/runner/work/eShopOnWeb/eShopOnWeb/src/Infrastructure/Infrastructure.csproj` | net8.0 | net10.0 candidate | Same repository SDK resolution | Azure.Identity 1.10.3 and vulnerable shared transitives | NuGet audit findings; net10 compatibility unassessed |
| `/home/runner/work/eShopOnWeb/eShopOnWeb/src/BlazorAdmin/BlazorAdmin.csproj` | net8.0 | net10.0 candidate | Same repository SDK resolution | System.Text.Json 8.0.0 has high-severity advisories | NuGet audit findings; net10 compatibility unassessed |
| `/home/runner/work/eShopOnWeb/eShopOnWeb/src/BlazorShared/BlazorShared.csproj` | net8.0 | net10.0 candidate | Same repository SDK resolution | No vulnerable packages reported | NuGet audit completed; net10 compatibility unassessed |
| `/home/runner/work/eShopOnWeb/eShopOnWeb/tests/UnitTests/UnitTests.csproj` | net8.0 | net10.0 candidate | Same repository SDK resolution | Vulnerable shared transitives, including critical NuGet.Packaging | NuGet audit findings; net10 compatibility unassessed |
| `/home/runner/work/eShopOnWeb/eShopOnWeb/tests/IntegrationTests/IntegrationTests.csproj` | net8.0 | net10.0 candidate | Same repository SDK resolution | Vulnerable shared transitives, including critical NuGet.Packaging | NuGet audit findings; net10 compatibility unassessed |
| `/home/runner/work/eShopOnWeb/eShopOnWeb/tests/FunctionalTests/FunctionalTests.csproj` | net8.0 | net10.0 candidate | Same repository SDK resolution | Vulnerable shared transitives, including critical NuGet.Packaging | NuGet audit findings; net10 compatibility unassessed |
| `/home/runner/work/eShopOnWeb/eShopOnWeb/tests/PublicApiIntegrationTests/PublicApiIntegrationTests.csproj` | net8.0 | net10.0 candidate | Same repository SDK resolution | Vulnerable shared transitives, including critical NuGet.Packaging | NuGet audit findings; net10 compatibility unassessed |
| `/home/runner/work/eShopOnWeb/eShopOnWeb/docker-compose.dcproj` | Not applicable | Not applicable | Visual Studio Docker tooling | Not a PackageReference project; container runtime assets need review | NuGet audit unsupported; no .NET TFM |

No complete .NET 10 API, workload, OS/architecture, hosting, or package
compatibility assessment was available. The current Bicep App Service runtime
is set to `8.0`; its compatibility with the proposed runtime must be verified
and its configuration updated only as part of the approved upgrade. Database
provider behavior and deployed authentication/configuration have not been
verified against a live Azure environment.

### Cloud-readiness findings coverage

| Assessment finding | Current evidence and qualification | Planned coverage |
|---|---|---|
| Certificate management dependency detected | Token signing/certificate indicators are in application and test code; actual production certificate use needs verification | Move confirmed production certificate/key handling to Key Vault; preserve test-only fixtures |
| Access to external resources via HTTP is detected | HTTP appears in local Docker settings, local URLs, and report-listed callers; this does not establish insecure production egress | Classify production versus local/test endpoints; require HTTPS for production external endpoints |
| Local application configuration detected | App settings exist for Web, Public API, Blazor Admin, and API tests; IaC already injects some App Service settings | Externalize environment-specific non-secret settings while preserving configuration contracts |
| Hardcoded URLs detected | Catalog image placeholders, URI composition, and local/test URLs are present | Externalize deploy-time endpoints; retain local/test URLs only where they are intentionally local |
| Connection string is detected | SQL Server configuration and Docker credentials exist; IaC stores database credentials through Key Vault | Use the existing Azure SQL target with passwordless app identity; remove secrets from runtime configuration |
| Data caching is detected | Web and API register in-process cache; source comments note multi-host considerations | Use distributed caching where cross-instance behavior requires it; verify expiration and session semantics |
| Environment variables dependency detected | Public API launch settings set environment values | Document and verify required cloud configuration; do not treat local launch settings as production settings |
| Hardcoded sensitive data detected | Assessment locations include key material, seed/test credentials, and Docker app settings; sensitivity must be confirmed per value | Remove confirmed production secrets from source/configuration and use Key Vault; preserve non-secret test fixtures |
| Synchronous API usage detected | Blazor Admin service uses task `.Result` values | Use asynchronous request flow and verify user-visible behavior |
| Static content detected | Static content is included in Web and Blazor Admin projects | Verify publish and App Service delivery; retain the current hosting model unless measured evidence and owner approval justify externalization |

## Security Findings

The security task will investigate all ten mandatory CVE claims in the report:

- CVE-2026-128082 — AutoMapper uncontrolled recursion with constructor parameters
- CVE-2026-128081 — AutoMapper recursion bypassing MaxDepth
- CVE-2026-96230 — ASP.NET Core remote code execution
- CVE-2026-32933 — AutoMapper uncontrolled recursion denial of service
- CVE-2024-43483 — .NET denial of service
- CVE-2024-0057 — NuGet client security feature bypass
- CVE-2023-29337 — NuGet client remote code execution
- CVE-2024-38095 — .NET denial of service
- CVE-2024-43485 — .NET denial of service
- CVE-2024-30105 — .NET denial of service

The current NuGet audit corroborates vulnerable dependency versions in several
areas (including AutoMapper, ASP.NET Components Server, System.Text.Json, and
NuGet client packages). Four report entries have no affected-file evidence;
each reported CVE must be matched to the resolved dependency and authoritative
advisory before remediation is claimed. The audit also identifies findings
outside AppCAT's mandatory list, and those findings are in scope for the
security remediation and retest. CWE-321, CWE-259, CWE-798, and the cloud
secret-management finding are addressed by the configuration/Key Vault work
only where actual sensitive values are verified.

## Risks and Rollback Considerations

- .NET 10 may expose API, package, workload, or hosting incompatibilities.
  Complete compatibility checks before changing project targets; retain the
  existing source revision and build/deployment settings for rollback.
- The repository pins .NET 8 in its App Service Bicep and has inconsistent SDK
  selection evidence. Do not claim a deployable net10 target until both are
  verified.
- SQL managed identity and Key Vault access depend on identity assignment and
  least-privilege permissions. No identity permissions or Azure resources are
  changed by this plan.
- Distributed caching can change expiration, invalidation, and cross-instance
  behavior. Confirm these semantics before replacing local cache usage.
- Some reported HTTP URLs are local/test-only, and some values that look
  sensitive may be test fixtures. Classify them before changing behavior.
- No live Azure SQL integration environment was provided. In-memory or mocked
  tests cannot establish SQL-provider query, migration, or transaction behavior;
  report that gap unless an isolated nonproduction Azure SQL instance is later
  authorized.
- Preserve the current App Service static-content strategy unless measured
  scale/cost evidence and owner approval justify another service.

Rollback will restore the prior application/runtime configuration and
dependency set if baseline behavior or approved acceptance criteria fail.
Database schema/data changes, production deployment, or live resource changes
are outside this plan.

## Acceptance Criteria

- All ten C# projects build on the selected .NET 10 SDK after compatibility
  review; SDK resolution is deterministic and app/container/IaC runtime values
  agree with the approved target.
- Unit, integration, and functional behavior tests pass before and after
  changes; report exact commands, test counts, and failures.
- Per-project NuGet vulnerability audits cover all ten PackageReference
  projects, preserve package-to-advisory evidence, and are rerun after
  remediation. No finding is suppressed to achieve a clean result.
- Every mandatory AppCAT CVE claim is either fixed based on authoritative
  advisory evidence or documented as inapplicable with its dependency evidence.
- Production endpoint configuration uses HTTPS; secrets and confirmed
  certificates/keys do not remain embedded in production configuration.
- SQL and caching behavior preserve existing contracts and are validated with
  the target provider where an authorized isolated environment is available.
- All ten cloud-readiness categories above have a verified change or a recorded
  evidence-based decision; static content and local/test-only HTTP are not
  migrated without justification.
- No Azure resource is provisioned or modified and no deployment occurs.

## Open Questions & Questionnaire

Interactive clarification was not available. The following defaults are
inferred from the prompt and repository evidence:

- [x] Q: Should infrastructure be provisioned? → A: No; use the existing
  repository IaC as context, but do not provision resources.
- [x] Q: Should integration testing be included? → A: Yes; use mocked external
  dependencies because no provisioned Azure test environment was supplied.
- [x] Q: Should the plan include CVE remediation? → A: Yes; the request
  explicitly requires mandatory security findings.
- [x] Q: What is the deployment target? → A: No deployment task; use existing
  App Service IaC only as a compatibility reference.
- [x] Q: Is separate containerization work required? → A: No; deployment is
  out of scope and container assets are reviewed with the runtime upgrade.

## Execution Boundary

Review and approve this plan before execution. The current request is to
generate plan artifacts only; it does not authorize code migration, Azure
resource provisioning, deployment, or publication.
