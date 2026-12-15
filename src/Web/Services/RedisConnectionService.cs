using System;
using System.Threading;
using System.Threading.Tasks;
using Azure.Identity;
using Microsoft.Azure.StackExchangeRedis;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace Microsoft.eShopWeb.Web.Services;

/// <summary>
/// Manages a singleton connection to Azure Cache for Redis, authenticating with
/// DefaultAzureCredential (Managed Identity) via Microsoft.Azure.StackExchangeRedis, which
/// provides built-in automatic token refresh - no manual token management is required.
/// </summary>
public class RedisConnectionService : IDisposable
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<RedisConnectionService> _logger;
    private ConnectionMultiplexer? _connectionMultiplexer;
    private readonly SemaphoreSlim _connectionSemaphore = new(1, 1);

    public RedisConnectionService(IConfiguration configuration, ILogger<RedisConnectionService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    /// <summary>
    /// True when a Redis host has been configured (via "Redis:HostName"). Environments without a
    /// provisioned Azure Cache for Redis instance (e.g. local Development) leave this unset, and
    /// callers should treat the cache as unavailable rather than fail.
    /// </summary>
    public bool IsConfigured => !string.IsNullOrWhiteSpace(_configuration["Redis:HostName"]);

    /// <summary>
    /// Returns the Redis database to use for cache operations, or null when Redis has not been
    /// configured for this environment.
    /// </summary>
    public async Task<IDatabase?> GetDatabaseAsync()
    {
        if (!IsConfigured)
        {
            return null;
        }

        if (_connectionMultiplexer == null || !_connectionMultiplexer.IsConnected)
        {
            await _connectionSemaphore.WaitAsync();
            try
            {
                if (_connectionMultiplexer == null || !_connectionMultiplexer.IsConnected)
                {
                    await InitializeConnectionAsync();
                }
            }
            finally
            {
                _connectionSemaphore.Release();
            }
        }

        return _connectionMultiplexer?.GetDatabase();
    }

    private async Task InitializeConnectionAsync()
    {
        var hostName = _configuration["Redis:HostName"];

        // Microsoft.Azure.StackExchangeRedis automatically refreshes the Microsoft Entra ID
        // token before it expires - no custom token management logic is required.
        var azureCacheOptions = new AzureCacheOptions
        {
            TokenCredential = new DefaultAzureCredential()
        };

        var configurationOptions = await ConfigurationOptions
            .Parse($"{hostName}:6380")
            .ConfigureForAzureAsync(azureCacheOptions);

        configurationOptions.AbortOnConnectFail = false; // Critical for production resilience

        var oldConnection = _connectionMultiplexer;
        _connectionMultiplexer = await ConnectionMultiplexer.ConnectAsync(configurationOptions);
        oldConnection?.Dispose();

        _logger.LogInformation("Redis connection established successfully to {HostName}.", hostName);
    }

    public void Dispose()
    {
        _connectionMultiplexer?.Dispose();
        _connectionSemaphore?.Dispose();
    }
}
