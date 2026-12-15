using System.Net.Mime;
using Ardalis.ListStartupServices;
using Azure.Identity;
using BlazorAdmin;
using BlazorAdmin.Services;
using Blazored.LocalStorage;
using BlazorShared;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.eShopWeb;
using Microsoft.eShopWeb.ApplicationCore.Interfaces;
using Microsoft.eShopWeb.Infrastructure.Data;
using Microsoft.eShopWeb.Infrastructure.Identity;
using Microsoft.eShopWeb.Web;
using Microsoft.eShopWeb.Web.Configuration;
using Microsoft.eShopWeb.Web.HealthChecks;
using Microsoft.Extensions.Configuration.AzureAppConfiguration;
using Microsoft.Extensions.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.AddConsole();

if (builder.Environment.IsDevelopment() || builder.Environment.EnvironmentName == "Docker"){
    // Configure SQL Server (local)
    Microsoft.eShopWeb.Infrastructure.Dependencies.ConfigureServices(builder.Configuration, builder.Services);
}
else{
    // Non-secret application settings (base URLs, catalog base URL, etc.) are resolved from Azure
    // App Configuration via Managed Identity instead of per-environment appsettings*.json files.
    var appConfigurationEndpointValue = Environment.GetEnvironmentVariable("AZURE_APP_CONFIGURATION_ENDPOINT");
    if (string.IsNullOrEmpty(appConfigurationEndpointValue))
    {
        throw new InvalidOperationException(
            "AZURE_APP_CONFIGURATION_ENDPOINT must be configured in this environment so non-secret " +
            "application settings can be resolved from Azure App Configuration via Managed Identity.");
    }
    var appConfigurationCredential = new ChainedTokenCredential(new AzureDeveloperCliCredential(), new DefaultAzureCredential());
    builder.Configuration.AddAzureAppConfiguration(options =>
    {
        options.Connect(new Uri(appConfigurationEndpointValue), appConfigurationCredential);
    });
    Console.WriteLine($"Loaded configuration from Azure App Configuration endpoint '{appConfigurationEndpointValue}'.");

    // Configure SQL Server (prod)
    var keyVaultEndpointValue = builder.Configuration["AZURE_KEY_VAULT_ENDPOINT"];
    if (string.IsNullOrEmpty(keyVaultEndpointValue))
    {
        throw new InvalidOperationException(
            "AZURE_KEY_VAULT_ENDPOINT must be configured in this environment so the JWT signing " +
            "key can be resolved from Azure Key Vault via Managed Identity.");
    }
    var credential = new ChainedTokenCredential(new AzureDeveloperCliCredential(), new DefaultAzureCredential());
    builder.Configuration.AddAzureKeyVault(new Uri(keyVaultEndpointValue), credential);
    Console.WriteLine($"Loaded configuration from Azure Key Vault endpoint '{keyVaultEndpointValue}'.");

    // Azure SQL Database connections authenticate via the same Managed Identity used everywhere
    // else in Production - no SQL login/password is stored in Key Vault or any other
    // configuration source for these connections (see AzureSqlConnectionStringFactory).
    builder.Configuration["UseAzureSqlManagedIdentity"] = "true";
    Microsoft.eShopWeb.Infrastructure.Dependencies.ConfigureServices(builder.Configuration, builder.Services);
}

builder.Services.AddCookieSettings();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
    });

builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
           .AddDefaultUI()
           .AddEntityFrameworkStores<AppIdentityDbContext>()
                           .AddDefaultTokenProviders();

builder.Services.AddScoped<ITokenClaimsService, IdentityTokenClaimService>();
builder.Configuration.AddEnvironmentVariables();

// Resolve the JWT signing key from configuration instead of a hard-coded constant.
// Docker/Production require it to be supplied via Azure Key Vault (secret "Jwt--SigningKey",
// automatically mapped to configuration key "Jwt:SigningKey") resolved through Managed
// Identity, or via an environment variable for local Docker Compose runs. Local Development
// and the automated test suite fall back to a dedicated non-production key so `dotnet run`/
// tests work without a live Key Vault.
var jwtSigningKeyValue = builder.Configuration[Microsoft.eShopWeb.ApplicationCore.Constants.AuthorizationConstants.JWT_SIGNING_KEY_CONFIG_KEY];
if (string.IsNullOrWhiteSpace(jwtSigningKeyValue) &&
    (builder.Environment.IsDevelopment() || builder.Environment.EnvironmentName == "Testing"))
{
    // Non-production fallback so local `dotnet run` and the automated test suite work without
    // requiring a live Key Vault. Never applied in Docker or Production.
    jwtSigningKeyValue = Microsoft.eShopWeb.ApplicationCore.Constants.AuthorizationConstants.JWT_NONPRODUCTION_FALLBACK_SIGNING_KEY;
    builder.Configuration[Microsoft.eShopWeb.ApplicationCore.Constants.AuthorizationConstants.JWT_SIGNING_KEY_CONFIG_KEY] = jwtSigningKeyValue;
}
if (string.IsNullOrWhiteSpace(jwtSigningKeyValue))
{
    // Never log the secret value itself - only that required configuration is absent.
    throw new InvalidOperationException(
        $"Required configuration '{Microsoft.eShopWeb.ApplicationCore.Constants.AuthorizationConstants.JWT_SIGNING_KEY_CONFIG_KEY}' is missing. " +
        "Configure the Azure Key Vault secret 'Jwt--SigningKey' (resolved via Managed Identity) for " +
        "Production/Docker, or user-secrets/environment variables for local Development.");
}
// Never log the secret value itself - only confirmation that it was resolved and from where.
Console.WriteLine(jwtSigningKeyValue == Microsoft.eShopWeb.ApplicationCore.Constants.AuthorizationConstants.JWT_NONPRODUCTION_FALLBACK_SIGNING_KEY
    ? "JWT signing key resolved from non-production fallback (Development/Testing only)."
    : "JWT signing key resolved from configuration (Azure Key Vault / environment variable).");

