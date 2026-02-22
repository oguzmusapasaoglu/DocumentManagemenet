using DocumentManagemenet.Core.Infrastructure.Mongo.Entities;
using DocumentManagemenet.Core.Infrastructure.Mongo.Indexes;

using System.Reflection;

namespace DocumentManagemenet.Core.Infrastructure.Mongo.Context;

public static class MongoContextExtensions
{
    public static void EnsureIndexes(
        this MongoContext context,
        Type entityType)
    {
        var method = typeof(MongoContextExtensions)
            .GetMethod(nameof(EnsureIndexesGeneric), BindingFlags.NonPublic | BindingFlags.Static)!
            .MakeGenericMethod(entityType);

        method.Invoke(null, new object[] { context });
    }

    private static void EnsureIndexesGeneric<TEntity>(MongoContext context)
        where TEntity : MongoBaseEntity
    {
        var collection = context.GetCollection<TEntity>();
        MongoIndexBuilder.EnsureIndexes(collection);
    }
}