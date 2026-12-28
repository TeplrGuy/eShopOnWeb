# Security Assessment Report

**Generated:** 2026-12-28T15:38:57.7609800Z

## Summary

| Metric | Count |
|--------|-------|
| Total Findings | 18 |
| CVE Vulnerabilities | 10 |
| CWE Vulnerabilities | 8 |
| Total Rules Assessed | 59 |
| Rules Passed | 51 |

### By Severity

| Severity | Count |
|----------|-------|
| mandatory | 10 |
| optional | 2 |
| potential | 6 |

## CVE Findings (Dependency Vulnerabilities)

### CVE-2024-43485: Microsoft Security Advisory CVE-2024-43485 | .NET Denial of Service Vulnerability
- **Severity:** mandatory
- **Story Points:** 1
- **Files:** src/ApplicationCore/ApplicationCore.csproj:13

[CVE-2024-43485](https://github.com/advisories/GHSA-8g4q-xg66-9fp4) — Microsoft Security Advisory CVE-2024-43485 | .NET Denial of Service Vulnerability

Severity: HIGH

Affected dependencies:
- System.Text.Json 8.0.0 (range: >= 8.0.0, <= 8.0.4; first patched: 8.0.5; declared at: transitive dependency (no direct declaration location))
- System.Text.Json 8.0.3 (range: >= 8.0.0, <= 8.0.4; first patched: 8.0.5; declared at: src/ApplicationCore/ApplicationCore.csproj:13)

Recommended fix:
- Upgrade affected packages to a patched version listed by the advisory.

### CVE-2024-30105: Microsoft Security Advisory CVE-2024-30105 | .NET Denial of Service Vulnerability
- **Severity:** mandatory
- **Story Points:** 1
- **Files:** src/ApplicationCore/ApplicationCore.csproj:13

[CVE-2024-30105](https://github.com/advisories/GHSA-hh2w-p6rv-4g7w) — Microsoft Security Advisory CVE-2024-30105 | .NET Denial of Service Vulnerability

Severity: HIGH

Affected dependencies:
- System.Text.Json 8.0.0 (range: >= 7.0.0, < 8.0.4; first patched: 8.0.4; declared at: transitive dependency (no direct declaration location))
- System.Text.Json 8.0.3 (range: >= 7.0.0, < 8.0.4; first patched: 8.0.4; declared at: src/ApplicationCore/ApplicationCore.csproj:13)

Recommended fix:
- Upgrade affected packages to a patched version listed by the advisory.

### CVE-2024-43483: Microsoft Security Advisory CVE-2024-43483 | .NET Denial of Service Vulnerability
- **Severity:** mandatory
- **Story Points:** 1
- **Files:** Not specified

[CVE-2024-43483](https://github.com/advisories/GHSA-qj66-m88j-hmgj) — Microsoft Security Advisory CVE-2024-43483 | .NET Denial of Service Vulnerability

Severity: HIGH

Affected dependencies:
- Microsoft.Extensions.Caching.Memory 8.0.0 (range: >= 8.0.0-preview.1.23110.8, <= 8.0.0; first patched: 8.0.1; declared at: transitive dependency (no direct declaration location))

Recommended fix:
- Upgrade affected packages to a patched version listed by the advisory.

### CVE-2024-38095: Microsoft Security Advisory CVE-2024-38095 | .NET Denial of Service Vulnerability
- **Severity:** mandatory
- **Story Points:** 1
- **Files:** Not specified

[CVE-2024-38095](https://github.com/advisories/GHSA-447r-wph3-92pm) — Microsoft Security Advisory CVE-2024-38095 | .NET Denial of Service Vulnerability

Severity: HIGH

Affected dependencies:
- System.Formats.Asn1 5.0.0 (range: >= 5.0.0-preview.7.20364.11, < 6.0.1; first patched: 6.0.1; declared at: transitive dependency (no direct declaration location))

Recommended fix:
- Upgrade affected packages to a patched version listed by the advisory.

### CVE-2026-128082: AutoMapper: Uncontrolled Recursion with Constructor Parameters
- **Severity:** mandatory
- **Story Points:** 1
- **Files:** Not specified

[CVE-2026-128082](https://github.com/advisories/GHSA-6vhm-j9h7-f9gh) — AutoMapper: Uncontrolled Recursion with Constructor Parameters

Severity: HIGH

Affected dependencies:
- AutoMapper 12.0.1 (range: < 15.1.4; first patched: 15.1.4; declared at: transitive dependency (no direct declaration location))

Recommended fix:
- Upgrade affected packages to a patched version listed by the advisory.

### CVE-2026-128081: AutoMapper: Denial of Service via uncontrolled recursion that bypasses MaxDepth
- **Severity:** mandatory
- **Story Points:** 1
- **Files:** Not specified

[CVE-2026-128081](https://github.com/advisories/GHSA-gpwp-5797-mjff) — AutoMapper: Denial of Service via uncontrolled recursion that bypasses MaxDepth

Severity: HIGH

Affected dependencies:
- AutoMapper 12.0.1 (range: < 15.1.4; first patched: 15.1.4; declared at: transitive dependency (no direct declaration location))

Recommended fix:
- Upgrade affected packages to a patched version listed by the advisory.

### CVE-2026-32933: AutoMapper Vulnerable to Denial of Service (DoS) via Uncontrolled Recursion
- **Severity:** mandatory
- **Story Points:** 1
- **Files:** Not specified

[CVE-2026-32933](https://github.com/advisories/GHSA-rvv3-g6hj-g44x) — AutoMapper Vulnerable to Denial of Service (DoS) via Uncontrolled Recursion

Severity: HIGH

Affected dependencies:
- AutoMapper 12.0.1 (range: < 15.1.1; first patched: 15.1.1; declared at: transitive dependency (no direct declaration location))

Recommended fix:
- Upgrade affected packages to a patched version listed by the advisory.

### CVE-2024-0057: NuGet Client Security Feature Bypass Vulnerability 
- **Severity:** mandatory
- **Story Points:** 1
- **Files:** Not specified

[CVE-2024-0057](https://github.com/advisories/GHSA-68w7-72jg-6qpp) — NuGet Client Security Feature Bypass Vulnerability 

Severity: CRITICAL

Affected dependencies:
- NuGet.Packaging 6.3.1 (range: >= 6.3.0, < 6.3.4; first patched: 6.3.4; declared at: transitive dependency (no direct declaration location))

Recommended fix:
- Upgrade affected packages to a patched version listed by the advisory.

### CVE-2023-29337: NuGet Client Remote Code Execution Vulnerability
- **Severity:** mandatory
- **Story Points:** 1
- **Files:** Not specified

[CVE-2023-29337](https://github.com/advisories/GHSA-6qmf-mmc7-6c2p) — NuGet Client Remote Code Execution Vulnerability

Severity: HIGH

Affected dependencies:
- NuGet.Common 6.3.1 (range: >= 6.3.0, < 6.3.3; first patched: 6.3.3; declared at: transitive dependency (no direct declaration location))
- NuGet.Protocol 6.3.1 (range: >= 6.3.0, < 6.3.3; first patched: 6.3.3; declared at: transitive dependency (no direct declaration location))

Recommended fix:
- Upgrade affected packages to a patched version listed by the advisory.

### CVE-2026-96230: Microsoft Security Advisory CVE-2026-96230 - ASP.NET Core Remote Code Execution Vulnerability
- **Severity:** mandatory
- **Story Points:** 1
- **Files:** src/Web/Web.csproj:23

[CVE-2026-96230](https://github.com/advisories/GHSA-qjpx-jqm5-h2c4) — Microsoft Security Advisory CVE-2026-96230 - ASP.NET Core Remote Code Execution Vulnerability

Severity: HIGH

Affected dependencies:
- Microsoft.AspNetCore.Components.WebAssembly.Server 8.0.2 (range: >= 8.0.0, <= 8.0.31; first patched: 8.0.32; declared at: src/Web/Web.csproj:23)

Recommended fix:
- Upgrade affected packages to a patched version listed by the advisory.

## CWE Findings (Code-Level Vulnerabilities)

### CWE-772: Missing Release of Resource after Effective Lifetime
- **Category:** Code Quality
- **Severity:** potential
- **Story Points:** 3
- **Files:** src/Web/HealthChecks/ApiHealthCheck.cs:24-26, src/Web/HealthChecks/HomePageHealthCheck.cs:25-27

Both health-check methods allocate a new HttpClient and obtain an HttpResponseMessage for each check but do not dispose either resource. Repeated health checks therefore leave these disposable resources unreleased after the operation completes.

### CWE-567: Unsynchronized Access to Shared Data in a Multithreaded Context
- **Category:** Concurrency & Synchronization
- **Severity:** potential
- **Story Points:** 5
- **Files:** src/BlazorAdmin/Services/ToastService.cs:41-48, src/BlazorAdmin/Helpers/ToastComponent.cs:45-54

ToastService.HideToast is raised by System.Timers.Timer.Elapsed on a timer thread, and ToastComponent.HideToast directly mutates IsVisible and calls StateHasChanged without dispatching to the Blazor renderer synchronization context. The same component state is also updated by ShowToast on the renderer context, so concurrent access is unsynchronized.

### CWE-820: Missing Synchronization
- **Category:** Concurrency & Synchronization
- **Severity:** potential
- **Story Points:** 8
- **Files:** src/BlazorAdmin/Services/ToastService.cs:41-48, src/BlazorAdmin/Helpers/ToastComponent.cs:45-54

ToastService.HideToast is raised by System.Timers.Timer.Elapsed on a timer thread, and ToastComponent.HideToast directly mutates IsVisible and calls StateHasChanged without dispatching to the Blazor renderer synchronization context. The same component state is also updated by ShowToast on the renderer context, so concurrent access is unsynchronized.

### CWE-259: Use of Hard-coded Password
- **Category:** Credentials & Secrets
- **Severity:** optional
- **Story Points:** 5
- **Files:** src/ApplicationCore/Constants/AuthorizationConstants.cs:8, src/Infrastructure/Identity/AppIdentityDbContextSeed.cs:21,25, src/Web/appsettings.Docker.json:3-4, src/PublicApi/appsettings.Docker.json:3-4

A source-controlled default-password constant is passed to UserManager.CreateAsync for seeded accounts. Docker-specific Web and Public API settings also embed a SQL login password; secret values are omitted.

### CWE-321: Use of Hard-coded Cryptographic Key
- **Category:** Credentials & Secrets
- **Severity:** potential
- **Story Points:** 5
- **Files:** src/ApplicationCore/Constants/AuthorizationConstants.cs:11, src/Infrastructure/Identity/IdentityTokenClaimService.cs:26, src/PublicApi/Program.cs:54,63

A fixed JWT signing-key constant is used to sign tokens and configure Public API token validation. The key value is omitted.

### CWE-778: Insufficient Logging
- **Category:** Credentials & Secrets
- **Severity:** potential
- **Story Points:** 3
- **Files:** src/PublicApi/AuthEndpoints/AuthenticateEndpoint.cs:43-52

AuthenticateEndpoint performs password sign-in and returns success, lockout, and not-allowed outcomes without recording successful or failed authentication attempts. No audit logger is injected into this endpoint.

### CWE-798: Use of Hard-coded Credentials
- **Category:** Credentials & Secrets
- **Severity:** optional
- **Story Points:** 5
- **Files:** src/ApplicationCore/Constants/AuthorizationConstants.cs:8,11, src/Infrastructure/Identity/AppIdentityDbContextSeed.cs:21,25, src/PublicApi/Program.cs:54,63, src/Web/appsettings.Docker.json:3-4, src/PublicApi/appsettings.Docker.json:3-4

The application includes source-controlled default account credentials and a fixed JWT signing key, and Docker configuration embeds a SQL login credential. Values are intentionally omitted.

### CWE-672: Operation on a Resource after Expiration or Release
- **Category:** Memory Safety
- **Severity:** potential
- **Story Points:** 5
- **Files:** src/BlazorAdmin/Helpers/ToastComponent.cs:43-54, src/BlazorAdmin/Services/ToastService.cs:41-48

ToastComponent subscribes to ToastService.OnHide during OnInitialized, but Dispose unsubscribes only from OnShow. ToastService starts a timer and its elapsed callback invokes OnHide; if the component has already been disposed, HideToast still changes component state and calls StateHasChanged, operating on a released component.
