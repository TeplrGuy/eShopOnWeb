# Configuration & Externalized Settings Inventory

The solution combines JSON settings, launch profiles, environment variables, Docker Compose, and Bicep deployment parameters. Local and container SQL credentials are present in configuration sources and are masked below; the cloud deployment provisions connection secrets in Azure Key Vault.

## Configuration Sources

| Source | Type | Path or location | Notes |
|---|---|---|---|
| Web settings | JSON | `src/Web/appsettings.json`, `appsettings.Development.json`, `appsettings.Docker.json` | Default, Development, and Docker overrides |
| Public API settings | JSON | `src/PublicApi/appsettings.json`, `appsettings.Development.json`, `appsettings.Docker.json` | Includes API and Web base URLs; default and Docker variants contain database settings |
| Blazor Admin settings | JSON | `src/BlazorAdmin/wwwroot/appsettings.json`, `appsettings.Development.json`, `appsettings.Docker.json` | Browser client base URLs |
| Public API test settings | JSON | `tests/PublicApiIntegrationTests/appsettings.test.json` | Enables the in-memory database for tests |
| Launch profiles | JSON | `src/Web/Properties/launchSettings.json`, `src/PublicApi/Properties/launchSettings.json`, `src/BlazorAdmin/Properties/launchSettings.json` | Local Development, Production, IIS Express, WSL, and Docker profiles |
| Docker Compose | YAML | `docker-compose.yml`, `docker-compose.override.yml` | Configures app environments, listening ports, database container, and local secret inputs |
| Infrastructure deployment | Bicep and JSON | `infra/main.bicep`, `infra/main.parameters.json`, `infra/core/**` | Azure App Service, SQL Server, Key Vault, system-assigned identity, and secure password parameters |
| Azure Developer CLI | YAML | `azure.yaml` | Declares the `web` project hosted on App Service |
| SDK and package versions | JSON and MSBuild XML | `global.json`, `Directory.Packages.props` | Pins the .NET SDK feature band and central package versions |
| Runtime secret store | Azure service | Azure Key Vault configured by `infra/` | Production Web startup reads Key Vault using Azure Identity |

No separate external configuration repository or .NET configuration server was identified.

## Build Profiles

| Profile | Activation | Purpose | Key dependencies or plugins |
|---|---|---|---|
| Debug | Default `dotnet build` configuration | Local debugging and development | Standard project dependencies |
| Release | `dotnet build/publish -c Release`; used by Dockerfiles | Optimized deployment build | Web conditionally includes `BuildBundlerMinifier` |
| Docker build | Dockerfile build stage | Publishes Web and Public API with the .NET 8 SDK image | Runtime images use ASP.NET Core 8 |
| SDK selection | `global.json` selects `8.0.x` with latest feature-band roll forward | Consistent local/build SDK selection | SDK 8 feature band |

## Runtime Profiles

| Profile | Activation method | Config files | Key overrides |
|---|---|---|---|
| Development | `ASPNETCORE_ENVIRONMENT=Development` in launch profiles | Default plus `appsettings.Development.json` for each service | Local HTTPS base URLs and development logging |
| Docker | `ASPNETCORE_ENVIRONMENT=Docker` in Compose | Default plus `appsettings.Docker.json` | Container SQL host, HTTP base URLs, and container logging |
| Production Web | `ASPNETCORE_ENVIRONMENT=Production` launch profile or hosted environment | Default settings plus environment variables and Key Vault; no `appsettings.Production.json` was found | Production branch loads database connection values from Key Vault |
| Test | Test-host configuration; Public API explicitly loads test configuration | `tests/PublicApiIntegrationTests/appsettings.test.json` | In-memory database |

## Properties Inventory

### Web

