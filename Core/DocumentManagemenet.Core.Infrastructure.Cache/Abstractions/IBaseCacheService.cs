using DocumentManagemenet.Core.Common.Base;

namespace DocumentManagemenet.Core.Infrastructure.Cache.Abstractions;

public interface IBaseCacheService<TModel> where TModel : BaseModel
{
    Task<IEnumerable<TModel>> GetAllAsync();
    Task<TModel?> GetByIdAsync(string id);
    Task<IEnumerable<TModel>> GetByFilterAsync(Func<TModel, bool> predicate);
    Task<TModel> GetSingleByFilterAsync(Func<TModel, bool> predicate);
    Task RefreshAsync();
    Task AddAsync(TModel data);
}