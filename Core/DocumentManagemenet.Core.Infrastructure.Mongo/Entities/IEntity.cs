namespace DocumentManagemenet.Core.Infrastructure.Mongo.Entities;
public interface IEntity<out TKey> where TKey : IEquatable<TKey>
{
    public TKey Id { get; }
}