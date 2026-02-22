namespace DocumentManagemenet.Core.Infrastructure.Mongo.Attributes;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public class CollectionAttribute : Attribute
{
    public string CollectionName { get; }
    public CollectionAttribute(string _collectionName) => CollectionName = _collectionName;
}