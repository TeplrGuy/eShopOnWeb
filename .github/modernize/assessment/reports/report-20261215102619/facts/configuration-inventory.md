# Configuration & Externalized Settings Inventory

eShopOnWeb is a .NET 8 solution with three deployable front-ends (Web MVC/Razor+Blazor, PublicApi, BlazorAdmin WASM) configured via layered `appsettings.*.json` files, Docker Compose overrides, environment variables, and Azure Key Vault for production secrets.

## Configuration Sources

| Source | Type | Path/Location | Notes |
|---|---|---|---|
| Web base settings | JSON | `src/Web/appsettings.json` | Base config: connection strings, base URLs, logging |
| Web Development overrides | JSON | `src/Web/appsettings.Development.json` | Loaded when `ASPNETCORE_ENVIRONMENT=Development` |
| Web Docker overrides | JSON | `src/Web/appsettings.Docker.json` | Loaded when `ASPNETCORE_ENVIRONMENT=Docker` |
| PublicApi base settings | JSON | `src/PublicApi/appsettings.json` | Base config: connection strings, base URLs, logging |
| PublicApi Development overrides | JSON | `src/PublicApi/appsettings.Development.json` | — |
| PublicApi Docker overrides | JSON | `src/PublicApi/appsettings.Docker.json` | — |
| BlazorAdmin base settings | JSON | `src/BlazorAdmin/wwwroot/appsettings.json` | Served statically to WASM client |
| BlazorAdmin Development overrides | JSON | `src/BlazorAdmin/wwwroot/appsettings.Development.json` | — |
| BlazorAdmin Docker overrides | JSON | `src/BlazorAdmin/wwwroot/appsettings.Docker.json` | — |
| Integration test settings | JSON | `tests/PublicApiIntegrationTests/appsettings.test.json` | Forces `UseOnlyInMemoryDatabase: true`; explicitly loaded via `AddConfigurationFile` in PublicApi `Program.cs` |
| Launch profiles | JSON | `src/Web/Properties/launchSettings.json`, `src/PublicApi/Properties/launchSettings.json`, `src/BlazorAdmin/Properties/launchSettings.json` | Sets `ASPNETCORE_ENVIRONMENT` / `ASPNETCORE_URLS` per debug profile (IIS Express, Project, WSL, Docker) |
| Docker Compose base | YAML | `docker-compose.yml` | Defines `eshopwebmvc`, `eshoppublicapi`, `sqlserver` (azure-sql-edge) services and `depends_on` |
| Docker Compose override | YAML | `docker-compose.override.yml` | Sets `ASPNETCORE_ENVIRONMENT=Docker`, `ASPNETCORE_URLS`, port mappings, user-secrets/HTTPS volume mounts |
| Azure Developer CLI manifest | YAML | `azure.yaml` | Declares `web` service (`src/Web`, csharp, hosted on Azure App Service) |
| Bicep infrastructure | Bicep | `infra/main.bicep`, `infra/core/security/keyvault.bicep`, `infra/core/security/keyvault-access.bicep`, `infra/core/database/sqlserver/sqlserver.bicep`, `infra/core/host/appservice*.bicep` | Provisions Key Vault, Azure SQL, App Service and wires `appSettings` (Key Vault endpoint, SQL connection-string secret-name keys) |
| Bicep parameters | JSON | `infra/main.parameters.json` | Deployment parameter values (environment name, location, principal id) |
| Secret store | Azure Key Vault | Referenced via `AZURE_KEY_VAULT_ENDPOINT` | Catalog/Identity SQL connection strings stored as Key Vault secrets, resolved at runtime via `Azure.Extensions.AspNetCore.Configuration.Secrets` |
| User secrets (dev) | .NET User Secrets | `UserSecretsId` in `Web.csproj` (`aspnet-Web2-...`) and `PublicApi.csproj` (`5b662463-...`) | Local developer secret store, mounted into containers via `~/.microsoft/usersecrets` volume in `docker-compose.override.yml` |
| Central package versions | MSBuild props | `Directory.Packages.props` | Central package version management (`ManagePackageVersionsCentrally`) and shared `TargetFramework` |

## Build Profiles

