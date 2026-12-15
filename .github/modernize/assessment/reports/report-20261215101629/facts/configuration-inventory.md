# Configuration & Externalized Settings Inventory

Configuration is split across Web, PublicApi, and Blazor Admin settings, launch profiles, Docker Compose, and central build metadata. Development and Docker profiles provide local endpoints; the Web production path loads SQL connection settings through Azure Key Vault.

## Configuration Sources

| Source | Type | Path / Location | Notes |
|---|---|---|---|
| Web app settings | JSON | `src/Web/appsettings*.json` | Default, Development, and Docker configurations |
| PublicApi app settings | JSON | `src/PublicApi/appsettings*.json` | Default, Development, and Docker configurations |
| Blazor Admin settings | JSON | `src/BlazorAdmin/wwwroot/appsettings*.json` | Default, Development, and Docker API/Web base URLs |
| Launch profiles | JSON | `src/{Web,PublicApi,BlazorAdmin}/Properties/launchSettings.json` | Local Development and Web Production profiles |
| Compose configuration | YAML | `docker-compose.yml`, `docker-compose.override.yml` | Web, API, and SQL container services, ports, and environment |
| Build version management | MSBuild | `Directory.Packages.props` | Central NuGet package versions and target framework |
| SDK selection | JSON | `global.json` | .NET SDK 8.0 feature band |
| Container build files | Dockerfile | `src/Web/Dockerfile`, `src/PublicApi/Dockerfile` | .NET 8 SDK build and ASP.NET runtime images |
| Integration test settings | JSON | `tests/PublicApiIntegrationTests/appsettings.test.json` | Selects in-memory database mode |
| Production secret provider | Azure Key Vault | Configured by Web application environment | Web production loads vault endpoint and connection-setting names from configuration |
| Data Protection key material | XML | `src/Web/key-768c1632-cf7b-41a9-bb7a-bff228ae8fba.xml` | A persisted key file is present in the source tree; it contains sensitive key material and is not reproduced here |

## Build Profiles

| Profile | Activation | Purpose | Key Dependencies / Plugins |
|---|---|---|---|
| Debug | `dotnet build` default or `-c Debug` | Development builds | Standard .NET SDK build |
| Release | `-c Release` | Optimized/publish builds | Standard .NET SDK build and publish |
| net8.0 target | Project target framework | Compiles all application/test projects for .NET 8 | ASP.NET Core and EF Core centrally versioned |

No solution-specific conditional package profile or custom build configuration beyond standard Debug/Release was identified.

## Runtime Profiles

| Profile | Activation Method | Config Files | Key Overrides |
|---|---|---|---|
| Development | `ASPNETCORE_ENVIRONMENT=Development` in launch profiles | `appsettings.Development.json` for each host | HTTPS localhost endpoints, development logging |
| Docker | Compose environment sets `ASPNETCORE_ENVIRONMENT=Docker` | `appsettings.Docker.json` | Container service endpoints, HTTP listener on container port 8080 |
| Production | Web launch profile / host environment | Base appsettings plus environment variables | Web SQL settings read from Azure Key Vault; HTTPS redirection and HSTS |
| Tests | Test host and `appsettings.test.json` | `tests/PublicApiIntegrationTests/appsettings.test.json` | In-memory catalog and identity databases |

There are no explicit `appsettings.Production.json` files in the application projects.

## Properties Inventory

### Web

| Property Key | Default / Value | Profiles | Source |
|---|---|---|---|
| `ConnectionStrings:CatalogConnection` | LocalDB; Docker credential masked | Default, Docker | `src/Web/appsettings*.json` |
| `ConnectionStrings:IdentityConnection` | LocalDB; Docker credential masked | Default, Docker | `src/Web/appsettings*.json` |
| `baseUrls:apiBase` | HTTPS local API; Docker API host | Default, Development, Docker | `src/Web/appsettings*.json` |
| `baseUrls:webBase` | HTTPS local Web; Docker host URL | Default, Development, Docker | `src/Web/appsettings*.json` |
| `CatalogBaseUrl` | Empty | Default | `src/Web/appsettings.json` |
| `AZURE_KEY_VAULT_ENDPOINT` | Environment/host supplied | Production | Read by `src/Web/Program.cs` |
| `AZURE_SQL_CATALOG_CONNECTION_STRING_KEY` | Environment/host supplied setting name | Production | Read by `src/Web/Program.cs`; secret value from Key Vault |
| `AZURE_SQL_IDENTITY_CONNECTION_STRING_KEY` | Environment/host supplied setting name | Production | Read by `src/Web/Program.cs`; secret value from Key Vault |
| `Logging:LogLevel:*` | Warning by default; Debug/Information in Development/Docker | All | Web appsettings |
| `Logging:AllowedHosts` | `*` | Default | `src/Web/appsettings.json` |
| `UseOnlyInMemoryDatabase` | Not enabled by default | Test/optional local configuration | Read by `Infrastructure.Dependencies` |

