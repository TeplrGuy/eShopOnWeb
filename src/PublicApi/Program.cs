using System;
using System.Collections.Generic;
using System.Text;
using Azure.Identity;
using BlazorShared;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.eShopWeb;
using Microsoft.eShopWeb.ApplicationCore.Constants;
using Microsoft.eShopWeb.ApplicationCore.Interfaces;
using Microsoft.eShopWeb.ApplicationCore.Services;
using Microsoft.eShopWeb.Infrastructure.Data;
using Microsoft.eShopWeb.Infrastructure.Identity;
using Microsoft.eShopWeb.Infrastructure.Logging;
using Microsoft.eShopWeb.PublicApi;
using Microsoft.eShopWeb.PublicApi.Middleware;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.AzureAppConfiguration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MinimalApi.Endpoint.Configurations.Extensions;
using MinimalApi.Endpoint.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpoints();

// Use to force loading of appsettings.json of test project
builder.Configuration.AddConfigurationFile("appsettings.test.json");
builder.Logging.AddConsole();

if (!builder.Environment.IsDevelopment() && builder.Environment.EnvironmentName != "Testing")
{
    // Non-secret application settings (base URLs, catalog base URL, etc.) are resolved from Azure
    // App Configuration via Managed Identity instead of per-environment appsettings*.json files.
    var appConfigurationEndpointValue = Environment.GetEnvironmentVariable("AZURE_APP_CONFIGURATION_ENDPOINT");
    if (!string.IsNullOrEmpty(appConfigurationEndpointValue))
    {
        var appConfigurationCredential = new ChainedTokenCredential(new AzureDeveloperCliCredential(), new DefaultAzureCredential());
        builder.Configuration.AddAzureAppConfiguration(options =>
        {
            options.Connect(new Uri(appConfigurationEndpointValue), appConfigurationCredential);
        });
        Console.WriteLine($"Loaded configuration from Azure App Configuration endpoint '{appConfigurationEndpointValue}'.");
    }
    else if (builder.Environment.EnvironmentName == "Docker")
    {
        // PublicApi is not provisioned with its own Azure App Configuration store in this
        // solution's infra (only the Web app service is); Docker Compose relies on local
        // appsettings*.json configuration for non-secret settings instead.
        Console.WriteLine(
            "AZURE_APP_CONFIGURATION_ENDPOINT is not set; PublicApi will use local appsettings*.json " +
            "configuration for non-secret settings in Docker.");
    }
    else
    {
        throw new InvalidOperationException(
            "AZURE_APP_CONFIGURATION_ENDPOINT must be configured in this environment so non-secret " +
            "application settings can be resolved from Azure App Configuration via Managed Identity.");
    }
}

if (!builder.Environment.IsDevelopment() && builder.Environment.EnvironmentName != "Docker")
{
    // Azure SQL Database connections authenticate via Managed Identity (Microsoft Entra ID) - no
    // SQL login or password is read from configuration for these connections (see
    // AzureSqlConnectionStringFactory). Does not apply to the "Testing" environment, which short
    // circuits to EF Core InMemory via UseOnlyInMemoryDatabase in appsettings.test.json.
    builder.Configuration["UseAzureSqlManagedIdentity"] = "true";
}
Microsoft.eShopWeb.Infrastructure.Dependencies.ConfigureServices(builder.Configuration, builder.Services);

builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
        .AddEntityFrameworkStores<AppIdentityDbContext>()
        .AddDefaultTokenProviders();

builder.Services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
builder.Services.AddScoped(typeof(IReadRepository<>), typeof(EfRepository<>));
builder.Services.Configure<CatalogSettings>(builder.Configuration);
var catalogSettings = builder.Configuration.Get<CatalogSettings>() ?? new CatalogSettings();
builder.Services.AddSingleton<IUriComposer>(new UriComposer(catalogSettings));
builder.Services.AddScoped(typeof(IAppLogger<>), typeof(LoggerAdapter<>));
builder.Services.AddScoped<ITokenClaimsService, IdentityTokenClaimService>();

var configSection = builder.Configuration.GetRequiredSection(BaseUrlConfiguration.CONFIG_NAME);
builder.Services.Configure<BaseUrlConfiguration>(configSection);
var baseUrlConfig = configSection.Get<BaseUrlConfiguration>();

builder.Services.AddMemoryCache();