| Profile | Activation | Purpose | Key Dependencies/Plugins |
|---|---|---|---|
| Debug (default MSBuild config) | Automatic (default `dotnet build`) | Local development build, symbols included | Standard SDK toolchain |
| Release | Manual (`--configuration Release`, used by CI and Dockerfiles) | Optimized build/publish for CI and container images | `BuildBundlerMinifier` (Web.csproj: `Condition="'$(Configuration)'=='Release'"` bundles/minifies static assets only in Release) |
| Docker multi-stage build (`src/Web/Dockerfile`) | Manual (`docker build` / `docker-compose build`) | Builds from `mcr.microsoft.com/dotnet/sdk:8.0`, publishes, then copies into `mcr.microsoft.com/dotnet/aspnet:8.0` runtime image | `dotnet restore`, `dotnet publish -c Release` |
| Docker multi-stage build (`src/PublicApi/Dockerfile`) | Manual (`docker build` / `docker-compose build`, or VS Fast Mode) | Separate `base`/`build`/`publish`/`final` stages for faster inner-loop debugging | `dotnet build`/`dotnet publish -c Release` |
| CI build (GitHub Actions) | Automatic on `push`, `pull_request`, `workflow_dispatch` | Restores, builds, and tests the full solution | `actions/setup-dotnet@v1` pinned to `dotnet-version: '8.0.x'` (`include-prerelease: true`) |

## Runtime Profiles

| Profile | Activation Method | Config Files | Key Overrides |
|---|---|---|---|
| Development | `ASPNETCORE_ENVIRONMENT=Development` (default in all `launchSettings.json` profiles) | `appsettings.json` + `appsettings.Development.json` | Verbose logging (`Default: Debug`), LocalDB connection strings active, in-process SQL config branch (`Dependencies.ConfigureServices`) used in `Web/Program.cs` |
| Docker | `ASPNETCORE_ENVIRONMENT=Docker` (set in `docker-compose.override.yml`) | `appsettings.json` + `appsettings.Docker.json` | Points at `sqlserver` container host, `host.docker.internal` base URLs, `ASPNETCORE_URLS=http://+:8080`; still routed through the same "Development or Docker" code branch in `Program.cs` (local SQL Server, no Key Vault) |
| Production (implicit — anything not Development/Docker) | `ASPNETCORE_ENVIRONMENT` unset or `Production` | `appsettings.json` only (no `appsettings.Production.json` present) | Switches `Web/Program.cs` to the Azure Key Vault + managed-identity branch: resolves `AZURE_KEY_VAULT_ENDPOINT`, then connection strings via `AZURE_SQL_CATALOG_CONNECTION_STRING_KEY` / `AZURE_SQL_IDENTITY_CONNECTION_STRING_KEY` indirection |
| Test | `UseOnlyInMemoryDatabase=true` (via `appsettings.test.json`, explicitly loaded in `PublicApi/Program.cs`) | `appsettings.test.json` | Forces EF Core InMemory provider for `CatalogContext` and `AppIdentityDbContext` instead of SQL Server |

> Note: Profiles do not compose (no combined `profileA,profileB` activation pattern); exactly one `ASPNETCORE_ENVIRONMENT` value is active per run, and config layering is the standard ASP.NET Core `appsettings.json` → `appsettings.{Environment}.json` → environment variables → Key Vault chain.

## Properties Inventory

### Web (`src/Web`)