| Property | Default or baseline | Profile overrides | Source |
|---|---|---|---|
| `baseUrls.apiBase` | `https://localhost:5099/api/` | Docker uses `http://localhost:5200/api/` | `appsettings*.json` |
| `baseUrls.webBase` | `https://localhost:5001/` | Development uses `https://localhost:44315/`; Docker uses `http://host.docker.internal:5106/` | `appsettings*.json` |
| `ConnectionStrings.CatalogConnection` | LocalDB catalog database; integrated authentication | Docker SQL Server connection; password `[MASKED]`; Production resolves the configured secret name from Key Vault | `appsettings.json`, `appsettings.Docker.json`, `Program.cs` |
| `ConnectionStrings.IdentityConnection` | LocalDB identity database; integrated authentication | Docker SQL Server connection; password `[MASKED]`; Production resolves the configured secret name from Key Vault | `appsettings.json`, `appsettings.Docker.json`, `Program.cs` |
| `CatalogBaseUrl` | Empty string | No override identified | `appsettings.json` |
| `Logging.IncludeScopes` | `false` | — | `appsettings.json` |
| `Logging.LogLevel.Default`, `Microsoft`, `System` | `Warning` | Development and Docker use more verbose levels | `appsettings*.json` |
| `AllowedHosts` | `*` | — | `appsettings.json` |
| `AZURE_KEY_VAULT_ENDPOINT` | No local default | Set by Azure infrastructure | App Service settings and `Program.cs` |
| `AZURE_SQL_CATALOG_CONNECTION_STRING_KEY` | No local default | Set by Azure infrastructure to the catalog secret name | App Service settings and `Program.cs` |
| `AZURE_SQL_IDENTITY_CONNECTION_STRING_KEY` | No local default | Set by Azure infrastructure to the identity secret name | App Service settings and `Program.cs` |

### Public API and Blazor Admin

| Property | Default or baseline | Profile overrides | Source |
|---|---|---|---|
| `baseUrls.apiBase` | `https://localhost:5099/api/` | Docker uses `http://localhost:5200/api/` | Public API and Blazor Admin `appsettings*.json` |
| `baseUrls.webBase` | `https://localhost:5001/` for Public API; `https://localhost:44315/` for Blazor Admin | Docker uses `http://host.docker.internal:5106/` | Public API and Blazor Admin `appsettings*.json` |
| `ConnectionStrings.CatalogConnection` | LocalDB catalog database in Public API baseline | Docker SQL Server connection; password `[MASKED]` | Public API `appsettings.json`, `appsettings.Docker.json` |
| `ConnectionStrings.IdentityConnection` | LocalDB identity database in Public API baseline | Docker SQL Server connection; password `[MASKED]` | Public API `appsettings.json`, `appsettings.Docker.json` |
| `Logging.LogLevel.*` | `Information` for API baseline; `Information` for Admin baseline | Development/Docker overrides vary by service | Service `appsettings*.json` |
| `UseOnlyInMemoryDatabase` | Not enabled by default | `true` in the Public API integration-test settings | `tests/PublicApiIntegrationTests/appsettings.test.json` |

### Container and infrastructure settings

| Property | Default or baseline | Profile overrides | Source |
|---|---|---|---|
| `ASPNETCORE_ENVIRONMENT` | Launch-profile-specific | `Docker` in Compose; `Development` or `Production` in launch profiles | Compose and launch settings |
| `ASPNETCORE_URLS` | Framework default outside Compose | `http://+:8080` for Web and Public API | `docker-compose.override.yml` |
| `sqlserver` environment | SQL Server Edge accepts its EULA | Administrator password is injected in Compose and masked as `[MASKED]` | Compose files |
| `SCM_DO_BUILD_DURING_DEPLOYMENT`, `ENABLE_ORYX_BUILD` | Set from Bicep build parameters | App Service configuration | `infra/core/host/appservice.bicep` |
| `AZURE_ENV_NAME`, `AZURE_LOCATION`, `AZURE_PRINCIPAL_ID` | Required deployment inputs | Supplied to Azure Developer CLI deployment | `infra/main.parameters.json` |
| SQL administrator and application passwords | Secure Bicep parameters | Resolved through the `secretOrRandomPassword` deployment helper; values not included | `infra/main.parameters.json`, `infra/main.bicep` |

## Startup Parameters & Resource Requirements

