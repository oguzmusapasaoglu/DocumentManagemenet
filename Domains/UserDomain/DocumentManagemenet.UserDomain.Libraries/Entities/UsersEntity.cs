using DocumentManagemenet.Core.Infrastructure.Mongo.Attributes;
using DocumentManagemenet.Core.Infrastructure.Mongo.Configuration;
using DocumentManagemenet.Core.Infrastructure.Mongo.Entities;
using DocumentManagemenet.Core.Security.Other;
using DocumentManagemenet.UserDomain.Libraries.Other;

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DocumentManagemenet.UserDomain.Libraries.Entities;

[MongoConnection(MongoDbKey.Main)]
[Collection("Users")]
public class UsersEntity : ExtendMongoBaseEntity
{
    public string Title { get; set; }  // İş unvanı
    public string NameSurname { get; set; }
    public string GsmNo { get; set; }
    public string EMail { get; set; }
    public string PasswordHash { get; set; }

    [BsonRepresentation(BsonType.String)]
    public UserRoleEnum UserRole { get; set; }

    [BsonRepresentation(BsonType.String)]
    public ApprovalStatusEnum ApprovalStatus { get; set; }
}