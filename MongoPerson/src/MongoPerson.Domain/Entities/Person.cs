using MongoDB.Bson.Serialization.Attributes;

namespace MongoPerson.Domain.Entities;

public class Person
{
    [BsonId]
    [BsonElement("_id")]
    public long PersonId { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public int Age { get; set; }
    public string Email { get; set; } = null!;
}
