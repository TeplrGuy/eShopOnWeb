# Dependency Map

eShopOnWeb is a .NET 8 reference e-commerce solution (ApplicationCore, Infrastructure, Web, PublicApi, BlazorAdmin, BlazorShared) using NuGet Central Package Management (`Directory.Packages.props`), with 39 production-scope NuGet dependencies across its projects.

## Dependencies

```mermaid
flowchart LR
    App["eShopOnWeb Solution"]
    CPM["Directory.Packages.props (CPM) manages versions"]

    subgraph Web["Web Frameworks / API"]
        AspNetCore["ASP.NET Core 8.0.2 (implicit)"]
        ApiEndpoints["Ardalis.ApiEndpoints 4.1.0"]
        MinimalApi["MinimalApi.Endpoint 1.3.0"]
        MvcTesting["Microsoft.AspNetCore.Mvc 2.2.0"]
        Swashbuckle["Swashbuckle.AspNetCore 6.5.0"]
        SwaggerUI["Swashbuckle.AspNetCore.SwaggerUI 6.5.0"]
        SwaggerAnno["Swashbuckle.AspNetCore.Annotations 6.5.0"]
        Blazor["Microsoft.AspNetCore.Components.WebAssembly 8.0.2"]
        BlazorAuth["Components.WebAssembly.Authentication 8.0.2"]
        BlazorServer["Components.WebAssembly.Server 8.0.2"]
        BlazorInput["BlazorInputFile 0.2.0"]
        BlazoredStorage["Blazored.LocalStorage 4.5.0"]
    end

    subgraph DB["Database / ORM"]
        EFCore["Microsoft.EntityFrameworkCore.SqlServer 8.0.2"]
        EFInMemory["Microsoft.EntityFrameworkCore.InMemory 8.0.2"]
        EFTools["Microsoft.EntityFrameworkCore.Tools 8.0.2"]
        Specification["Ardalis.Specification 7.0.0"]
        SpecEF["Ardalis.Specification.EntityFrameworkCore 7.0.0"]
    end

    subgraph Sec["Security / Identity"]
        IdentityEF["Microsoft.AspNetCore.Identity.EntityFrameworkCore 8.0.2"]
        IdentityUI["Microsoft.AspNetCore.Identity.UI 8.0.2"]
        IdentityCore["Microsoft.Extensions.Identity.Core 8.0.2"]
        JwtBearer["Microsoft.AspNetCore.Authentication.JwtBearer 8.0.2"]
        JwtTokens["System.IdentityModel.Tokens.Jwt 7.3.1"]
        AzureIdentity["Azure.Identity 1.10.4"]
        AzureSecrets["Azure.Extensions.AspNetCore.Configuration.Secrets 1.3.1"]
    end

    subgraph Util["Utilities / Mapping / Validation"]
        AutoMapper["AutoMapper.Extensions.Microsoft.DependencyInjection 12.0.1"]
        GuardClauses["Ardalis.GuardClauses 4.0.1"]
        ResultLib["Ardalis.Result 7.0.0"]
        FluentValidation["FluentValidation 11.9.0"]
        MediatR["MediatR 12.0.1"]
        StartupServices["Ardalis.ListStartupServices 1.1.4"]
        SystemTextJson["System.Text.Json 8.0.3"]
        SystemHttpJson["System.Net.Http.Json 8.0.0"]
        SystemClaims["System.Security.Claims 4.3.0"]
        LoggingConfig["Microsoft.Extensions.Logging.Configuration 8.0.0"]
    end

    subgraph Tooling["Build / Dev Tooling"]
        BundlerMinifier["BuildBundlerMinifier 3.2.449"]
        LibManager["Microsoft.Web.LibraryManager.Build 2.1.175"]
        CodeGenDesign["Microsoft.VisualStudio.Web.CodeGeneration.Design 8.0.0"]
        ContainerTools["Microsoft.VisualStudio.Azure.Containers.Tools.Targets 1.19.6"]
    end

    CPM -.->|"governs versions"| Web
    CPM -.->|"governs versions"| DB
    CPM -.->|"governs versions"| Sec
    CPM -.->|"governs versions"| Util
    CPM -.->|"governs versions"| Tooling

    App -->|"web/api"| Web
    App -->|"persistence"| DB
    App -->|"security"| Sec
    App -->|"utilities"| Util
    App -->|"build tooling"| Tooling
```

### Dependency Summary

