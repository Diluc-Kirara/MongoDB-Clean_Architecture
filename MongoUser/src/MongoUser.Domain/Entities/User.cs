using MongoDB.Bson.Serialization.Attributes;

namespace MongoUser.Domain.Entities;

public class User
{
    [BsonId]
    [BsonElement("_id")]
    public long UserId { get; set; }
    public string NickName { get; set; } = null!;
    public string Password { get; set; }
    public string Email { get; set; } = null!;
}
