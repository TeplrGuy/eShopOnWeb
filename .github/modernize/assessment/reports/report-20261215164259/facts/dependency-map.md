# Dependency Map

eShopOnWeb declares 39 unique production packages across its application projects and 11 unique test packages. Central package management is enabled in `Directory.Packages.props`; 77 package references are declared across the projects.

## Dependencies

```mermaid
flowchart LR
    App["eShopOnWeb"]
    subgraph Web["Web Frameworks"]
        ApiEndpoints["Ardalis.ApiEndpoints 4.1.0"]
        MinimalEndpoint["MinimalApi.Endpoint 1.3.0"]
        BlazorWasm["ASP.NET Core Blazor WebAssembly 8.0.2"]
        BlazorServer["ASP.NET Core WebAssembly Server 8.0.2"]
        MvcLegacy["Microsoft.AspNetCore.Mvc 2.2.0"]
        WebHelpers["ASP.NET Core Identity UI and diagnostics 8.0.2"]
    end
    subgraph Data["Database and ORM"]
        EfSql["EF Core SQL Server 8.0.2"]
        EfMemory["EF Core InMemory 8.0.2"]
        EfTools["EF Core Tools 8.0.2"]
        IdentityEf["Identity EF Core 8.0.2"]
        SpecEf["Ardalis.Specification EF Core 7.0.0"]
    end
    subgraph Security["Security and Cloud"]
        JwtBearer["ASP.NET Core JWT bearer"]
        JwtTokens["System.IdentityModel.Tokens.Jwt 7.3.1"]
        AzureIdentity["Azure.Identity 1.10.4"]
        AzureSecrets["Azure configuration secrets 1.3.1"]
    end
    subgraph Utilities["Business and Mapping"]
        Spec["Ardalis.Specification 7.0.0"]
        Guard["Ardalis.GuardClauses 4.0.1"]
        Result["Ardalis.Result 7.0.0"]
        Mapper["AutoMapper DI 12.0.1"]
        MediatR["MediatR 12.0.1"]
        Validation["FluentValidation 11.9.0"]
        Json["System.Text.Json 8.0.3"]
    end
    subgraph Tooling["Build and Supporting Libraries"]
        Swagger["Swashbuckle.AspNetCore 6.5.0"]
        LocalStorage["Blazored.LocalStorage 4.5.0"]
        Misc["Additional 15 production packages; versions centrally managed"]
    end
    App -->|"web and API"| Web
    App -->|"persistence"| Data
    App -->|"authentication and secrets"| Security
    App -->|"application behavior"| Utilities
    App -->|"documentation and client support"| Tooling
```

### Dependency Summary

| Category | Count | Key Libraries | Notes |
|---|---:|---|---|
| Web Frameworks | 12 | ASP.NET Core 8.0.2, Blazor WebAssembly 8.0.2, Ardalis.ApiEndpoints 4.1.0, MinimalApi.Endpoint 1.3.0 | MVC/Razor and hosted Blazor are used alongside a separate API host. |
| Database / ORM | 5 | EF Core SQL Server and InMemory 8.0.2, Identity EF Core 8.0.2, Ardalis.Specification EF Core 7.0.0 | EF Core migrations and SQL Server providers are present. |
| Security / Cloud | 4 | ASP.NET Core JWT bearer, System.IdentityModel.Tokens.Jwt 7.3.1, Azure.Identity 1.10.4, Azure configuration secrets 1.3.1 | Identity, token validation, and Key Vault configuration. |
| Utilities | 12 | Ardalis.Specification 7.0.0, AutoMapper 12.0.1, MediatR 12.0.1, FluentValidation 11.9.0 | Includes guards, result types, serialization, and shared application helpers. |
| Logging / Build / API documentation | 6 | Swashbuckle 6.5.0, Ardalis.ListStartupServices 1.1.4, .NET code-generation/build tooling | Mostly development, API documentation, or build-time packages. |

### Version & Compatibility Risks

The solution targets `net8.0` and central package versions align most ASP.NET Core and EF Core packages at 8.0.2. `Microsoft.AspNetCore.Mvc` is separately declared at 2.2.0, significantly older than the target runtime, and should be checked for compatibility and whether it is still required. Several packages are development/build tooling and should be considered separately from runtime dependencies.

### Notable Observations

- Central package management is enabled; versions are maintained in `Directory.Packages.props`.
- The solution combines xUnit and MSTest across different test projects.
- `Microsoft.EntityFrameworkCore.InMemory` is used in production project references as well as tests for local/test configuration.
- No standalone distributed cache or message-broker client package was identified; caching uses framework/browser facilities.

## Test Dependencies

| Framework / Package | Version | Notes |
|---|---:|---|
| xUnit and Visual Studio runner | 2.7.0 / 2.5.6 | Unit, integration, and functional test projects |
| MSTest adapter and framework | 3.2.2 | Public API integration tests |
| Microsoft.NET.Test.Sdk | 17.9.0 | Test execution infrastructure |
| NSubstitute and analyzer | 5.1.0 / 1.0.17 | Test doubles |
| Microsoft.AspNetCore.Mvc.Testing | centrally managed at 8.0.2 | In-process web/API integration tests |
| EF Core InMemory | centrally managed at 8.0.2 | Isolated test data stores |
| coverlet.collector | 6.0.2 | Coverage collection |
| xunit.runner.console | 2.7.0 | Console test runner |

Total test-scope package references: 22 (11 unique packages). Test infrastructure includes both xUnit and MSTest; no contract-testing framework was identified.
