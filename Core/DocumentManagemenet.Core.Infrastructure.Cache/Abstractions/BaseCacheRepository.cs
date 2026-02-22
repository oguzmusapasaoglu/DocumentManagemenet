using Microsoft.Extensions.Logging;

using DocumentManagemenet.Core.Common.Base;

namespace DocumentManagemenet.Core.Infrastructure.Cache.Abstractions;

public abstract class BaseCacheRepository<TModel>
    where TModel : BaseModel
{
    protected readonly IRedisCacheAdapter _cache;
    private readonly ILogger<BaseCacheRepository<TModel>> _logger;

    protected BaseCacheRepository(
        IRedisCacheAdapter cache,
        ILogger<BaseCacheRepository<TModel>> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    protected abstract string CacheKey { get; }
    protected virtual TimeSpan? CacheTtl => null;

    protected abstract Task<List<TModel>> FillDataAsync();

    public async Task<IEnumerable<TModel>> GetAllAsync()
    {
        return await GetOrFillAsync();
    }

    public async Task<TModel?> GetByIdAsync(string id)
    {
        var data = await GetOrFillAsync();
        return data.FirstOrDefault(x => x.Id == id);
    }

    public async Task<IEnumerable<TModel>> GetByFilterAsync(Func<TModel, bool> predicate)
    {
        var data = await GetOrFillAsync();
        return data.Where(predicate).ToList();
    }

    public async Task<TModel> GetSingleByFilterAsync(Func<TModel, bool> predicate)
    {
        var data = await GetOrFillAsync();
        return data.FirstOrDefault(predicate);
    }

    public async Task RefreshAsync()
    {
        try
        {
            var freshData = await FillDataAsync();
            if (freshData == null || freshData.Count == 0)
                return;

            await _cache.SetAsync(CacheKey, freshData, CacheTtl);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Cache refresh failed for key: {CacheKey}", CacheKey);
        }
    }

    private async Task<IEnumerable<TModel>> GetOrFillAsync()
    {
        try
        {
            var cached = await _cache.GetDataAsync<TModel>(CacheKey);
            if (cached != null && cached.Count > 0)
                return cached;

            var freshData = await FillDataAsync();
            if (freshData == null || freshData.Count == 0)
                return new List<TModel>();

            await _cache.SetAsync(CacheKey, freshData, CacheTtl);
            return freshData;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Cache get/fill failed for key: {CacheKey}", CacheKey);
            return new List<TModel>();
        }
    }
}