| Category | Count | Key Libraries | Notes |
|----------|-------|----------------|-------|
| Web Frameworks / API | 12 | Ardalis.ApiEndpoints 4.1.0, MinimalApi.Endpoint 1.3.0, Swashbuckle.AspNetCore 6.5.0, Blazor WebAssembly 8.0.2 | Mixes minimal API, MVC endpoints, and Blazor WASM hosting models |
| Database / ORM | 5 | EF Core SqlServer/InMemory/Tools 8.0.2, Ardalis.Specification(.EntityFrameworkCore) 7.0.0 | EF InMemory referenced in Web/Infrastructure alongside SqlServer — review production usage |
| Security / Identity | 7 | ASP.NET Identity 8.0.2, JwtBearer 8.0.2, System.IdentityModel.Tokens.Jwt 7.3.1, Azure.Identity 1.10.4 | JWT and cookie-based Identity used together across PublicApi and Web |
| Utilities / Mapping / Validation | 10 | AutoMapper 12.0.1, MediatR 12.0.1, FluentValidation 11.9.0, Ardalis.GuardClauses 4.0.1, Ardalis.Result 7.0.0 | Healthy use of Ardalis ecosystem for CQRS/result patterns |
| Build / Dev Tooling | 4 | BuildBundlerMinifier 3.2.449, Microsoft.Web.LibraryManager.Build 2.1.175, VS CodeGeneration.Design 8.0.0, Azure Containers Tools 1.19.6 | BundlerMinifier and LibMan are legacy client-asset tooling, not actively maintained |

### Version & Compatibility Risks

The solution targets **.NET 8** with most Microsoft packages pinned via the `AspNetVersion` (8.0.2) and `EntityFrameworkCoreVersion` (8.0.2) MSBuild properties, which is current and in support. However, `Microsoft.AspNetCore.Mvc` is pinned at **2.2.0** — a legacy package from .NET Core 2.x that is end-of-life and should be removed/replaced since ASP.NET Core 8 already includes MVC support natively (likely an unused leftover reference). `BlazorInputFile 0.2.0` is an abandoned community package (superseded by built-in `InputFile` component in modern Blazor) and should be migrated off. `BuildBundlerMinifier 3.2.449` and `Microsoft.Web.LibraryManager.Build` are deprecated/unmaintained front-end tooling; modern equivalents (webpack/esbuild/Vite or `libman` CLI replacements) should be considered. `System.Security.Claims 4.3.0` is a very old .NET Standard shim no longer needed on .NET 8 and can likely be removed.

### Notable Observations

- **Central Package Management** (`Directory.Packages.props`) is used consistently — version upgrades can be made in one place, simplifying modernization.
- **Duplicate JSON/mapping concerns**: both `AutoMapper` and `MediatR` plus `Ardalis.Result`/`Ardalis.Specification` add multiple abstraction layers (CQRS-lite + specification pattern) — worth documenting for maintainability.
- **Mixed authentication models**: Identity (cookie-based, Web project) and JWT Bearer (PublicApi) are both present, which is expected for a sample app with separate MVC/Blazor UI and API surface, but should be clearly documented for any security review.
- **Legacy/orphaned packages** (`Microsoft.AspNetCore.Mvc 2.2.0`, `BlazorInputFile`, `BuildBundlerMinifier`, `Microsoft.Web.LibraryManager.Build`) represent straightforward modernization/cleanup candidates with low risk.

## Test Dependencies

| Framework | Version | Notes |
|-----------|---------|-------|
| xunit | 2.7.0 | Primary test framework (UnitTests, IntegrationTests, FunctionalTests) |
| xunit.runner.visualstudio | 2.5.6 | VS/CLI test discovery |
| xunit.runner.console | 2.7.0 | Console test runner |
| MSTest.TestFramework / TestAdapter | 3.2.2 | Used only in PublicApiIntegrationTests (second framework in the same solution) |
| Microsoft.NET.Test.Sdk | 17.9.0 | Common test SDK across all test projects |
| NSubstitute | 5.1.0 | Mocking framework (Unit/Integration tests) |
| NSubstitute.Analyzers.CSharp | 1.0.17 | Analyzer support for NSubstitute |
| Microsoft.AspNetCore.Mvc.Testing | 8.0.2 | In-process functional/integration test host |
| Microsoft.EntityFrameworkCore.InMemory | 8.0.2 | In-memory DB provider for test isolation |
| coverlet.collector | 6.0.2 | Code coverage collection (PublicApiIntegrationTests) |
| dotnet-xunit (CLI tool) | 2.3.1 | Legacy CLI tool reference in FunctionalTests |

Total test-scope dependencies: 11

The solution uses **two different test frameworks** (xUnit across most test projects, MSTest in `PublicApiIntegrationTests`) — consolidating to a single framework would reduce maintenance overhead. The `dotnet-xunit` CLI tool reference (2.3.1) in `FunctionalTests.csproj` is obsolete under the modern `dotnet test` tooling and can be removed. No contract-testing or dedicated API-contract test library was detected beyond `Microsoft.AspNetCore.Mvc.Testing`-based integration tests.
