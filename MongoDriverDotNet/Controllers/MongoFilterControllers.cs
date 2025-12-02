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
    
    // In Filter
    [HttpGet("in")]
    public async Task<IActionResult> In([FromQuery] string[] names)
    {
        var filter = Builders<Employee>.Filter.In(emp => emp.Name, names);
        var results = await _employeeCollection.Find(filter).ToListAsync();
        
        return  Ok(results);
    }
    
    // Not In Filter
    [HttpGet("not-in")]
    public async Task<IActionResult> NotIn([FromQuery] string[] names)
    {
        var filter = Builders<Employee>.Filter.Nin(emp => emp.Name, names);
        var results = await _employeeCollection.Find(filter).ToListAsync();

        return Ok(results);
    }
    
    
    // And Filter
    [HttpGet("and")]
    public async Task<IActionResult> And(string name, int age)
    {
        var filter = Builders<Employee>.Filter.And(
            Builders<Employee>.Filter.Eq(emp=> emp.Name, name),
            Builders<Employee>.Filter.Eq(emp=> emp.Age, age));

        var results = await _employeeCollection.Find(filter).ToListAsync();
        return Ok(results);
    }
    
    // OR Filter
    [HttpGet("or")]
    public async Task<IActionResult> OR(string name, int age)
    {
        var filter = Builders<Employee>.Filter.Or(
            Builders<Employee>.Filter.Eq(emp=> emp.Name, name),
            Builders<Employee>.Filter.Eq(emp=> emp.Age, age));
        
        var results = await _employeeCollection.Find(filter).ToListAsync();
        return Ok(results);
    }
    
    // Exists Filter(used to get documents by checking field present in it, can be used with false to get docs not having the field)
    [HttpGet("exists")]
    public async Task<IActionResult> Exists(string fieldName)
    {
        var filter = Builders<Employee>.Filter.Exists(fieldName);
        var results = await _employeeCollection.Find(filter).ToListAsync();
        return Ok(results);
    }
    
    // Exists Filter using False
    [HttpGet("not-exists")]
    public async Task<IActionResult> NotExists(string fieldName)
    {
        var filter = Builders<Employee>.Filter.Exists(fieldName, false);
        var results = await _employeeCollection.Find(filter).ToListAsync();
        return Ok(results);
    }
}