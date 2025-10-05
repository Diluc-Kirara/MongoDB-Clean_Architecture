using MongoDB.Bson.Serialization.Attributes;

namespace MongoCar.Domain.Entities;

public class Car
{
    [BsonId]
    [BsonElement("_id")]
    public long CarId { get; set; }
    public string Model { get; set; }
    public string CarName { get; set; }
    public string CarClass { get; set; }
}
