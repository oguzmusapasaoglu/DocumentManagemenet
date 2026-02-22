using DocumentManagemenet.Core.Infrastructure.Cache.Abstractions;
using DocumentManagemenet.UserDomain.Application.Cache.Abractions;
using DocumentManagemenet.UserDomain.Libraries.Models;
using DocumentManagemenet.UserDomain.Repositories.Abractions;

using MapsterMapper;

using Microsoft.Extensions.Logging;

namespace DocumentManagemenet.UserDomain.Application.Cache;

public sealed class UsersCache : BaseCacheRepository<UsersModel>, IUsersCache
{
    private readonly IUsersRepository _repository;
    private readonly ILogger<UsersCache> _logger;
    private IMapper _mapper;

    protected override string CacheKey => "users:all";
    protected override TimeSpan? CacheTtl => TimeSpan.FromMinutes(10);

    public UsersCache(IMapper mapper, IRedisCacheAdapter cache, IUsersRepository repository, ILogger<UsersCache> logger)
        : base(cache, logger)
    {
        _mapper = mapper;
        _repository = repository;
        _logger = logger;
    }

    protected override async Task<List<UsersModel>> FillDataAsync()
    {
        try
        {
            var data = await _repository.GetAll();
            return _mapper.Map<List<UsersModel>>(data)
                   ?? new List<UsersModel>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "UsersCache FillDataAsync failed");
            return new List<UsersModel>();
        }
    }

    public async Task AddAsync(UsersModel data)
    {
        if (data == null)
            return;

        try
        {
            var current = (await GetAllAsync()).ToList();

            if (current.Any(x => x.Id == data.Id))
                return;

            current.Add(data);
            await _cache.SetAsync(CacheKey, current, CacheTtl);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "UsersCache AddAsync failed");
        }
    }
}