namespace DocumentManagemenet.Core.Infrastructure.Mongo.Attributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
public sealed class MongoIndexAttribute : Attribute
{
    public bool Unique { get; }
    public bool Ascending { get; }

    public MongoIndexAttribute(
        bool ascending = true,
        bool unique = false)
    {
        Ascending = ascending;
        Unique = unique;
    }
}
