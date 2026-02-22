using System.Reflection;

namespace DocumentManagemenet.Core.Infrastructure.Mongo.Attributes;

public static class CollectionAttributeHelper
{
    public static string GetCollectionName(Type entityType)
    {
        var attr = entityType.GetCustomAttribute<CollectionAttribute>();
        if (attr == null)
            throw new InvalidOperationException(
                $"{entityType.Name} has no BsonCollection attribute");

        return attr.CollectionName;
    }
}