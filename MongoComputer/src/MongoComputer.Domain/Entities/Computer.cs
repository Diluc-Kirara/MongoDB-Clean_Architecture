using MongoDB.Bson.Serialization.Attributes;

namespace MongoComputer.Domain.Entities;

public class Computer
{
    [BsonId]
    [BsonElement("_id")]
    public long ComputerId { get; set; }
    public string ComputerModel { get; set; }
    public string ComputerBrand { get; set; }
    public string ComputerProcessor { get; set; }
    public int ComputerRam { get; set; }
}
