using DocumentManagemenet.Core.Infrastructure.Mongo.Attributes;
using DocumentManagemenet.Core.Infrastructure.Mongo.Configuration;
using DocumentManagemenet.Core.Infrastructure.Mongo.Entities;

using Microsoft.Extensions.Options;

using MongoDB.Driver;

using System.Reflection;

namespace DocumentManagemenet.Core.Infrastructure.Mongo.Context;

public sealed class MongoContext
{
    private readonly Dictionary<MongoDbKey, IMongoDatabase> _databases = new();

    public MongoContext(IOptions<MongoDbConnectionsOptions> options)
    {
        foreach (var (key, cfg) in options.Value.Connections)
        {
            var client = new MongoClient(cfg.ConnectionString);
            _databases[key] = client.GetDatabase(cfg.DatabaseName);
        }
    }

    public IMongoDatabase GetDatabase(MongoDbKey key)
    {
        if (!_databases.TryGetValue(key, out var db))
            throw new InvalidOperationException($"Mongo database '{key}' not configured");

        return db;
    }

    public IMongoCollection<TEntity> GetCollection<TEntity>()
        where TEntity : MongoBaseEntity
    {
        var entityType = typeof(TEntity);

        var connAttr = entityType.GetCustomAttribute<MongoConnectionAttribute>()
            ?? throw new InvalidOperationException(
                $"{entityType.Name} has no MongoConnection attribute");

        var collectionName = CollectionAttributeHelper.GetCollectionName(entityType);
        var db = GetDatabase(connAttr.DbKey);

        return db.GetCollection<TEntity>(collectionName);
    }
}