// Resolve the JWT signing key from configuration instead of a hard-coded constant.
// Docker/Production require it to be supplied via Azure Key Vault (secret "Jwt--SigningKey",
// automatically mapped to configuration key "Jwt:SigningKey") resolved through Managed
// Identity, or via an environment variable for local Docker Compose runs. Local Development
// and the automated test suite (ASPNETCORE_ENVIRONMENT=Testing) fall back to a dedicated
// non-production key so `dotnet run`/tests work without a live Key Vault.
if (!builder.Environment.IsDevelopment() && builder.Environment.EnvironmentName != "Testing")
{
    var keyVaultEndpoint = builder.Configuration["AZURE_KEY_VAULT_ENDPOINT"];
    if (!string.IsNullOrEmpty(keyVaultEndpoint))
    {
        var credential = new ChainedTokenCredential(new AzureDeveloperCliCredential(), new DefaultAzureCredential());
        builder.Configuration.AddAzureKeyVault(new Uri(keyVaultEndpoint), credential);
        Console.WriteLine($"Loaded configuration from Azure Key Vault endpoint '{keyVaultEndpoint}'.");
    }
    else
    {
        // PublicApi is not provisioned with its own Key Vault/Managed Identity in this solution's
        // infra (only the Web app service is); Docker Compose supplies the signing key directly via
        // the Jwt__SigningKey environment variable instead. Surface that explicitly rather than
        // silently continuing, so a missing secret is obvious at startup.
        Console.WriteLine(
            "AZURE_KEY_VAULT_ENDPOINT is not set; expecting the JWT signing key to be supplied via " +
            "the 'Jwt__SigningKey' environment variable or other configuration provider.");
    }
}

var signingKeyValue = builder.Configuration[AuthorizationConstants.JWT_SIGNING_KEY_CONFIG_KEY];
if (string.IsNullOrWhiteSpace(signingKeyValue) &&
    (builder.Environment.IsDevelopment() || builder.Environment.EnvironmentName == "Testing"))
{
    // Non-production fallback so local `dotnet run` and the automated test suite work without
    // requiring a live Key Vault. Never applied in Docker or Production.
    signingKeyValue = AuthorizationConstants.JWT_NONPRODUCTION_FALLBACK_SIGNING_KEY;
    builder.Configuration[AuthorizationConstants.JWT_SIGNING_KEY_CONFIG_KEY] = signingKeyValue;
}
if (string.IsNullOrWhiteSpace(signingKeyValue))
{
    // Never log the secret value itself - only that required configuration is absent.
    throw new InvalidOperationException(
        $"Required configuration '{AuthorizationConstants.JWT_SIGNING_KEY_CONFIG_KEY}' is missing. " +
        "Configure the Azure Key Vault secret 'Jwt--SigningKey' (resolved via Managed Identity) for " +
        "Production/Docker, or user-secrets/environment variables for local Development.");
}
// Never log the secret value itself - only confirmation that it was resolved and from where.
Console.WriteLine(signingKeyValue == AuthorizationConstants.JWT_NONPRODUCTION_FALLBACK_SIGNING_KEY
    ? "JWT signing key resolved from non-production fallback (Development/Testing only)."
    : "JWT signing key resolved from configuration (Azure Key Vault / environment variable).");
var key = Encoding.ASCII.GetBytes(signingKeyValue);
builder.Services.AddAuthentication(config =>
{
    config.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(config =>
{
    config.RequireHttpsMetadata = false;
    config.SaveToken = true;
    config.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});

const string CORS_POLICY = "CorsPolicy";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: CORS_POLICY,
        corsPolicyBuilder =>
        {
            corsPolicyBuilder.WithOrigins(baseUrlConfig!.WebBase.Replace("host.docker.internal", "localhost").TrimEnd('/'));
            corsPolicyBuilder.AllowAnyMethod();
            corsPolicyBuilder.AllowAnyHeader();
        });
});

builder.Services.AddControllers();
builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);
builder.Configuration.AddEnvironmentVariables();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });
    c.EnableAnnotations();
    c.SchemaFilter<CustomSchemaFilters>();
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = @"JWT Authorization header using the Bearer scheme. \r\n\r\n 
                      Enter 'Bearer' [space] and then your token in the text input below.
                      \r\n\r\nExample: 'Bearer 12345abcdef'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement()
            {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            },
                            Scheme = "oauth2",
                            Name = "Bearer",
                            In = ParameterLocation.Header,

                        },
                        new List<string>()
                    }
            });
});

var app = builder.Build();

app.Logger.LogInformation("PublicApi App created...");

app.Logger.LogInformation("Seeding Database...");

using (var scope = app.Services.CreateScope())
{
    var scopedProvider = scope.ServiceProvider;
    try
    {
        var catalogContext = scopedProvider.GetRequiredService<CatalogContext>();
        await CatalogContextSeed.SeedAsync(catalogContext, app.Logger);

        var userManager = scopedProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scopedProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var identityContext = scopedProvider.GetRequiredService<AppIdentityDbContext>();
        await AppIdentityDbContextSeed.SeedAsync(identityContext, userManager, roleManager);
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "An error occurred seeding the DB.");
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors(CORS_POLICY);

app.UseAuthorization();

// Enable middleware to serve generated Swagger as a JSON endpoint.
app.UseSwagger();

// Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.), 
// specifying the Swagger JSON endpoint.
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
});

app.MapControllers();
app.MapEndpoints();

app.Logger.LogInformation("LAUNCHING PublicApi");
app.Run();

public partial class Program { }
