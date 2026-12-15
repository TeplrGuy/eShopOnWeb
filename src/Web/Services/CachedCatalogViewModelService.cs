using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.eShopWeb.Web.Extensions;
using Microsoft.eShopWeb.Web.ViewModels;
using Microsoft.Extensions.Logging;

namespace Microsoft.eShopWeb.Web.Services;

/// <summary>
/// Caches catalog view-model data in Azure Cache for Redis (via <see cref="RedisConnectionService"/>,
/// authenticated with Managed Identity). Cache keys and the sliding-expiration behavior of the
/// previous in-process (<c>IMemoryCache</c>) implementation are preserved: each read refreshes the
/// entry's time-to-live by <see cref="CacheHelpers.DefaultCacheDuration"/>. If Redis is not
/// configured or temporarily unreachable, requests fall back to the uncached data source so the
/// cache remains a performance optimization rather than a hard dependency.
/// </summary>
public class CachedCatalogViewModelService : ICatalogViewModelService
{
    private readonly RedisConnectionService _redisConnection;
    private readonly CatalogViewModelService _catalogViewModelService;
    private readonly ILogger<CachedCatalogViewModelService> _logger;

    public CachedCatalogViewModelService(RedisConnectionService redisConnection,
        CatalogViewModelService catalogViewModelService,
        ILogger<CachedCatalogViewModelService> logger)
    {
        _redisConnection = redisConnection;
        _catalogViewModelService = catalogViewModelService;
        _logger = logger;
    }

    public async Task<IEnumerable<SelectListItem>> GetBrands()
    {
        return await GetOrCreateAsync(CacheHelpers.GenerateBrandsCacheKey(),
            () => _catalogViewModelService.GetBrands()) ?? new List<SelectListItem>();
    }

    public async Task<CatalogIndexViewModel> GetCatalogItems(int pageIndex, int itemsPage, int? brandId, int? typeId)
    {
        var cacheKey = CacheHelpers.GenerateCatalogItemCacheKey(pageIndex, Constants.ITEMS_PER_PAGE, brandId, typeId);

        return await GetOrCreateAsync(cacheKey,
            () => _catalogViewModelService.GetCatalogItems(pageIndex, itemsPage, brandId, typeId)) ?? new CatalogIndexViewModel();
    }

    public async Task<IEnumerable<SelectListItem>> GetTypes()
    {
        return await GetOrCreateAsync(CacheHelpers.GenerateTypesCacheKey(),
            () => _catalogViewModelService.GetTypes()) ?? new List<SelectListItem>();
    }

    private async Task<T?> GetOrCreateAsync<T>(string cacheKey, Func<Task<T>> factory)
    {
        try
        {
            var database = await _redisConnection.GetDatabaseAsync();
            if (database is not null)
            {
                var cachedValue = await database.StringGetAsync(cacheKey);
                if (!cachedValue.IsNullOrEmpty)
                {
                    // Sliding expiration: reading an entry extends its lifetime, matching the
                    // behavior of the previous MemoryCacheEntryOptions.SlidingExpiration setting.
                    await database.KeyExpireAsync(cacheKey, CacheHelpers.DefaultCacheDuration);
                    return JsonSerializer.Deserialize<T>((string)cachedValue!);
                }

                var value = await factory();
                await database.StringSetAsync(cacheKey, JsonSerializer.Serialize(value), CacheHelpers.DefaultCacheDuration);
                return value;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Azure Cache for Redis unavailable for cache key {CacheKey}; falling back to direct retrieval.", cacheKey);
        }

        return await factory();
    }
}
