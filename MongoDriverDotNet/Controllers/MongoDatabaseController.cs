using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace MongoDriverDotNet.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MongoDatabaseController: ControllerBase
{
    private readonly IMongoDatabase _database;

    public MongoDatabaseController(IMongoClient mongoClient, IConfiguration configuration)
    {
        var databaseName = configuration.GetValue<string>("MongoDbSettings:DatabaseName");
        _database = mongoClient.GetDatabase(databaseName);
    }
    
    // Create Collection
    [HttpPost("create-collection/{name}")]
    public async Task<IActionResult> CreateCollection(string name)
    {
        try
        {
            await _database.CreateCollectionAsync(name);
            return Ok($"Collection '{name}' created successfully.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Failed to create collection '{name}. Error: {ex.Message}'");
        }
    }
    
    // Drop Collection 
    [HttpDelete("drop-collection/{name}")]
    public async Task<IActionResult> DropCollection(string name)
    {
        try
        {
            await _database.DropCollectionAsync(name);
            return Ok($"Collection '{name}' dropped successfully.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Failed to drop collection '{name}. Error : {ex.Message}'");
        }
    }

    [HttpGet("list-collections")]
    public async Task<IActionResult> ListCollections()
    {
        try
        {
            var cursor = await _database.ListCollectionNamesAsync();
            var collectionNames = await cursor.ToListAsync();

            return Ok(collectionNames);
        }

        catch (Exception ex)
        {
            return StatusCode(500, $"Failed to retrieve collection names. Error: {ex.Message}");
        }
    }
    
    // Rename Collection
    [HttpPut("rename-collection/{oldName}/{newName}")]
    public async Task<IActionResult> RenameCollection(string oldName, string newName)
    {
        try
        {
            await _database.RenameCollectionAsync(oldName, newName);
            return Ok($"collection '{oldName}' renamed to '{newName} successfully.'");
        }

        catch (Exception ex)
        {
            return StatusCode(500, $"Failed to rename collection '{oldName} to '{newName}. Error: {ex.Message}''");
        }
    }
}