using Microsoft.EntityFrameworkCore;
using Microsoft.eShopWeb.Infrastructure.Data;
using Microsoft.eShopWeb.Infrastructure.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Microsoft.eShopWeb.Infrastructure;

public static class Dependencies
{
    public static void ConfigureServices(IConfiguration configuration, IServiceCollection services)
    {
        bool useOnlyInMemoryDatabase = false;
        if (configuration["UseOnlyInMemoryDatabase"] != null)
        {
            useOnlyInMemoryDatabase = bool.Parse(configuration["UseOnlyInMemoryDatabase"]!);
        }

        if (useOnlyInMemoryDatabase)
        {
            services.AddDbContext<CatalogContext>(c =>
               c.UseInMemoryDatabase("Catalog"));
         
            services.AddDbContext<AppIdentityDbContext>(options =>
                options.UseInMemoryDatabase("Identity"));
            return;
        }

        bool useAzureSqlManagedIdentity = bool.TryParse(configuration["UseAzureSqlManagedIdentity"], out var parsedUseManagedIdentity)
            && parsedUseManagedIdentity;

        if (useAzureSqlManagedIdentity)
        {
            // Azure SQL Database, authenticated via Microsoft Entra ID / Managed Identity. No SQL
            // login or password is read from configuration, environment variables, or Key Vault
            // for these connections - see AzureSqlConnectionStringFactory.
            var catalogConnectionString = AzureSqlConnectionStringFactory.BuildManagedIdentityConnectionString(
                configuration["AZURE_SQL_CATALOG_SERVER_FQDN"],
                configuration["AZURE_SQL_CATALOG_DATABASE_NAME"]);
            services.AddDbContext<CatalogContext>(c =>
                c.UseSqlServer(catalogConnectionString, sqlOptions => sqlOptions.EnableRetryOnFailure()));

            var identityConnectionString = AzureSqlConnectionStringFactory.BuildManagedIdentityConnectionString(
                configuration["AZURE_SQL_IDENTITY_SERVER_FQDN"],
                configuration["AZURE_SQL_IDENTITY_DATABASE_NAME"]);
            services.AddDbContext<AppIdentityDbContext>(options =>
                options.UseSqlServer(identityConnectionString, sqlOptions => sqlOptions.EnableRetryOnFailure()));
        }
        else
        {
            // Local development / Docker Compose only: a local SQL Server instance (LocalDB or the
            // Docker Compose "sqlserver" container), never used against Azure SQL Database.
            // Requires LocalDB which can be installed with SQL Server Express 2016
            // https://www.microsoft.com/en-us/download/details.aspx?id=54284
            services.AddDbContext<CatalogContext>(c =>
                c.UseSqlServer(configuration.GetConnectionString("CatalogConnection")));

            // Add Identity DbContext
            services.AddDbContext<AppIdentityDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("IdentityConnection")));
        }
    }
}