### PublicApi and Blazor Admin

| Property Key | Default / Value | Profiles | Source |
|---|---|---|---|
| `ConnectionStrings:CatalogConnection` | LocalDB; Docker credential masked | Default, Docker | `src/PublicApi/appsettings*.json` |
| `ConnectionStrings:IdentityConnection` | LocalDB; Docker credential masked | Default, Docker | `src/PublicApi/appsettings*.json` |
| `baseUrls:apiBase` | HTTPS localhost; Docker localhost API | Default, Development, Docker | PublicApi and Blazor Admin settings |
| `baseUrls:webBase` | HTTPS localhost; Docker host URL | Default, Development, Docker | PublicApi and Blazor Admin settings |
| `CatalogBaseUrl` | Empty | Default | `src/PublicApi/appsettings.json` |
| `Logging:IncludeScopes`, `Logging:LogLevel:*` | Host-specific Information/Warning/Debug | Default, Development, Docker | Appsettings |
| `UseOnlyInMemoryDatabase` | `true` | Integration tests | `tests/PublicApiIntegrationTests/appsettings.test.json` |

All literal credentials and key values are masked. See the security assessment for the hard-coded credential findings.

## Startup Parameters & Resource Requirements

| Service | JVM / Runtime Options | Memory | Instance Count |
|---|---|---|---|
| Web | ASP.NET Core; Compose binds `http://+:8080` | No explicit limit found | One Compose service |
| PublicApi | ASP.NET Core; Compose binds `http://+:8080` | No explicit limit found | One Compose service |
| SQL Server | SQL Server/Azure SQL Edge container | No explicit limit found | One Compose service |
| Blazor Admin | Runs in browser, hosted by Web | Browser-managed | No separate service |

No explicit CPU, memory, or replica limits were found in the inspected configuration.

## Startup Dependency Chain

1. SQL Server container starts as the database dependency.
2. Web and PublicApi containers declare Compose dependencies on SQL Server.
3. Blazor Admin is served by Web and calls PublicApi using its configured base URL.
4. The Web production branch loads Key Vault settings before configuring persistent database contexts.

Compose `depends_on` is present, but no SQL readiness health-check/wait policy was identified. See `api-service-contracts.md` for health endpoints.

## Secrets & Sensitive Configuration

| Secret Reference | Type | Storage (masked) |
|---|---|---|
| `AuthorizationConstants.DEFAULT_PASSWORD` | Seeded account password | Source constant `[MASKED]` |
| `AuthorizationConstants.JWT_SECRET_KEY` | JWT signing key | Source constant `[MASKED]` |
| Docker SQL connection strings | SQL Server login credential | `src/Web/appsettings.Docker.json` and `src/PublicApi/appsettings.Docker.json`: `[MASKED]` |
| Web Data Protection XML key | Cryptographic key material | `src/Web/key-768c1632-cf7b-41a9-bb7a-bff228ae8fba.xml`: `[MASKED]` |
| Production SQL connection strings | Database credentials | Azure Key Vault references; values not included |

### Secrets Provisioning Workflow

The Web production host uses a chained Azure credential (Azure Developer CLI or default credential) to access the configured Key Vault. It retrieves catalog and identity connection-string values through configuration-selected setting names. Docker and seeded-account credentials are currently represented in source configuration/constants; no deployment-time secret injection or managed-identity role assignment was identified in repository configuration.

## Feature Flags

| Flag Name | Default | Controlled By |
|---|---|---|
| `UseOnlyInMemoryDatabase` | `false` unless set | Application configuration; enabled in Public API integration test settings |
| ASP.NET Core environment branch | Development/Docker vs Production | `ASPNETCORE_ENVIRONMENT` |

No dedicated feature-flag framework or remote rollout system was identified.

## Framework & Runtime Versions

| Component | Version | Source |
|---|---:|---|
| .NET target framework | `net8.0` | `Directory.Packages.props` and project files |
| .NET SDK | `8.0.x` | `global.json` |
| ASP.NET Core / EF Core | 8.0.2 | `Directory.Packages.props` |
| System.Text.Json / extensions | 8.0.3 / 8.0.0 | `Directory.Packages.props` |
| Azure.Identity | 1.10.4 | `Directory.Packages.props` |
| Entity Framework Core SQL Server | 8.0.2 | `Directory.Packages.props` |
| Docker build/runtime images | .NET SDK 8.0 / ASP.NET 8.0 | `src/Web/Dockerfile`, `src/PublicApi/Dockerfile` |
| Docker SQL image | Azure SQL Edge | `docker-compose.yml` |