| Property Key | Default (`appsettings.json`) | Profiles | Source |
|---|---|---|---|
| `baseUrls:apiBase` | `https://localhost:5099/api/` | Docker: `http://localhost:5200/api/` | JSON config, bound to `BaseUrlConfiguration` |
| `baseUrls:webBase` | `https://localhost:44315/` | Docker: `http://host.docker.internal:5106/` | JSON config, bound to `BaseUrlConfiguration` |
| `ConnectionStrings:CatalogConnection` | `Server=(localdb)\mssqllocaldb;...Microsoft.eShopOnWeb.CatalogDb;` | Docker: `Server=sqlserver,1433;...User Id=sa;[MASKED];` | JSON config; in Production replaced by Key Vault secret via `AZURE_SQL_CATALOG_CONNECTION_STRING_KEY` indirection |
| `ConnectionStrings:IdentityConnection` | `Server=(localdb)\mssqllocaldb;...Microsoft.eShopOnWeb.Identity;` | Docker: `Server=sqlserver,1433;...User Id=sa;[MASKED];` | JSON config; in Production replaced by Key Vault secret via `AZURE_SQL_IDENTITY_CONNECTION_STRING_KEY` indirection |
| `CatalogBaseUrl` | `""` (empty) | — | JSON config; if non-empty, used as request `PathBase` |
| `UseOnlyInMemoryDatabase` | not set (falsy) | — | Read via `configuration["UseOnlyInMemoryDatabase"]` in `Infrastructure/Dependencies.cs`; parsed as bool |
| `Logging:LogLevel:Default` | `Warning` | Development/Docker: `Debug` | JSON config |
| `Logging:LogLevel:Microsoft` / `System` | `Warning` | Development/Docker: `Information` | JSON config |
| `Logging:AllowedHosts` | `*` | — | JSON config |
| `AZURE_KEY_VAULT_ENDPOINT` | not set locally | Production only | Environment variable / App Service app setting (from Bicep output `keyVault.outputs.endpoint`) |
| `AZURE_SQL_CATALOG_CONNECTION_STRING_KEY` | not set locally | Production only | Environment variable (App Service app setting) → Key Vault secret name `AZURE-SQL-CATALOG-CONNECTION-STRING` |
| `AZURE_SQL_IDENTITY_CONNECTION_STRING_KEY` | not set locally | Production only | Environment variable (App Service app setting) → Key Vault secret name `AZURE-SQL-IDENTITY-CONNECTION-STRING` |

### PublicApi (`src/PublicApi`)

| Property Key | Default (`appsettings.json`) | Profiles | Source |
|---|---|---|---|
| `baseUrls:apiBase` | `https://localhost:5099/api/` | Docker: `http://localhost:5200/api/` | JSON config, bound to `BaseUrlConfiguration` |
| `baseUrls:webBase` | `https://localhost:5001/` (Development override differs) | Docker: `http://host.docker.internal:5106/` | JSON config; used to build CORS policy origin |
| `ConnectionStrings:CatalogConnection` | `Server=(localdb)\mssqllocaldb;...` | Docker: `Server=sqlserver,1433;...[MASKED]` | JSON config |
| `ConnectionStrings:IdentityConnection` | `Server=(localdb)\mssqllocaldb;...` | Docker: `Server=sqlserver,1433;...[MASKED]` | JSON config |
| `CatalogBaseUrl` | `""` | — | JSON config |
| `UseOnlyInMemoryDatabase` | not set in base files; `true` in `appsettings.test.json` | Test only | Read via `configuration["UseOnlyInMemoryDatabase"]` |
| `Logging:LogLevel:Default` | `Warning` | Development: `Debug`; Docker: `Information` | JSON config |

### BlazorAdmin (`src/BlazorAdmin/wwwroot`)

| Property Key | Default | Profiles | Source |
|---|---|---|---|
| `baseUrls:apiBase` | `https://localhost:5099/api/` | Docker: `http://localhost:5200/api/` | Static JSON served to WASM client, bound to `BaseUrlConfiguration` |
| `baseUrls:webBase` | `https://localhost:44315/` | Docker: `http://host.docker.internal:5106/` | Static JSON served to WASM client |
| `Logging:LogLevel:*` | `Information`/`Warning` | — | Static JSON config |

> Note: Total discovered properties are below the 100-property threshold; no grouping/collapsing was required.

## Startup Parameters & Resource Requirements

| Service | JVM/Runtime Options | Memory | Instance Count |
|---|---|---|---|
| `eshopwebmvc` (Web) | .NET 8 runtime (`mcr.microsoft.com/dotnet/aspnet:8.0`); `ASPNETCORE_ENVIRONMENT=Docker`, `ASPNETCORE_URLS=http://+:8080` (compose override) | Not constrained in `docker-compose.yml`/`docker-compose.override.yml` (no `mem_limit`/`deploy.resources`) | 1 (single compose service instance; no replica/scale config) |
| `eshoppublicapi` (PublicApi) | .NET 8 runtime; `ASPNETCORE_ENVIRONMENT=Docker`, `ASPNETCORE_URLS=http://+:8080` | Not constrained | 1 |
| `sqlserver` | `mcr.microsoft.com/azure-sql-edge` image; `ACCEPT_EULA=Y`, `SA_PASSWORD=[MASKED]` | Not constrained | 1 |

