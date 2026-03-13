using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace YaGU_TodoApi.Models;

public class Todo
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    [BsonIgnoreIfNull]
    public string? Id { get; set; }

    [BsonElement("Title")]
    public string Title { get; set; } = null!;

    public bool IsCompleted { get; set; }

    public string? UserId { get; set; }
}