| Service | JVM or runtime options | Memory/CPU | Instance count |
|---|---|---|---|
| Web App Service | .NET 8 runtime; environment and app settings supplied by App Service | No explicit CPU or memory limit identified; App Service plan SKU is B1 | Bicep leaves worker count at its platform default |
| Public API container | `ASPNETCORE_URLS=http://+:8080` in Compose | No explicit CPU or memory limit identified | No replica count specified |
| SQL Server Edge container | Docker Compose environment settings | No explicit CPU or memory limit identified | One service instance in Compose |
| Blazor Admin | Browser WebAssembly client | Browser-managed resources | Not independently scaled in Compose |

JVM settings do not apply. Docker and infrastructure files do not declare explicit container memory or CPU limits.

## Startup Dependency Chain

1. In Docker Compose, `eshopwebmvc` and `eshoppublicapi` declare `depends_on` for `sqlserver`.
2. The database container has no Compose health check, and the application services do not declare an explicit wait-for-ready mechanism.
3. Web and Public API both run catalog and identity seeding during startup. The catalog seeder retries availability failures up to ten times.
4. Azure deployment provisions the resource group, Key Vault and SQL resources, App Service plan, and Web App with settings supplied from module outputs. No deployment-time readiness probe for the SQL databases was identified.

## Secrets & Sensitive Configuration

| Secret reference | Type | Storage |
|---|---|---|
| Docker SQL Server administrator credential | Database credential | Compose environment; value `[MASKED]` |
| Docker catalog and identity connection credentials | Database credentials | `appsettings.Docker.json`; password `[MASKED]` |
| SQL administrator and application user passwords | Deployment credentials | Secure Bicep parameters and Azure Key Vault; values `[MASKED]` |
| Catalog and identity connection-string secrets | Database connection strings | Azure Key Vault secret names supplied to the Web App; values `[MASKED]` |
| `AuthorizationConstants.DEFAULT_PASSWORD` | Seed-account password constant | Source-controlled code reference; value `[MASKED]` |
| `AuthorizationConstants.JWT_SECRET_KEY` | JWT signing key constant | Source-controlled code reference; value `[MASKED]` |

### Secrets Provisioning Workflow

The Bicep deployment accepts the SQL administrator and application-user passwords as secure parameters, resolved by the Azure Developer CLI secret helper. SQL resources save the credentials and generated connection strings as Key Vault secrets. The Web App is provisioned with a system-assigned managed identity; the Key Vault access policy grants that principal `get` and `list` access to secrets. App Service settings provide the vault endpoint and the names of the catalog and identity connection-string secrets. In production, Web startup uses `ChainedTokenCredential` with Azure Developer CLI and `DefaultAzureCredential` before loading Key Vault configuration. The Public API's production secret provisioning was not independently identified in the Bicep deployment.

## Feature Flags

| Flag or conditional setting | Default | Controlled by |
|---|---|---|
| In-memory database selection | `false` when absent | `UseOnlyInMemoryDatabase` configuration setting |
| Web local versus production database registration | Environment branch | `ASPNETCORE_ENVIRONMENT` (`Development`/`Docker` versus other environments) |
| Optional URL path prefix | Empty | `CatalogBaseUrl` configuration setting |
| Web asset bundling/minification | Not included in Debug | MSBuild `Configuration=Release` condition |
| Dedicated feature-flag framework | None identified | — |

## Framework & Runtime Versions

| Component | Version | Source |
|---|---|---|
| Target framework | .NET 8 (`net8.0`) | `Directory.Packages.props` |
| .NET SDK | 8.0.x, latest feature-band roll forward | `global.json` |
| ASP.NET Core package family | 8.0.2 | `Directory.Packages.props` |
| Entity Framework Core package family | 8.0.2 | `Directory.Packages.props` |
| System extensions package family | 8.0.0 | `Directory.Packages.props` |
| C# language version | `latest` in Web and UnitTests | Project files |
| Docker SDK image | .NET SDK 8.0 | `src/Web/Dockerfile`, `src/PublicApi/Dockerfile` |
| Docker runtime image | ASP.NET Core 8.0 | `src/Web/Dockerfile`, `src/PublicApi/Dockerfile` |
| Azure App Service runtime | .NET 8 | `infra/main.bicep` |
