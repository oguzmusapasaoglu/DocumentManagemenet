using DocumentManagemenet.Core.Common.Base;
using DocumentManagemenet.Core.Common.Helper;
using DocumentManagemenet.Core.Infrastructure.Mongo.Entities;

using MongoDB.Driver;

using System.Linq.Expressions;

namespace DocumentManagemenet.Core.Infrastructure.Mongo.Abstractions;

public interface IMongoRepository<TEntity>
    where TEntity : MongoBaseEntity
{
    Task<bool> DataValidationAsync(TEntity entity, string? excludeId = null);
    Task<ResponseBase<TEntity>> InsertOneAsync(
        TEntity entity,
        CancellationToken cancellationToken = default);

    Task<IEnumerable<TEntity>> InsertManyAsync(
        IEnumerable<TEntity> entities,
        CancellationToken cancellationToken = default);

    Task<bool> BulkCreateAsync(
        IEnumerable<TEntity> entities,
        CancellationToken cancellationToken = default);

    Task<ResponseBase<TEntity>> UpdateOneAsync(
        TEntity entity,
        CancellationToken cancellationToken = default);

    Task<ResponseBase<TEntity>> UpdateOneAsync(
        FilterDefinition<TEntity> filter,
        UpdateDefinition<TEntity> update,
        bool isUpsert = false,
        CancellationToken cancellationToken = default);

    Task<long> UpdateManyAsync(
        FilterDefinition<TEntity> filter,
        UpdateDefinition<TEntity> update,
        bool isUpsert = false,
        CancellationToken cancellationToken = default);

    Task<IEnumerable<TEntity>> GetAll(
        ActivationStatusEnum? activationStatus = ActivationStatusEnum.Active,
        CancellationToken cancellationToken = default);

    Task<IEnumerable<TEntity>> GetAllByFilter(
        Expression<Func<TEntity, bool>> filter,
        CancellationToken cancellationToken = default);
    
    Task<IEnumerable<TEntity>> GetListByDynamicFilter(
        TEntity filter, 
        CancellationToken cancellationToken = default);

    Task<TEntity?> GetSingleById(
        string id,
        CancellationToken cancellationToken = default);

    Task<TEntity?> GetSingleByFilter(
        Expression<Func<TEntity, bool>> filter,
        CancellationToken cancellationToken = default);

    Task<TEntity?> GetSingleByDynamicFilter(
        TEntity filter, 
        CancellationToken cancellationToken = default);
}