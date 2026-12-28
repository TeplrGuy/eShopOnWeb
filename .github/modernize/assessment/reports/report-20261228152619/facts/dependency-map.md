# Dependency Map

eShopOnWeb declares 39 unique direct production package dependencies across its .NET projects. Package versions are centrally managed in `Directory.Packages.props`.

## Dependencies

```mermaid
flowchart LR
    App["eShopOnWeb"]

    subgraph Web["Web Frameworks and API"]
        ApiEndpoints["Ardalis.ApiEndpoints 4.1.0"]
        StartupServices["Ardalis.ListStartupServices 1.1.4"]
        BlazorInput["BlazorInputFile 0.2.0"]
        LocalStorage["Blazored.LocalStorage 4.5.0"]
        ComponentsAuth["Microsoft.AspNetCore.Components.Authorization 8.0.2"]
        ComponentsWasm["Microsoft.AspNetCore.Components.WebAssembly 8.0.2"]
        ComponentsWasmAuth["Microsoft.AspNetCore.Components.WebAssembly.Authentication 8.0.2"]
        ComponentsWasmDev["Microsoft.AspNetCore.Components.WebAssembly.DevServer 8.0.2"]
        ComponentsWasmServer["Microsoft.AspNetCore.Components.WebAssembly.Server 8.0.2"]
        EfDiagnostics["Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore 8.0.2"]
        MinimalEndpoint["MinimalApi.Endpoint 1.3.0"]
        CodeGen["Microsoft.VisualStudio.Web.CodeGeneration.Design 8.0.0"]
        LibraryManager["Microsoft.Web.LibraryManager.Build 2.1.175"]
    end
    subgraph Database["Database and ORM"]
        EfSpecification["Ardalis.Specification.EntityFrameworkCore 7.0.0"]
        EfInMemory["Microsoft.EntityFrameworkCore.InMemory 8.0.2"]
        EfSqlServer["Microsoft.EntityFrameworkCore.SqlServer 8.0.2"]
        EfTools["Microsoft.EntityFrameworkCore.Tools 8.0.2"]
    end
    subgraph Security["Security and Cloud Configuration"]
        KeyVaultConfig["Azure.Extensions.AspNetCore.Configuration.Secrets 1.3.1"]
        AzureIdentity["Azure.Identity 1.10.4"]
        JwtBearer["Microsoft.AspNetCore.Authentication.JwtBearer 8.0.2"]
        IdentityEf["Microsoft.AspNetCore.Identity.EntityFrameworkCore 8.0.2"]
        IdentityUi["Microsoft.AspNetCore.Identity.UI 8.0.2"]
        IdentityCore["Microsoft.Extensions.Identity.Core 8.0.2"]
        Jwt["System.IdentityModel.Tokens.Jwt 7.3.1"]
    end
    subgraph Logging["Logging"]
        LoggingConfig["Microsoft.Extensions.Logging.Configuration 8.0.0"]
    end
    subgraph Utilities["Utilities and Application Libraries"]
        Guard["Ardalis.GuardClauses 4.0.1"]
        Result["Ardalis.Result 7.0.0"]
        Specification["Ardalis.Specification 7.0.0"]
        AutoMapper["AutoMapper.Extensions.Microsoft.DependencyInjection 12.0.1"]
        Bundler["BuildBundlerMinifier 3.2.449"]
        Validation["FluentValidation 11.9.0"]
        MediatR["MediatR 12.0.1"]
        ContainerTools["Microsoft.VisualStudio.Azure.Containers.Tools.Targets 1.19.6"]
        HttpJson["System.Net.Http.Json 8.0.0"]
        Claims["System.Security.Claims 4.3.0"]
        Json["System.Text.Json 8.0.3"]
        Swagger["Swashbuckle.AspNetCore 6.5.0"]
        SwaggerUi["Swashbuckle.AspNetCore.SwaggerUI 6.5.0"]
        SwaggerAnnotations["Swashbuckle.AspNetCore.Annotations 6.5.0"]
    end

    App -->|"presentation and endpoints"| Web
    App -->|"persistence"| Database
    App -->|"identity and credentials"| Security
    App -->|"diagnostics"| Logging
    App -->|"shared application functionality"| Utilities
```

### Dependency Summary

| Category | Count | Key Libraries | Notes |
|---|---:|---|---|
| Web Frameworks and API | 13 | ASP.NET Core Components, Ardalis API Endpoints, MinimalApi.Endpoint | Includes Blazor WebAssembly and server integration packages |
| Database and ORM | 4 | Entity Framework Core SQL Server, InMemory, Ardalis Specification EF Core | SQL Server is the configured persistent provider; in-memory is used for testing and optional local setup |
| Security and Cloud Configuration | 7 | ASP.NET Core Identity, JWT bearer, Azure Identity, Key Vault provider | Covers authentication, identity persistence, and production secret configuration |
| Logging | 1 | Microsoft.Extensions.Logging.Configuration | Logging configuration package |
| Utilities and Application Libraries | 14 | Ardalis libraries, AutoMapper, MediatR, FluentValidation, Swashbuckle | Includes domain helpers, API documentation, and serialization support |
| Messaging | 0 | — | No direct messaging package was found in the project files |
| External caching | 0 | — | No external cache client is declared; the app uses the framework-provided in-memory cache |

### Version & Compatibility Risks

The solution targets `net8.0` and centrally pins the ASP.NET Core and Entity Framework Core package families to 8.0.2. These versions should be reviewed as part of the requested .NET 10 upgrade assessment, with compatibility checked before updating the cross-project package set.

### Notable Observations

- Central package management makes shared version changes explicit, but the shared package families should be upgraded together.
- The project uses both controller/endpoint API libraries and three Swashbuckle packages for API documentation.
- `BlazorInputFile` is pinned to 0.2.0; verify continued compatibility with the current Blazor implementation during modernization.

## Test Dependencies

| Framework or library | Version | Notes |
|---|---|---|
| Microsoft.NET.Test.Sdk | 17.9.0 | Test discovery and execution |
| xUnit | 2.7.0 | Used by unit, integration, and functional test projects |
| xUnit Visual Studio runner | 2.5.6 | Test adapter |
| xUnit console runner | 2.7.0 | Referenced by unit tests |
| MSTest adapter and framework | 3.2.2 | Used by Public API integration tests |
| NSubstitute | 5.1.0 | Test doubles |
| NSubstitute analyzers | 1.0.17 | Compile-time test analysis |
| ASP.NET Core MVC Testing | 8.0.2 | In-process web application testing |
| Entity Framework Core InMemory | 8.0.2 | In-memory persistence for test scenarios |
| coverlet.collector | 6.0.2 | Coverage collection |

Total test-scope dependencies: 11

The solution has unit, integration, functional, and Public API integration test projects. It uses both xUnit and MSTest, so test tooling and execution conventions span more than one framework.
