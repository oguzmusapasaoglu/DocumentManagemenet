using Microsoft.Extensions.Logging;

using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

using DocumentManagemenet.Core.Common.Base;
using DocumentManagemenet.Core.Common.Helper;
using DocumentManagemenet.Core.Infrastructure.Mongo.Abstractions;
using DocumentManagemenet.Core.Infrastructure.Mongo.Context;
using DocumentManagemenet.Core.Infrastructure.Mongo.Entities;
using DocumentManagemenet.Core.Logging.Helper;

using System.Linq.Expressions;

namespace DocumentManagemenet.Core.Infrastructure.Mongo.Repositories;

public abstract class MongoRepositoryBase<TEntity> : IMongoRepository<TEntity> where TEntity : MongoBaseEntity
{
    protected readonly IMongoCollection<TEntity> Collection;
    protected readonly ILogger<MongoRepositoryBase<TEntity>> Logger;

    protected MongoRepositoryBase(MongoContext context, ILogger<MongoRepositoryBase<TEntity>> logger)
    {
        Collection = context.GetCollection<TEntity>();
        Logger = logger;
    }

    #region Insert / Update
    public virtual async Task<bool> DataValidationAsync(TEntity entity, string? excludeId = null)
    {
        var results = await GetListByDynamicFilter(entity);
        var first = results.FirstOrDefault();
        if (first == null) return true;

        if (!string.IsNullOrEmpty(excludeId) && first.Id == excludeId)
            return true;

        return false;
    }

