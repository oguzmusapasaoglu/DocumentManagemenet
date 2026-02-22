using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DocumentManagemenet.Core.Infrastructure.Mongo.Entities;

public class MongoBaseEntity : IEntity<string>
{
    [BsonRepresentation(BsonType.ObjectId)]
    [BsonId]
    [BsonElement(Order = 0)]
    public string Id { get; set; }

    [BsonRepresentation(BsonType.String)]
    public int ActivationStatus { get; set; }
}
public class ExtendMongoBaseEntity : MongoBaseEntity
{
    [BsonRepresentation(BsonType.DateTime)]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime CreatedDate { get; set; }

    [BsonRepresentation(BsonType.DateTime)]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime? UpdateDate { get; set; }
}