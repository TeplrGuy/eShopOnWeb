# Security Assessment Report

**Generated:** 2026-12-15T16:51:57.632408Z

## Summary

| Metric | Count |
|--------|-------|
| Total Findings | 16 |
| CVE Vulnerabilities | 11 |
| CWE Vulnerabilities | 5 |
| Total Rules Assessed | 59 |
| Rules Passed | 54 |

### By Severity

| Severity | Count |
|----------|-------|
| mandatory | 8 |
| optional | 4 |
| potential | 4 |

## CVE Findings (Dependency Vulnerabilities)

### CVE-2023-29337: NuGet Client Remote Code Execution Vulnerability
- **Severity:** mandatory
- **Story Points:** 1
- **Files:** Transitive dependencies; no direct declaration location

[CVE-2023-29337](https://github.com/advisories/GHSA-6qmf-mmc7-6c2p): NuGet Client Remote Code Execution Vulnerability

Severity: HIGH

Affected dependencies:
- NuGet.Common 6.3.1 (transitive; transitive dependency; affected range: >= 6.3.0, < 6.3.3); first patched: 6.3.3
- NuGet.Protocol 6.3.1 (transitive; transitive dependency; affected range: >= 6.3.0, < 6.3.3); first patched: 6.3.3

Recommended fix: upgrade to a first patched version such as 6.3.3.

### CVE-2024-0057: NuGet Client Security Feature Bypass Vulnerability 
- **Severity:** mandatory
- **Story Points:** 1
- **Files:** Transitive dependencies; no direct declaration location

[CVE-2024-0057](https://github.com/advisories/GHSA-68w7-72jg-6qpp): NuGet Client Security Feature Bypass Vulnerability 

Severity: CRITICAL

Affected dependencies:
- NuGet.Packaging 6.3.1 (transitive; transitive dependency; affected range: >= 6.3.0, < 6.3.4); first patched: 6.3.4

Recommended fix: upgrade to a first patched version such as 6.3.4.

### CVE-2024-27086: MSAL.NET applications targeting Xamarin Android and .NET Android (MAUI) susceptible to local denial of service
- **Severity:** potential
- **Story Points:** 1
- **Files:** Transitive dependencies; no direct declaration location

[CVE-2024-27086](https://github.com/advisories/GHSA-x674-v45j-fwxw): MSAL.NET applications targeting Xamarin Android and .NET Android (MAUI) susceptible to local denial of service

Severity: LOW

Affected dependencies:
- Microsoft.Identity.Client 4.56.0 (transitive; transitive dependency; affected range: >= 4.48.0, < 4.59.1); first patched: 4.59.1

Recommended fix: upgrade to a first patched version such as 4.59.1.

### CVE-2024-29992: Azure Identity Library for .NET Information Disclosure Vulnerability
- **Severity:** optional
- **Story Points:** 1
- **Files:** Directory.Packages.props:18, src/Web/Web.csproj:20

[CVE-2024-29992](https://github.com/advisories/GHSA-wvxc-855f-jvrv): Azure Identity Library for .NET Information Disclosure Vulnerability

Severity: MEDIUM

Affected dependencies:
- Azure.Identity 1.10.3 (transitive; transitive dependency; affected range: < 1.11.0); first patched: 1.11.0
- Azure.Identity 1.10.4 (direct; src/Web/Web.csproj; affected range: < 1.11.0); first patched: 1.11.0

Recommended fix: upgrade to a first patched version such as 1.11.0.

### CVE-2024-30105: Microsoft Security Advisory CVE-2024-30105 | .NET Denial of Service Vulnerability
- **Severity:** mandatory
- **Story Points:** 1
- **Files:** Directory.Packages.props:51, src/ApplicationCore/ApplicationCore.csproj:13

[CVE-2024-30105](https://github.com/advisories/GHSA-hh2w-p6rv-4g7w): Microsoft Security Advisory CVE-2024-30105 | .NET Denial of Service Vulnerability

Severity: HIGH

Affected dependencies:
- System.Text.Json 8.0.0 (transitive; transitive dependency; affected range: >= 7.0.0, < 8.0.4); first patched: 8.0.4
- System.Text.Json 8.0.3 (direct; src/ApplicationCore/ApplicationCore.csproj; affected range: >= 7.0.0, < 8.0.4); first patched: 8.0.4

Recommended fix: upgrade to a first patched version such as 8.0.4.

### CVE-2024-35255: Azure Identity Libraries and Microsoft Authentication Library Elevation of Privilege Vulnerability
- **Severity:** optional
- **Story Points:** 1
- **Files:** Directory.Packages.props:18, src/Web/Web.csproj:20

[CVE-2024-35255](https://github.com/advisories/GHSA-m5vv-6r4h-3vj9): Azure Identity Libraries and Microsoft Authentication Library Elevation of Privilege Vulnerability

Severity: MEDIUM

Affected dependencies:
- Azure.Identity 1.10.3 (transitive; transitive dependency; affected range: < 1.11.4); first patched: 1.11.4
- Azure.Identity 1.10.4 (direct; src/Web/Web.csproj; affected range: < 1.11.4); first patched: 1.11.4
- Microsoft.Identity.Client 4.56.0 (transitive; transitive dependency; affected range: >= 4.49.1, < 4.60.4); first patched: 4.60.4

Recommended fix: upgrade to a first patched version such as 1.11.4, 4.60.4.

### CVE-2024-43485: Microsoft Security Advisory CVE-2024-43485 | .NET Denial of Service Vulnerability
- **Severity:** mandatory
- **Story Points:** 1
- **Files:** Directory.Packages.props:51, src/ApplicationCore/ApplicationCore.csproj:13

[CVE-2024-43485](https://github.com/advisories/GHSA-8g4q-xg66-9fp4): Microsoft Security Advisory CVE-2024-43485 | .NET Denial of Service Vulnerability

Severity: HIGH

Affected dependencies:
- System.Text.Json 8.0.0 (transitive; transitive dependency; affected range: >= 8.0.0, <= 8.0.4); first patched: 8.0.5
- System.Text.Json 8.0.3 (direct; src/ApplicationCore/ApplicationCore.csproj; affected range: >= 8.0.0, <= 8.0.4); first patched: 8.0.5

Recommended fix: upgrade to a first patched version such as 8.0.5.

### CVE-2026-128081: AutoMapper: Denial of Service via uncontrolled recursion that bypasses MaxDepth
- **Severity:** mandatory
- **Story Points:** 1
- **Files:** Transitive dependencies; no direct declaration location

[CVE-2026-128081](https://github.com/advisories/GHSA-gpwp-5797-mjff): AutoMapper: Denial of Service via uncontrolled recursion that bypasses MaxDepth

Severity: HIGH

Affected dependencies:
- AutoMapper 12.0.1 (transitive; transitive dependency; affected range: < 15.1.4); first patched: 15.1.4

Recommended fix: upgrade to a first patched version such as 15.1.4.

### CVE-2026-128082: AutoMapper: Uncontrolled Recursion with Constructor Parameters
- **Severity:** mandatory
- **Story Points:** 1
- **Files:** Transitive dependencies; no direct declaration location

[CVE-2026-128082](https://github.com/advisories/GHSA-6vhm-j9h7-f9gh): AutoMapper: Uncontrolled Recursion with Constructor Parameters

Severity: HIGH

Affected dependencies:
- AutoMapper 12.0.1 (transitive; transitive dependency; affected range: < 15.1.4); first patched: 15.1.4

Recommended fix: upgrade to a first patched version such as 15.1.4.

### CVE-2026-32933: AutoMapper Vulnerable to Denial of Service (DoS) via Uncontrolled Recursion
- **Severity:** mandatory
- **Story Points:** 1
- **Files:** Transitive dependencies; no direct declaration location

[CVE-2026-32933](https://github.com/advisories/GHSA-rvv3-g6hj-g44x): AutoMapper Vulnerable to Denial of Service (DoS) via Uncontrolled Recursion

Severity: HIGH

Affected dependencies:
- AutoMapper 12.0.1 (transitive; transitive dependency; affected range: < 15.1.1); first patched: 15.1.1

Recommended fix: upgrade to a first patched version such as 15.1.1.

### CVE-2026-96230: Microsoft Security Advisory CVE-2026-96230 - ASP.NET Core Remote Code Execution Vulnerability
- **Severity:** mandatory
- **Story Points:** 1
- **Files:** Directory.Packages.props:29, src/Web/Web.csproj:23

[CVE-2026-96230](https://github.com/advisories/GHSA-qjpx-jqm5-h2c4): Microsoft Security Advisory CVE-2026-96230 - ASP.NET Core Remote Code Execution Vulnerability

Severity: HIGH

Affected dependencies:
- Microsoft.AspNetCore.Components.WebAssembly.Server 8.0.2 (direct; src/Web/Web.csproj; affected range: >= 8.0.0, <= 8.0.31); first patched: 8.0.32

Recommended fix: upgrade to a first patched version such as 8.0.32.

## CWE Findings (Code-Level Vulnerabilities)

### CWE-772: Missing Release of Resource after Effective Lifetime
- **Category:** Code Quality
- **Severity:** potential
- **Story Points:** 3
- **Files:** src/Web/HealthChecks/ApiHealthCheck.cs

`ApiHealthCheck.CheckHealthAsync` creates an `HttpClient` at line 24 and does not dispose it. Repeated health-check executions leave each client to eventual garbage collection instead of releasing its resources at the end of the check.

### CWE-789: Memory Allocation with Excessive Size Value
- **Category:** Code Quality
- **Severity:** potential
- **Story Points:** 5
- **Files:** src/BlazorShared/Models/CatalogItem.cs

`CatalogItem.DataToBase64` copies the browser-provided `IFileListEntry.Data` stream into a growing `MemoryStream` at line 69 without a maximum-byte limit. The method is a public upload helper; no in-repository call site was found, so exploitability depends on whether the helper is invoked.

### CWE-259: Use of Hard-coded Password
- **Category:** Credentials & Secrets
- **Severity:** optional
- **Story Points:** 5
- **Files:** src/ApplicationCore/Constants/AuthorizationConstants.cs, src/Infrastructure/Identity/AppIdentityDbContextSeed.cs

`AuthorizationConstants.DEFAULT_PASSWORD` is a hard-coded password at line 8 and is used by `AppIdentityDbContextSeed` to create the default and administrator accounts at lines 21 and 25.

### CWE-321: Use of Hard-coded Cryptographic Key
- **Category:** Credentials & Secrets
- **Severity:** potential
- **Story Points:** 5
- **Files:** src/ApplicationCore/Constants/AuthorizationConstants.cs, src/Infrastructure/Identity/IdentityTokenClaimService.cs, src/PublicApi/Program.cs

`AuthorizationConstants.JWT_SECRET_KEY` is a hard-coded symmetric signing key at line 11. It is used to sign tokens in `IdentityTokenClaimService` (line 26) and configure JWT validation in `PublicApi/Program.cs` (line 54).

### CWE-798: Use of Hard-coded Credentials
- **Category:** Credentials & Secrets
- **Severity:** optional
- **Story Points:** 5
- **Files:** src/ApplicationCore/Constants/AuthorizationConstants.cs, src/Infrastructure/Identity/AppIdentityDbContextSeed.cs, src/Infrastructure/Identity/IdentityTokenClaimService.cs, src/PublicApi/Program.cs

The application seeds default and administrator accounts with `AuthorizationConstants.DEFAULT_PASSWORD` (constant at AuthorizationConstants.cs:8; uses in AppIdentityDbContextSeed.cs:21,25) and uses the constant `JWT_SECRET_KEY` at AuthorizationConstants.cs:11 for JWT signing and validation (IdentityTokenClaimService.cs:26; PublicApi/Program.cs:54).