    public virtual async Task<ResponseBase<TEntity>> InsertOneAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        try
        {
        await Collection.InsertOneAsync(entity, cancellationToken: cancellationToken);
            Logger.LogInformation("Entity inserted successfully. Type: {EntityType}, Id: {Id}",
                typeof(TEntity).Name, entity.Id);
        return ResponseHelper.SuccessResponse(entity);
    }
        catch (MongoWriteException ex)
        {
            Logger.LogError(ex, "MongoDB write error while inserting entity. Type: {EntityType}",
                typeof(TEntity).Name);
            return ResponseHelper.ErrorResponse<TEntity>("Veri kaydedilirken bir hata oluştu");
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Unexpected error while inserting entity. Type: {EntityType}",
                typeof(TEntity).Name);
            return ResponseHelper.ErrorResponse<TEntity>(ExceptionMessages.UnexpectedSystemError);
        }
    }

    public virtual async Task<IEnumerable<TEntity>> InsertManyAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
    {
        try
        {
        var list = entities.ToList();
        if (!list.Any())
            return list;

        await Collection.InsertManyAsync(list, cancellationToken: cancellationToken);
            Logger.LogInformation("Multiple entities inserted. Type: {EntityType}, Count: {Count}",
                typeof(TEntity).Name, list.Count);
        return list;
    }
        catch (MongoWriteException ex)
        {
            Logger.LogError(ex, "MongoDB write error while inserting multiple entities. Type: {EntityType}",
                typeof(TEntity).Name);
            throw;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Unexpected error while inserting multiple entities. Type: {EntityType}",
                typeof(TEntity).Name);
            throw;
        }
    }

    public virtual async Task<bool> BulkCreateAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
    {
        try
        {
            var models = entities.Select(e => new InsertOneModel<TEntity>(e)).ToList();

        if (!models.Any())
            return true;

        var result = await Collection.BulkWriteAsync(models, cancellationToken: cancellationToken);
            Logger.LogInformation("Bulk insert completed. Type: {EntityType}, Count: {Count}, Success: {IsAcknowledged}",
                typeof(TEntity).Name, models.Count, result.IsAcknowledged);
        return result.IsAcknowledged;
    }
        catch (MongoBulkWriteException<TEntity> ex)
    {
            var result = ex.Result;
            Logger.LogError(ex,
                "MongoDB bulk write error. Type: {EntityType}, InsertedCount: {InsertedCount}, MatchedCount: {MatchedCount}, ModifiedCount: {ModifiedCount}, DeletedCount: {DeletedCount}, ErrorCount: {ErrorCount}",
                typeof(TEntity).Name,
                result?.InsertedCount ?? 0,
                result?.MatchedCount ?? 0,
                result?.ModifiedCount ?? 0,
                result?.DeletedCount ?? 0,
                ex.WriteErrors?.Count ?? 0
            );
            throw;
    }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Unexpected error during bulk create. Type: {EntityType}",
                typeof(TEntity).Name);
            throw;
        }
    }

    public virtual async Task<ResponseBase<TEntity>> UpdateOneAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        try
        {
        var filter = Builders<TEntity>.Filter.Eq(x => x.Id, entity.Id);
            var result = await Collection.ReplaceOneAsync(filter, entity, cancellationToken: cancellationToken);

            if (result.MatchedCount == 0)
            {
                Logger.LogWarning("Entity not found for update. Type: {EntityType}, Id: {Id}",
                    typeof(TEntity).Name, entity.Id);
                return ResponseHelper.ErrorResponse<TEntity>("Kayıt bulunamadı");
            }

            Logger.LogInformation("Entity updated successfully. Type: {EntityType}, Id: {Id}",
                typeof(TEntity).Name, entity.Id);
            return ResponseHelper.SuccessResponse(entity);
        }
        catch (MongoWriteException ex)
        {
            Logger.LogError(ex, "MongoDB write error while updating entity. Type: {EntityType}, Id: {Id}",
                typeof(TEntity).Name, entity.Id);
            return ResponseHelper.ErrorResponse<TEntity>("Veri güncellenirken bir hata oluştu");
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Unexpected error while updating entity. Type: {EntityType}, Id: {Id}",
                typeof(TEntity).Name, entity.Id);
            return ResponseHelper.ErrorResponse<TEntity>(ExceptionMessages.UnexpectedSystemError);
        }
    }

    public virtual async Task<ResponseBase<TEntity>> UpdateOneAsync(FilterDefinition<TEntity> filter, UpdateDefinition<TEntity> update, bool isUpsert = false, CancellationToken cancellationToken = default)
    {
        try
    {
        var result = await Collection.UpdateOneAsync(
            filter,
            update,
            new UpdateOptions { IsUpsert = isUpsert },
            cancellationToken);

            if (result.MatchedCount == 0 && !isUpsert)
            {
                Logger.LogWarning("No document matched for update. Type: {EntityType}",
                    typeof(TEntity).Name);
                return ResponseHelper.ErrorResponse<TEntity>("Güncellenecek kayıt bulunamadı");
            }

            Logger.LogInformation("Entity updated. Type: {EntityType}, ModifiedCount: {ModifiedCount}",
                typeof(TEntity).Name, result.ModifiedCount);
            return ResponseHelper.SuccessResponse<TEntity>();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error while updating entity with filter. Type: {EntityType}",
                typeof(TEntity).Name);
            return ResponseHelper.ErrorResponse<TEntity>(ExceptionMessages.UnexpectedSystemError);
        }
    }

    public virtual async Task<long> UpdateManyAsync(FilterDefinition<TEntity> filter, UpdateDefinition<TEntity> update, bool isUpsert = false, CancellationToken cancellationToken = default)
    {
        try
    {
        var result = await Collection.UpdateManyAsync(
            filter,
            update,
            new UpdateOptions { IsUpsert = isUpsert },
            cancellationToken);

            Logger.LogInformation("Multiple entities updated. Type: {EntityType}, ModifiedCount: {ModifiedCount}",
                typeof(TEntity).Name, result.ModifiedCount);
        return result.ModifiedCount;
    }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error while updating multiple entities. Type: {EntityType}",
                typeof(TEntity).Name);
            throw;
        }
    }
    #endregion 

    #region Get
    public virtual async Task<IEnumerable<TEntity>> GetAll(ActivationStatusEnum? activationStatus = ActivationStatusEnum.Active, CancellationToken cancellationToken = default)
    {
        try
    {
        var filter = activationStatus.HasValue
                ? Builders<TEntity>.Filter.Eq(x => x.ActivationStatus, (int)activationStatus.Value)
            : Builders<TEntity>.Filter.Empty;

            var result = await Collection.Find(filter).ToListAsync(cancellationToken);
            Logger.LogInformation("GetAll completed. Type: {EntityType}, Count: {Count}",
                typeof(TEntity).Name, result.Count);
            return result;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error while getting all entities. Type: {EntityType}",
                typeof(TEntity).Name);
            throw;
        }
    }

    public virtual async Task<IEnumerable<TEntity>> GetAllByFilter(Expression<Func<TEntity, bool>> filter, CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await Collection.Find(filter).ToListAsync(cancellationToken);
            Logger.LogInformation("GetAllByFilter completed. Type: {EntityType}, Count: {Count}",
                typeof(TEntity).Name, result.Count);
            return result;
        }
        catch (Exception ex)
    {
            Logger.LogError(ex, "Error while getting entities by filter. Type: {EntityType}",
                typeof(TEntity).Name);
            throw;
        }
    }

    public virtual async Task<TEntity?> GetSingleById(string id, CancellationToken cancellationToken = default)
    {
        try
    {
            var result = await Collection.Find(x => x.Id == id).FirstOrDefaultAsync(cancellationToken);

            if (result == null)
                Logger.LogWarning("Entity not found. Type: {EntityType}, Id: {Id}",
                    typeof(TEntity).Name, id);

            return result;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error while getting entity by id. Type: {EntityType}, Id: {Id}",
                typeof(TEntity).Name, id);
            throw;
        }
    }

    public virtual async Task<TEntity?> GetSingleByFilter(Expression<Func<TEntity, bool>> filter, CancellationToken cancellationToken = default)
    {
        try
        {
            return await Collection.Find(filter).FirstOrDefaultAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error while getting entity by filter. Type: {EntityType}",
                typeof(TEntity).Name);
            throw;
        }
    }

    public virtual async Task<TEntity?> GetSingleByDynamicFilter(TEntity filter, CancellationToken cancellationToken = default)
    {
        try
    {
            var combinedFilter = BuildDynamicFilter(filter);

            var result = await Collection
                .Find(combinedFilter)
            .FirstOrDefaultAsync(cancellationToken);

            if (result == null)
            {
                Logger.LogInformation(
                    "No entity found with dynamic filter. Type: {EntityType}",
                    typeof(TEntity).Name);
            }

            return result;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex,
                "Error while getting entity by dynamic filter. Type: {EntityType}",
                typeof(TEntity).Name);
            throw;
    }
    }

    public virtual async Task<IEnumerable<TEntity>> GetListByDynamicFilter(TEntity filter, CancellationToken cancellationToken = default)
    {
        try
        {
            var combinedFilter = BuildDynamicFilter(filter);

            var result = await Collection
                .Find(combinedFilter)
                .ToListAsync(cancellationToken);

            Logger.LogInformation(
                "GetListByDynamicFilter completed. Type: {EntityType}, Count: {Count}",
                typeof(TEntity).Name,
                result.Count);

            return result;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex,
                "Error while getting entities by dynamic filter. Type: {EntityType}",
                typeof(TEntity).Name);
            throw;
        }
    }

    /// <summary>
    /// Entity nesnesinden dinamik MongoDB filter oluşturur
    /// </summary>
    protected virtual FilterDefinition<TEntity> BuildDynamicFilter(TEntity filter)
    {
        var filterBuilder = Builders<TEntity>.Filter;
        var filters = new List<FilterDefinition<TEntity>>();
        var properties = typeof(TEntity).GetProperties();

        foreach (var property in properties)
        {
            try
            {
                var value = property.GetValue(filter);

                // Null veya boş değerleri atla
                if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                    continue;

                // CreatedDate ve UpdatedDate gibi otomatik doldurulan alanları atla
                if (IsAutoGeneratedProperty(property.Name))
                    continue;

                var propType = property.PropertyType;
                var underlying = Nullable.GetUnderlyingType(propType) ?? propType;
                var typeCode = Type.GetTypeCode(underlying);

                switch (typeCode)
                {
                    case TypeCode.String:
                        var stringValue = value.ToString();
                        if (!string.IsNullOrWhiteSpace(stringValue))
                        {
                            // Case-insensitive contains araması
                            filters.Add(filterBuilder.Regex(
                                property.Name,
                                new BsonRegularExpression(stringValue, "i")));
                        }
                        break;

                    case TypeCode.DateTime:
                        var dt = (DateTime)value;
                        if (dt > DateTime.MinValue && dt < DateTime.MaxValue)
                        {
                            // Tarih eşitliği için gün bazında karşılaştırma
                            var startOfDay = dt.Date;
                            var endOfDay = dt.Date.AddDays(1).AddTicks(-1);

                            filters.Add(filterBuilder.And(
                                filterBuilder.Gte(property.Name, startOfDay),
                                filterBuilder.Lte(property.Name, endOfDay)
                            ));
                        }
                        break;

                    case TypeCode.Boolean:
                        filters.Add(filterBuilder.Eq(property.Name, (bool)value));
                        break;

                    case TypeCode.Int16:
                    case TypeCode.Int32:
                    case TypeCode.Int64:
                        var longValue = Convert.ToInt64(value);
                        if (longValue != 0) // 0 değerleri atla
                        {
                            filters.Add(filterBuilder.Eq(property.Name, value));
                        }
                        break;

                    case TypeCode.Decimal:
                    case TypeCode.Double:
                    case TypeCode.Single:
                        var doubleValue = Convert.ToDouble(value);
                        if (Math.Abs(doubleValue) > 0.0001) // 0 değerleri atla
                        {
                            filters.Add(filterBuilder.Eq(property.Name, value));
                        }
                        break;

                    case TypeCode.Byte:
                        var byteValue = (byte)value;
                        if (byteValue != 0)
                        {
                            filters.Add(filterBuilder.Eq(property.Name, value));
                        }
                        break;

                    default:
                        // Enum ve diğer tipler için
                        if (underlying.IsEnum)
                        {
                            var enumValue = Convert.ToInt32(value);
                            if (enumValue != 0)
                            {
                                filters.Add(filterBuilder.Eq(property.Name, value));
                            }
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                Logger.LogWarning(ex,
                    "Error processing property for dynamic filter. Type: {EntityType}, Property: {PropertyName}",
                    typeof(TEntity).Name,
                    property.Name);
                // Bir property'de hata olsa bile devam et
                continue;
            }
        }

        // Hiç filter yoksa tüm kayıtları getir
        var combinedFilter = filters.Count > 0
            ? filterBuilder.And(filters)
            : FilterDefinition<TEntity>.Empty;

        Logger.LogDebug(
            "Dynamic filter built. Type: {EntityType}, FilterCount: {FilterCount}",
            typeof(TEntity).Name,
            filters.Count);

        return combinedFilter;
    }

    /// <summary>
    /// Otomatik doldurulan property'leri belirler
    /// </summary>
    protected virtual bool IsAutoGeneratedProperty(string propertyName)
    {
        var autoGenProps = new[]
    {
            "Id",
            "CreatedDate",
            "UpdatedDate",
            "CreatedBy",
            "UpdatedBy"
            };

        return autoGenProps.Contains(propertyName, StringComparer.OrdinalIgnoreCase);
    }
    #endregion
}
