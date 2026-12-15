namespace Microsoft.eShopWeb.ApplicationCore.Constants;

public class AuthorizationConstants
{
    // Seed-only password for the sample demo/admin identity accounts created by
    // AppIdentityDbContextSeed. This is sample seed data (documented in the
    // frozen test baseline), not a credential that protects any real resource.
    public const string DEFAULT_PASSWORD = "Pass@word1";

    /// <summary>
    /// Configuration key (in the "Jwt" section) that holds the symmetric key used to
    /// sign and validate JWT access tokens. The value itself must never be hard-coded:
    /// - Docker/Production: supplied via Azure Key Vault secret "Jwt--SigningKey"
    ///   (resolved through the Key Vault configuration provider using Managed Identity /
    ///   DefaultAzureCredential), or via an environment variable for local Docker Compose runs.
    /// - Local Development and the automated test suite: the composition root falls back to
    ///   <see cref="JWT_NONPRODUCTION_FALLBACK_SIGNING_KEY"/> below only when no explicit
    ///   configuration/user-secret value is present, so `dotnet run`/tests work without a live
    ///   Key Vault.
    /// </summary>
    public const string JWT_SIGNING_KEY_CONFIG_KEY = "Jwt:SigningKey";

    /// <summary>
    /// Non-production symmetric key used only as a fallback for local Development
    /// (`ASPNETCORE_ENVIRONMENT=Development`) and the automated test suite
    /// (`ASPNETCORE_ENVIRONMENT=Testing`) when no explicit "Jwt:SigningKey" configuration is
    /// present. It is never used in Docker or Production - those environments require a real
    /// value sourced from Azure Key Vault, and startup fails fast if it is missing.
    /// </summary>
    public const string JWT_NONPRODUCTION_FALLBACK_SIGNING_KEY = "NonProduction-Fallback-Jwt-Signing-Key-Never-Used-In-Docker-Or-Production";
}
