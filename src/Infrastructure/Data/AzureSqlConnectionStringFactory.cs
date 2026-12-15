using System;

namespace Microsoft.eShopWeb.Infrastructure.Data;

/// <summary>
/// Builds Azure SQL Database connection strings that authenticate via Microsoft Entra ID
/// (Azure Managed Identity) instead of embedding a SQL login and password.
/// <para>
/// No secret is stored in configuration, environment variables, or Key Vault for these
/// connections: <c>Authentication=Active Directory Default</c> instructs
/// <c>Microsoft.Data.SqlClient</c> to acquire an access token using <c>DefaultAzureCredential</c>
/// (the system/user-assigned Managed Identity when running in Azure, or the signed-in
/// developer/azd identity for local debugging against a live Azure SQL Database).
/// </para>
/// </summary>
public static class AzureSqlConnectionStringFactory
{
    public static string BuildManagedIdentityConnectionString(string? serverFullyQualifiedDomainName, string? databaseName)
    {
        if (string.IsNullOrWhiteSpace(serverFullyQualifiedDomainName))
        {
            throw new InvalidOperationException(
                "Azure SQL server fully qualified domain name is not configured. Set the " +
                "'AZURE_SQL_CATALOG_SERVER_FQDN' / 'AZURE_SQL_IDENTITY_SERVER_FQDN' configuration " +
                "values (provisioned by the infrastructure deployment).");
        }

        if (string.IsNullOrWhiteSpace(databaseName))
        {
            throw new InvalidOperationException(
                "Azure SQL database name is not configured. Set the " +
                "'AZURE_SQL_CATALOG_DATABASE_NAME' / 'AZURE_SQL_IDENTITY_DATABASE_NAME' " +
                "configuration values (provisioned by the infrastructure deployment).");
        }

        return $"Server=tcp:{serverFullyQualifiedDomainName},1433;Database={databaseName};" +
               "Authentication=Active Directory Default;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
    }
}
