using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MongoDriverDotNet.Models;

public class Employee
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = ObjectId.GenerateNewId().ToString();
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Designation { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string[] Skills { get; set; } = Array.Empty< string > ();
}