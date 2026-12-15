# Security Assessment Report

**Generated:** 2026-12-15T10:20:22.700878Z

## Summary

| Metric | Count |
|--------|-------|
| Total Findings | 18 |
| CVE Vulnerabilities | 13 |
| CWE Vulnerabilities | 5 |
| Total Rules Assessed | 59 |
| Rules Passed | 54 |

### By Severity

| Severity | Count |
|----------|-------|
| mandatory | 10 |
| optional | 4 |
| potential | 4 |

## CVE Findings (Dependency Vulnerabilities)

### CVE-2026-128082: AutoMapper: Uncontrolled Recursion with Constructor Parameters
- **Severity:** high
- **Story Points:** 1
- **Files:** src/PublicApi/PublicApi.csproj:13, src/Web/Web.csproj:18

[CVE-2026-128082](https://github.com/advisories/GHSA-6vhm-j9h7-f9gh) — AutoMapper: Uncontrolled Recursion with Constructor Parameters

Severity: HIGH

Affected dependencies:
- AutoMapper (vulnerable range: >= 16.0.0, < 16.3.0; location: src/PublicApi/PublicApi.csproj:13, src/Web/Web.csproj:18); first patched version: 16.3.0
- AutoMapper (vulnerable range: < 15.1.4; location: src/PublicApi/PublicApi.csproj:13, src/Web/Web.csproj:18); first patched version: 15.1.4

### CVE-2026-128081: AutoMapper: Denial of Service via uncontrolled recursion that bypasses MaxDepth
- **Severity:** high
- **Story Points:** 1
- **Files:** src/PublicApi/PublicApi.csproj:13, src/Web/Web.csproj:18

[CVE-2026-128081](https://github.com/advisories/GHSA-gpwp-5797-mjff) — AutoMapper: Denial of Service via uncontrolled recursion that bypasses MaxDepth

Severity: HIGH

Affected dependencies:
- AutoMapper (vulnerable range: >= 16.0.0, < 16.3.0; location: src/PublicApi/PublicApi.csproj:13, src/Web/Web.csproj:18); first patched version: 16.3.0
- AutoMapper (vulnerable range: < 15.1.4; location: src/PublicApi/PublicApi.csproj:13, src/Web/Web.csproj:18); first patched version: 15.1.4

### CVE-2026-96230: Microsoft Security Advisory CVE-2026-96230 - ASP.NET Core Remote Code Execution Vulnerability
- **Severity:** high
- **Story Points:** 1
- **Files:** src/Web/Web.csproj:23

[CVE-2026-96230](https://github.com/advisories/GHSA-qjpx-jqm5-h2c4) — Microsoft Security Advisory CVE-2026-96230 - ASP.NET Core Remote Code Execution Vulnerability

Severity: HIGH

Affected dependencies:
- Microsoft.AspNetCore.Components.WebAssembly.Server (vulnerable range: >= 10.0.0, <= 10.0.12; location: src/Web/Web.csproj:23); first patched version: 10.0.13
- Microsoft.AspNetCore.Components.WebAssembly.Server (vulnerable range: >= 11.0.0-preview.1, <= 11.0.0-rc.1; location: src/Web/Web.csproj:23); first patched version: 11.0.0-rc.2
- Microsoft.AspNetCore.Components.WebAssembly.Server (vulnerable range: >= 8.0.0, <= 8.0.31; location: src/Web/Web.csproj:23); first patched version: 8.0.32
- Microsoft.AspNetCore.Components.WebAssembly.Server (vulnerable range: >= 9.0.0, <= 9.0.20; location: src/Web/Web.csproj:23); first patched version: 9.0.21

### CVE-2026-32933: AutoMapper Vulnerable to Denial of Service (DoS) via Uncontrolled Recursion
- **Severity:** high
- **Story Points:** 1
- **Files:** src/PublicApi/PublicApi.csproj:13, src/Web/Web.csproj:18

[CVE-2026-32933](https://github.com/advisories/GHSA-rvv3-g6hj-g44x) — AutoMapper Vulnerable to Denial of Service (DoS) via Uncontrolled Recursion

Severity: HIGH

Affected dependencies:
- AutoMapper (vulnerable range: >= 16.0.0, < 16.1.1; location: src/PublicApi/PublicApi.csproj:13, src/Web/Web.csproj:18); first patched version: 16.1.1
- AutoMapper (vulnerable range: < 15.1.1; location: src/PublicApi/PublicApi.csproj:13, src/Web/Web.csproj:18); first patched version: 15.1.1

### CVE-2024-35255: Azure Identity Libraries and Microsoft Authentication Library Elevation of Privilege Vulnerability
- **Severity:** medium
- **Story Points:** 1
- **Files:** src/Web/Web.csproj:20

[CVE-2024-35255](https://github.com/advisories/GHSA-m5vv-6r4h-3vj9) — Azure Identity Libraries and Microsoft Authentication Library Elevation of Privilege Vulnerability

Severity: MEDIUM

Affected dependencies:
- Azure.Identity (vulnerable range: < 1.11.4; location: src/Web/Web.csproj:20); first patched version: 1.11.4
- Microsoft.Identity.Client (vulnerable range: >= 4.49.1, < 4.60.4; location: transitive dependency; no direct package declaration found); first patched version: 4.60.4
- Microsoft.Identity.Client (vulnerable range: >= 4.61.0, < 4.61.3; location: transitive dependency; no direct package declaration found); first patched version: 4.61.3
- Azure.Identity (vulnerable range: < 1.11.4; location: src/Web/Web.csproj:20); first patched version: 1.11.4

### CVE-2024-29992: Azure Identity Library for .NET Information Disclosure Vulnerability
- **Severity:** medium
- **Story Points:** 1
- **Files:** src/Web/Web.csproj:20

[CVE-2024-29992](https://github.com/advisories/GHSA-wvxc-855f-jvrv) — Azure Identity Library for .NET Information Disclosure Vulnerability

Severity: MEDIUM

Affected dependencies:
- Azure.Identity (vulnerable range: < 1.11.0; location: src/Web/Web.csproj:20); first patched version: 1.11.0
- Azure.Identity (vulnerable range: < 1.11.0; location: src/Web/Web.csproj:20); first patched version: 1.11.0

### CVE-2024-43483: Microsoft Security Advisory CVE-2024-43483 | .NET Denial of Service Vulnerability
- **Severity:** high
- **Story Points:** 1
- **Files:** No direct declaration file located

[CVE-2024-43483](https://github.com/advisories/GHSA-qj66-m88j-hmgj) — Microsoft Security Advisory CVE-2024-43483 | .NET Denial of Service Vulnerability

Severity: HIGH

Affected dependencies:
- Microsoft.Extensions.Caching.Memory (vulnerable range: >= 8.0.0-preview.1.23110.8, <= 8.0.0; location: transitive dependency; no direct package declaration found); first patched version: 8.0.1
- Microsoft.Extensions.Caching.Memory (vulnerable range: >= 9.0.0-preview.1.24080.9, <= 9.0.0-rc.1.24431.7; location: transitive dependency; no direct package declaration found); first patched version: 9.0.0-rc.2.24473.5
- Microsoft.Extensions.Caching.Memory (vulnerable range: >= 6.0.0-preview.1.21102.12, <= 6.0.1; location: transitive dependency; no direct package declaration found); first patched version: 6.0.2

### CVE-2024-27086: MSAL.NET applications targeting Xamarin Android and .NET Android (MAUI) susceptible to local denial of service
- **Severity:** low
- **Story Points:** 1
- **Files:** No direct declaration file located

[CVE-2024-27086](https://github.com/advisories/GHSA-x674-v45j-fwxw) — MSAL.NET applications targeting Xamarin Android and .NET Android (MAUI) susceptible to local denial of service

Severity: LOW

Affected dependencies:
- Microsoft.Identity.Client (vulnerable range: >= 4.48.0, < 4.59.1; location: transitive dependency; no direct package declaration found); first patched version: 4.59.1
- Microsoft.Identity.Client (vulnerable range: >= 4.60.0, < 4.60.3; location: transitive dependency; no direct package declaration found); first patched version: 4.60.3

### CVE-2024-0057: NuGet Client Security Feature Bypass Vulnerability 
- **Severity:** critical
- **Story Points:** 1
- **Files:** No direct declaration file located

[CVE-2024-0057](https://github.com/advisories/GHSA-68w7-72jg-6qpp) — NuGet Client Security Feature Bypass Vulnerability 

Severity: CRITICAL

Affected dependencies:
- NuGet.Packaging (vulnerable range: >= 4.6.0, < 5.11.6; location: transitive dependency; no direct package declaration found); first patched version: 5.11.6
- NuGet.Packaging (vulnerable range: >= 6.0.0, < 6.0.6; location: transitive dependency; no direct package declaration found); first patched version: 6.0.6
- NuGet.Packaging (vulnerable range: >= 6.3.0, < 6.3.4; location: transitive dependency; no direct package declaration found); first patched version: 6.3.4
- NuGet.Packaging (vulnerable range: >= 6.4.0, < 6.4.3; location: transitive dependency; no direct package declaration found); first patched version: 6.4.3
- NuGet.Packaging (vulnerable range: >= 6.6.0, < 6.6.2; location: transitive dependency; no direct package declaration found); first patched version: 6.6.2
- NuGet.Packaging (vulnerable range: = 6.7.0; location: transitive dependency; no direct package declaration found); first patched version: 6.7.1
- NuGet.Packaging (vulnerable range: = 6.8.0; location: transitive dependency; no direct package declaration found); first patched version: 6.8.1

### CVE-2023-29337: NuGet Client Remote Code Execution Vulnerability
- **Severity:** high
- **Story Points:** 1
- **Files:** No direct declaration file located

[CVE-2023-29337](https://github.com/advisories/GHSA-6qmf-mmc7-6c2p) — NuGet Client Remote Code Execution Vulnerability

Severity: HIGH

Affected dependencies:
- NuGet.Common (vulnerable range: >= 6.2.0, < 6.2.4; location: transitive dependency; no direct package declaration found); first patched version: 6.2.4
- NuGet.Common (vulnerable range: >= 6.3.0, < 6.3.3; location: transitive dependency; no direct package declaration found); first patched version: 6.3.3
- NuGet.Common (vulnerable range: >= 6.4.0, < 6.4.2; location: transitive dependency; no direct package declaration found); first patched version: 6.4.2
- NuGet.Common (vulnerable range: = 6.5.0; location: transitive dependency; no direct package declaration found); first patched version: 6.5.1
- NuGet.Common (vulnerable range: = 6.6.0; location: transitive dependency; no direct package declaration found); first patched version: 6.6.1
- NuGet.Protocol (vulnerable range: >= 6.2.0, < 6.2.4; location: transitive dependency; no direct package declaration found); first patched version: 6.2.4
- NuGet.Protocol (vulnerable range: >= 6.3.0, < 6.3.3; location: transitive dependency; no direct package declaration found); first patched version: 6.3.3
- NuGet.Protocol (vulnerable range: >= 6.4.0, < 6.4.2; location: transitive dependency; no direct package declaration found); first patched version: 6.4.2
- NuGet.Protocol (vulnerable range: = 6.5.0; location: transitive dependency; no direct package declaration found); first patched version: 6.5.1
- NuGet.Protocol (vulnerable range: = 6.6.0; location: transitive dependency; no direct package declaration found); first patched version: 6.6.1
- NuGet.Common (vulnerable range: >= 6.0.0, < 6.0.5; location: transitive dependency; no direct package declaration found); first patched version: 6.0.5
- NuGet.Protocol (vulnerable range: >= 6.0.0, < 6.0.5; location: transitive dependency; no direct package declaration found); first patched version: 6.0.5
- NuGet.Common (vulnerable range: >= 4.6.0, < 5.11.5; location: transitive dependency; no direct package declaration found); first patched version: 5.11.5
- NuGet.Protocol (vulnerable range: >= 4.7.0, < 5.11.5; location: transitive dependency; no direct package declaration found); first patched version: 5.11.5

### CVE-2024-38095: Microsoft Security Advisory CVE-2024-38095 | .NET Denial of Service Vulnerability
- **Severity:** high
- **Story Points:** 1
- **Files:** No direct declaration file located

[CVE-2024-38095](https://github.com/advisories/GHSA-447r-wph3-92pm) — Microsoft Security Advisory CVE-2024-38095 | .NET Denial of Service Vulnerability

Severity: HIGH

Affected dependencies:
- System.Formats.Asn1 (vulnerable range: >= 5.0.0-preview.7.20364.11, < 6.0.1; location: transitive dependency; no direct package declaration found); first patched version: 6.0.1
- System.Formats.Asn1 (vulnerable range: >= 7.0.0-preview.1.22076.8, < 8.0.1; location: transitive dependency; no direct package declaration found); first patched version: 8.0.1

### CVE-2024-43485: Microsoft Security Advisory CVE-2024-43485 | .NET Denial of Service Vulnerability
- **Severity:** high
- **Story Points:** 1
- **Files:** src/ApplicationCore/ApplicationCore.csproj:13

[CVE-2024-43485](https://github.com/advisories/GHSA-8g4q-xg66-9fp4) — Microsoft Security Advisory CVE-2024-43485 | .NET Denial of Service Vulnerability

Severity: HIGH

Affected dependencies:
- System.Text.Json (vulnerable range: >= 8.0.0, <= 8.0.4; location: src/ApplicationCore/ApplicationCore.csproj:13); first patched version: 8.0.5
- System.Text.Json (vulnerable range: >= 6.0.0, <= 6.0.9; location: src/ApplicationCore/ApplicationCore.csproj:13); first patched version: 6.0.10
- System.Text.Json (vulnerable range: >= 8.0.0, <= 8.0.4; location: src/ApplicationCore/ApplicationCore.csproj:13); first patched version: 8.0.5
- System.Text.Json (vulnerable range: >= 6.0.0, <= 6.0.9; location: src/ApplicationCore/ApplicationCore.csproj:13); first patched version: 6.0.10

### CVE-2024-30105: Microsoft Security Advisory CVE-2024-30105 | .NET Denial of Service Vulnerability
- **Severity:** high
- **Story Points:** 1
- **Files:** src/ApplicationCore/ApplicationCore.csproj:13

[CVE-2024-30105](https://github.com/advisories/GHSA-hh2w-p6rv-4g7w) — Microsoft Security Advisory CVE-2024-30105 | .NET Denial of Service Vulnerability

Severity: HIGH

Affected dependencies:
- System.Text.Json (vulnerable range: >= 7.0.0, < 8.0.4; location: src/ApplicationCore/ApplicationCore.csproj:13); first patched version: 8.0.4
- System.Text.Json (vulnerable range: >= 7.0.0, < 8.0.4; location: src/ApplicationCore/ApplicationCore.csproj:13); first patched version: 8.0.4

## CWE Findings (Code-Level Vulnerabilities)

### CWE-259: Use of Hard-coded Password
- **Category:** Credentials & Secrets
- **Severity:** optional
- **Story Points:** 5
- **Files:** src/ApplicationCore/Constants/AuthorizationConstants.cs, src/Infrastructure/Identity/AppIdentityDbContextSeed.cs, src/Web/appsettings.Docker.json, src/PublicApi/appsettings.Docker.json

AuthorizationConstants defines a constant default password used when AppIdentityDbContextSeed creates demo/admin accounts. Docker-specific Web and PublicApi connection-string configuration also embeds the SQL Server login credential in source-controlled configuration (AuthorizationConstants.cs:8; AppIdentityDbContextSeed.cs:22-27; appsettings.Docker.json:3-4). Secret values omitted.

### CWE-321: Use of Hard-coded Cryptographic Key
- **Category:** Credentials & Secrets
- **Severity:** potential
- **Story Points:** 5
- **Files:** src/ApplicationCore/Constants/AuthorizationConstants.cs, src/Infrastructure/Identity/IdentityTokenClaimService.cs, src/PublicApi/Program.cs

AuthorizationConstants.JWT_SECRET_KEY is a static symmetric signing key consumed by IdentityTokenClaimService.GetTokenAsync and used by PublicApi token validation (AuthorizationConstants.cs:11; IdentityTokenClaimService.cs:30-42; PublicApi/Program.cs:53-68).

### CWE-778: Insufficient Logging
- **Category:** Credentials & Secrets
- **Severity:** potential
- **Story Points:** 3
- **Files:** src/PublicApi/AuthEndpoints/AuthenticateEndpoint.cs

AuthenticateEndpoint.HandleAsync performs password authentication and returns success, lockout, and not-allowed outcomes but has no logger or audit event for either successful or failed attempts (AuthenticateEndpoint.cs:36-57).

### CWE-798: Use of Hard-coded Credentials
- **Category:** Credentials & Secrets
- **Severity:** optional
- **Story Points:** 5
- **Files:** src/ApplicationCore/Constants/AuthorizationConstants.cs, src/Infrastructure/Identity/AppIdentityDbContextSeed.cs, src/Web/appsettings.Docker.json, src/PublicApi/appsettings.Docker.json

Source-controlled application constants and Docker configuration contain reusable hard-coded credentials: the seeded accounts share a fixed password, and the Docker SQL connection settings contain a literal login credential (AuthorizationConstants.cs:8; AppIdentityDbContextSeed.cs:22-27; appsettings.Docker.json:3-4). Secret values omitted.

### CWE-672: Operation on a Resource after Expiration or Release
- **Category:** Memory Safety
- **Severity:** potential
- **Story Points:** 5
- **Files:** src/BlazorAdmin/Helpers/ToastComponent.cs, src/BlazorAdmin/Services/ToastService.cs

ToastComponent.OnInitialized subscribes HideToast to ToastService.OnHide (ToastComponent.cs:43), but Dispose removes only OnShow (lines 83-86). ToastService timer can still raise OnHide (ToastService.cs:46-48), invoking HideToast and StateHasChanged on the disposed component (ToastComponent.cs:51-54).
