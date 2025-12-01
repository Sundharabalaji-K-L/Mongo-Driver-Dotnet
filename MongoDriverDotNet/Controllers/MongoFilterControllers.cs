using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using MongoDriverDotNet.Models;

namespace MongoDriverDotNet.Controllers;


[ApiController]
[Route("api/[controller]")]
public class MongoFilterControllers: ControllerBase
{
    private readonly IMongoCollection<Employee> _employeeCollection;

    public MongoFilterControllers(IMongoClient mongoClient, IConfiguration config)
    {
        var databaseName = config.GetValue<string>("MongoDbSettings:DatabaseName");
        var employeeCollection = config.GetValue<string>("MongoDbSettings:Collections:EmployeeCollection");

        var database = mongoClient.GetDatabase(databaseName);
        _employeeCollection = database.GetCollection<Employee>(employeeCollection);
    }
    
    // Equality Filter
    [HttpGet("eq")]
    public async Task<IActionResult> Equal(string name)
    {
        var filter = Builders<Employee>.Filter.Eq(emp => emp.Name, name);
        var results = await _employeeCollection.Find(filter).ToListAsync();
        return Ok(results);
    }
    
    // Not Equality Filter 
    [HttpGet("ne")]
    public async Task<IActionResult> NotEqual(string name)
    {
        var filter = Builders<Employee>.Filter.Ne(emp => emp.Name, name);
        var results = await _employeeCollection.Find(filter).ToListAsync();
        return Ok(results);
    }
    
    // Greater than Filter
    [HttpGet("gt")]
    public async Task<IActionResult> GreaterThan(int age)
    {
        var filter = Builders<Employee>.Filter.Gt(emp => emp.Age, age);
        var results = await _employeeCollection.Find(filter).ToListAsync();
        return Ok(results);
    }
    
    // Greater than or equals Filter
    [HttpGet("gte")]
    public async Task<IActionResult> GreaterThanOrEquals(int age)
    {
        var filter = Builders<Employee>.Filter.Gte(emp => emp.Age, age);
        var results = await _employeeCollection.Find(filter).ToListAsync();
        return Ok(results);
    }
    
    // less than filter
    [HttpGet("lt")]
    public async Task<IActionResult> LessThan(int age)
    {
        var filter = Builders<Employee>.Filter.Lt(emp => emp.Age, age);
        var results = await _employeeCollection.Find(filter).ToListAsync();
        return Ok(results);
    }
    
    
    // Less than or Equals Filter
    [HttpGet("lte")]
    public async Task<IActionResult> LessThanOrEquals(int age)
    {
        var filter = Builders<Employee>.Filter.Lte(emp => emp.Age, age);
        var results = await _employeeCollection.Find(filter).ToListAsync();
        return Ok(results);
    }
}