builder.Services.AddCoreServices(builder.Configuration);
builder.Services.AddWebServices(builder.Configuration);

// Add memory cache services
builder.Services.AddMemoryCache();
builder.Services.AddRouting(options =>
{
    // Replace the type and the name used to refer to it with your own
    // IOutboundParameterTransformer implementation
    options.ConstraintMap["slugify"] = typeof(SlugifyParameterTransformer);
});

builder.Services.AddMvc(options =>
{
    options.Conventions.Add(new RouteTokenTransformerConvention(
             new SlugifyParameterTransformer()));

});
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizePage("/Basket/Checkout");
});
builder.Services.AddHttpContextAccessor();
builder.Services
    .AddHealthChecks()
    .AddCheck<ApiHealthCheck>("api_health_check", tags: new[] { "apiHealthCheck" })
    .AddCheck<HomePageHealthCheck>("home_page_health_check", tags: new[] { "homePageHealthCheck" });
builder.Services.Configure<ServiceConfig>(config =>
{
    config.Services = new List<ServiceDescriptor>(builder.Services);
    config.Path = "/allservices";
});

// blazor configuration
var configSection = builder.Configuration.GetRequiredSection(BaseUrlConfiguration.CONFIG_NAME);
builder.Services.Configure<BaseUrlConfiguration>(configSection);
var baseUrlConfig = configSection.Get<BaseUrlConfiguration>();

// Blazor Admin Required Services for Prerendering
builder.Services.AddScoped<HttpClient>(s => new HttpClient
{
    BaseAddress = new Uri(baseUrlConfig!.WebBase)
});

// add blazor services
builder.Services.AddBlazoredLocalStorage();
builder.Services.AddServerSideBlazor();
builder.Services.AddScoped<ToastService>();
builder.Services.AddScoped<HttpService>();
builder.Services.AddBlazorServices();

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

var app = builder.Build();

app.Logger.LogInformation("App created...");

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

var catalogBaseUrl = builder.Configuration.GetValue(typeof(string), "CatalogBaseUrl") as string;
if (!string.IsNullOrEmpty(catalogBaseUrl))
{
    app.Use((context, next) =>
    {
        context.Request.PathBase = new PathString(catalogBaseUrl);
        return next();
    });
}

app.UseHealthChecks("/health",
    new HealthCheckOptions
    {
        ResponseWriter = async (context, report) =>
        {
            var result = new
            {
                status = report.Status.ToString(),
                errors = report.Entries.Select(e => new
                {
                    key = e.Key,
                    value = Enum.GetName(typeof(HealthStatus), e.Value.Status)
                })
            }.ToJson();
            context.Response.ContentType = MediaTypeNames.Application.Json;
            await context.Response.WriteAsync(result);
        }
    });
if (app.Environment.IsDevelopment() || app.Environment.EnvironmentName == "Docker")
{
    app.Logger.LogInformation("Adding Development middleware...");
    app.UseDeveloperExceptionPage();
    app.UseShowAllServicesMiddleware();
    app.UseMigrationsEndPoint();
    app.UseWebAssemblyDebugging();
}
else
{
    app.Logger.LogInformation("Adding non-Development middleware...");
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseBlazorFrameworkFiles();
app.UseStaticFiles();
app.UseRouting();

app.UseCookiePolicy();
app.UseAuthentication();
app.UseAuthorization();


app.MapControllerRoute("default", "{controller:slugify=Home}/{action:slugify=Index}/{id?}");
app.MapRazorPages();
app.MapHealthChecks("home_page_health_check", new HealthCheckOptions { Predicate = check => check.Tags.Contains("homePageHealthCheck") });
app.MapHealthChecks("api_health_check", new HealthCheckOptions { Predicate = check => check.Tags.Contains("apiHealthCheck") });
//endpoints.MapBlazorHub("/admin");
app.MapFallbackToFile("index.html");

app.Logger.LogInformation("LAUNCHING");
app.Run();
