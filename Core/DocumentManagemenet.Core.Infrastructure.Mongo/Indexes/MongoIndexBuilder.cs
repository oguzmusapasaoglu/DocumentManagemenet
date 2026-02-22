using DocumentManagemenet.Core.Infrastructure.Mongo.Attributes;
using DocumentManagemenet.Core.Infrastructure.Mongo.Context;
using DocumentManagemenet.Core.Infrastructure.Mongo.Entities;

using MongoDB.Driver;

using System.Reflection;

namespace DocumentManagemenet.Core.Infrastructure.Mongo.Indexes;

public static class MongoIndexBuilder
{
    /// <summary>
    /// Entity type üzerinden, doğru DB'de index oluşturur
    /// </summary>
    public static void EnsureIndexes(
        MongoContext context,
        Type entityType)
    {
        if (!typeof(MongoBaseEntity).IsAssignableFrom(entityType))
            throw new InvalidOperationException($"{entityType.Name} is not a Mongo entity");

        var method = typeof(MongoIndexBuilder)
            .GetMethod(nameof(EnsureIndexesGeneric), BindingFlags.NonPublic | BindingFlags.Static)!
            .MakeGenericMethod(entityType);

        method.Invoke(null, new object[] { context });
    }

    /// <summary>
    /// Collection üzerinden index oluşturur (core logic)
    /// </summary>
    public static void EnsureIndexes<TEntity>(
        IMongoCollection<TEntity> collection)
        where TEntity : MongoBaseEntity
    {
        var indexes = BuildIndexModels<TEntity>();
        if (indexes.Count > 0)
        {
            collection.Indexes.CreateMany(indexes);
        }
    }

    // =========================
    // PRIVATE
    // =========================

    private static void EnsureIndexesGeneric<TEntity>(
        MongoContext context)
        where TEntity : MongoBaseEntity
    {
        var collection = context.GetCollection<TEntity>();
        EnsureIndexes(collection);
    }
    private static List<CreateIndexModel<TEntity>> BuildIndexModels<TEntity>()
    where TEntity : MongoBaseEntity
    {
        var indexes = new List<CreateIndexModel<TEntity>>();

        foreach (var prop in typeof(TEntity).GetProperties())
        {
            var attrs = prop.GetCustomAttributes<MongoIndexAttribute>();

            foreach (var attr in attrs)
            {
                var field = attr.Ascending
                    ? Builders<TEntity>.IndexKeys.Ascending(prop.Name)
                    : Builders<TEntity>.IndexKeys.Descending(prop.Name);

                var options = new CreateIndexOptions
                {
                    Unique = attr.Unique,
                    Name = $"{typeof(TEntity).Name}_{prop.Name}_{(attr.Ascending ? "asc" : "desc")}"
                };

                indexes.Add(new CreateIndexModel<TEntity>(field, options));
            }
        }

        return indexes;
    }
}