> Note: No JVM applies (this is a .NET/C# codebase, not Java). No Kubernetes manifests, resource `limits/requests`, or scaling configuration were found in the repository — only Docker Compose port mappings and environment variables are defined. Azure App Service plan SKU/capacity (if any) would live in `infra/core/host/appserviceplan.bicep` and `infra/main.parameters.json`, which do not hard-code a tier in the parameters file.

## Startup Dependency Chain

1. `sqlserver` container starts first — `eshopwebmvc` and `eshoppublicapi` declare `depends_on: ["sqlserver"]` in `docker-compose.yml` (basic Compose ordering only; **no health-check wait condition** is configured, so the app may start before SQL Server is ready to accept connections).
2. `eshopwebmvc` and `eshoppublicapi` start in parallel after `sqlserver` is scheduled; both perform their own EF Core database seeding at startup (`CatalogContextSeed.SeedAsync`, `AppIdentityDbContextSeed.SeedAsync` inside a `using (scope)` block in each `Program.cs`), wrapped in try/catch so seeding failures are logged but do not crash the app.
3. Readiness is exposed via ASP.NET Core Health Checks in `Web/Program.cs`: `/health` endpoint plus tagged checks `home_page_health_check` and `api_health_check` (`ApiHealthCheck`, `HomePageHealthCheck`), mapped via `app.MapHealthChecks(...)`.
4. PublicApi has no dedicated health-check endpoint registered in `PublicApi/Program.cs` (only Swagger UI and `ExceptionMiddleware`).
5. No explicit startup timeout configuration, `dockerize`/wait-for-TCP scripts, or Kubernetes readiness/liveness probes were found.

## Secrets & Sensitive Configuration

| Secret Reference | Type | Storage (masked) |
|---|---|---|
| `ConnectionStrings:CatalogConnection` (SQL Server, Docker profile) | Connection string with credentials | `User Id=sa;Password=[MASKED]` in `appsettings.Docker.json` (checked into source — not Key Vault-backed locally) |
| `ConnectionStrings:IdentityConnection` (SQL Server, Docker profile) | Connection string with credentials | `User Id=sa;Password=[MASKED]` in `appsettings.Docker.json` |
| `sqlserver` container `SA_PASSWORD` | Database admin password | `[MASKED]` plaintext env var in `docker-compose.yml` |
| `AZURE-SQL-CATALOG-CONNECTION-STRING` | Key Vault secret (production Catalog DB connection string) | Referenced only by Key Vault secret name via `AZURE_SQL_CATALOG_CONNECTION_STRING_KEY`; value never present in repo |
| `AZURE-SQL-IDENTITY-CONNECTION-STRING` | Key Vault secret (production Identity DB connection string) | Referenced only by Key Vault secret name via `AZURE_SQL_IDENTITY_CONNECTION_STRING_KEY`; value never present in repo |
| `AuthorizationConstants.JWT_SECRET_KEY` | Hard-coded JWT signing key (PublicApi JWT Bearer auth) | `[MASKED]` constant in `ApplicationCore/Constants/AuthorizationConstants.cs` — **not externalized**, checked into source |
| `UserSecretsId` (Web: `aspnet-Web2-...`, PublicApi: `5b662463-...`) | .NET User Secrets store reference | Local dev secrets, mounted read-only into containers via `~/.microsoft/usersecrets` volume |
| HTTPS dev certificate | TLS private key | Mounted read-only via `~/.aspnet/https` volume in `docker-compose.override.yml` |

No encryption-at-rest mechanism (Jasypt/DPAPI/sealed secrets) is applied to configuration values; sensitive values in Docker/compose files are plaintext, while production relies on Azure Key Vault + managed identity instead of encrypting values in place.

### Secrets Provisioning Workflow

- **Secret source**: Azure Key Vault (provisioned by `infra/core/security/keyvault.bicep`), holding `AZURE-SQL-CATALOG-CONNECTION-STRING` and `AZURE-SQL-IDENTITY-CONNECTION-STRING` secrets written by the Azure SQL Bicep modules (`infra/core/database/sqlserver/sqlserver.bicep`).
- **Identity/access model**: `infra/core/security/keyvault-access.bicep` grants a Key Vault access policy (`secrets: ['get', 'list']`) to a `principalId` — the App Service's system-assigned managed identity (`web.outputs.identityPrincipalId` in `infra/main.bicep`). At runtime, `Web/Program.cs` authenticates with `ChainedTokenCredential(AzureDeveloperCliCredential, DefaultAzureCredential)`, which resolves to the App Service managed identity in Azure and the logged-in `azd`/developer identity locally.
- **Provisioning sequence**: `azd`/Bicep deployment creates Key Vault → creates Azure SQL servers/databases and stores their connection strings as Key Vault secrets → grants the Web App Service's managed identity `get`/`list` access policy on the vault → sets App Service app settings `AZURE_KEY_VAULT_ENDPOINT`, `AZURE_SQL_CATALOG_CONNECTION_STRING_KEY`, `AZURE_SQL_IDENTITY_CONNECTION_STRING_KEY` to point the app at the vault and the specific secret names (not raw values).
- **Which services need which secrets**: Only the `web` service (App Service host for the Web project, per `azure.yaml`) is wired to Key Vault in Bicep; PublicApi/BlazorAdmin have no corresponding Bicep/Key Vault wiring in this repo and rely on local `appsettings.*.json`/Docker Compose connection strings only.

## Feature Flags

| Flag Name | Default | Controlled By |
|---|---|---|
| `UseOnlyInMemoryDatabase` | `false` (absent in base `appsettings.json`) | Configuration key read in `Infrastructure/Dependencies.cs`; when `true` (set in `tests/PublicApiIntegrationTests/appsettings.test.json`), switches both `CatalogContext` and `AppIdentityDbContext` from SQL Server to EF Core InMemory provider. No feature-flag framework (FeatureManagement, LaunchDarkly, Unleash) is used. |
| Environment-branch toggle (`Development`/`Docker` vs. other) | `Development`/`Docker` path | `if (builder.Environment.IsDevelopment() || builder.Environment.EnvironmentName == "Docker")` in `Web/Program.cs` — not a formal flag but functions as one, selecting local SQL Server + Dependencies.ConfigureServices vs. Azure Key Vault + managed identity + direct `AddDbContext` wiring |

No `@ConditionalOnProperty`-style conditional service registration, A/B testing, or gradual-rollout configuration was found.

## Framework & Runtime Versions

| Component | Version | Source |
|---|---|---|
| Target Framework (all projects) | `net8.0` | `Directory.Packages.props` (`<TargetFramework>net8.0</TargetFramework>`) |
| ASP.NET Core / Microsoft.AspNetCore.* packages | `8.0.2` (`$(AspNetVersion)`) | `Directory.Packages.props` |
| Entity Framework Core (SqlServer/InMemory/Tools) | `8.0.2` (`$(EntityFramworkCoreVersion)`) | `Directory.Packages.props` |
| System.* extension packages | `8.0.0` (`$(SystemExtensionVersion)`) | `Directory.Packages.props` |
| .NET SDK (CI) | `8.0.x` (prerelease included) | `.github/workflows/dotnetcore.yml` (`actions/setup-dotnet@v1`) |
| Docker base images | `mcr.microsoft.com/dotnet/sdk:8.0` (build), `mcr.microsoft.com/dotnet/aspnet:8.0` (runtime) | `src/Web/Dockerfile`, `src/PublicApi/Dockerfile` |
| SQL Server (local/dev container) | Azure SQL Edge (`mcr.microsoft.com/azure-sql-edge`, latest tag) | `docker-compose.yml` |
| Azure.Identity | `1.10.4` | `Directory.Packages.props` |
| Azure.Extensions.AspNetCore.Configuration.Secrets | `1.3.1` | `Directory.Packages.props` |
| MediatR | `12.0.1` | `Directory.Packages.props` |
| AutoMapper.Extensions.Microsoft.DependencyInjection | `12.0.1` | `Directory.Packages.props` |
| Ardalis.Specification / Ardalis.ApiEndpoints / Ardalis.Result / Ardalis.GuardClauses | `7.0.0` / `4.1.0` / `7.0.0` / `4.0.1` | `Directory.Packages.props` |
| Swashbuckle.AspNetCore (+ SwaggerUI/Annotations) | `6.5.0` | `Directory.Packages.props` |
| System.IdentityModel.Tokens.Jwt | `7.3.1` | `Directory.Packages.props` |
| xunit / xunit.runner.visualstudio / MSTest / coverlet.collector | `2.7.0` / `2.5.6` / `3.2.2` / `6.0.2` | `Directory.Packages.props` (test projects) |
| Build tool | MSBuild (via `dotnet build`/`dotnet publish`), central package management (`ManagePackageVersionsCentrally=true`) | `Directory.Packages.props`, `.github/workflows/dotnetcore.yml` |
