using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using MongoDriverDotNet.Models;

namespace MongoDriverDotNet.Controllers;


[ApiController]
[Route("/api/[controller]")]
public class MongoCollectionController : ControllerBase
{
    private readonly IMongoCollection<Employee> _employeeCollection;

    public MongoCollectionController(IMongoClient mongoClient, IConfiguration config)
    {
        var databaseName = config.GetValue<string>("MongoDbSettings:DatabaseName");
        var employeeCollectionName = config.GetValue<string>("MongoDbSettings:Collections:EmployeeCollection");

        var database = mongoClient.GetDatabase(databaseName);
        _employeeCollection = database.GetCollection<Employee>(employeeCollectionName);
    }

    // Inserts single document
    [HttpPost("create")]
    public async Task<IActionResult> Create()
    {
        try
        {
            var employee = new Employee { Name = "John Doe", Age = 30 };
            await _employeeCollection.InsertOneAsync(employee);

            return Ok("document inserted successfully.");
        }

        catch (MongoWriteException ex)
        {
            return BadRequest($"Failed to insert document: {ex.Message}");
        }
    }
    
    // Inserts multiple document
    [HttpPost("insert-many")]
    public async Task<IActionResult> InsertMany()
    {
        var employees = new List<Employee>
        {
            new Employee
            {
                Name = "Arun Kumar",
                Age = 28,
                Designation = "Software Engineer",
                Salary = 55000,
                DateOfBirth = new DateTime(1997, 3, 12),
                Skills = new[] { "C#", ".NET", "MongoDB" }
            },
            new Employee
            {
                Name = "Priya Sharma",
                Age = 32,
                Designation = "Senior Developer",
                Salary = 82000,
                DateOfBirth = new DateTime(1993, 7, 25),
                Skills = new[] { "Java", "Spring Boot", "Microservices" }
            },
            new Employee
            {
                Name = "Vikram Singh",
                Age = 29,
                Designation = "UI/UX Designer",
                Salary = 60000,
                DateOfBirth = new DateTime(1996, 1, 18),
                Skills = new[] { "Figma", "Adobe XD", "CSS" }
            },
            new Employee
            {
                Name = "Deepa R",
                Age = 26,
                Designation = "QA Engineer",
                Salary = 48000,
                DateOfBirth = new DateTime(1999, 10, 5),
                Skills = new[] { "Selenium", "Postman", "JUnit" }
            },
            new Employee
            {
                Name = "Sumanth Raj",
                Age = 35,
                Designation = "Project Manager",
                Salary = 120000,
                DateOfBirth = new DateTime(1990, 5, 9),
                Skills = new[] { "Agile", "Scrum", "Leadership" }
            },
            new Employee
            {
                Name = "Nisha K",
                Age = 27,
                Designation = "Data Analyst",
                Salary = 70000,
                DateOfBirth = new DateTime(1998, 2, 14),
                Skills = new[] { "Python", "SQL", "PowerBI" }
            },
            new Employee
            {
                Name = "Rahul Verma",
                Age = 30,
                Designation = "DevOps Engineer",
                Salary = 90000,
                DateOfBirth = new DateTime(1995, 6, 30),
                Skills = new[] { "Docker", "Kubernetes", "Azure" }
            }
        };


        await _employeeCollection.InsertManyAsync(employees);
        return Ok("Documents inserted successfully.");
    }
    
    // Fetch all documents
    [HttpGet("all")]
    public async Task<IActionResult> GetAll()
    {
        var employees = await _employeeCollection.Find(Builders<Employee>.Filter.Empty).ToListAsync();
        return Ok(employees);

    }
    
    // Fetch single document
    [HttpGet("get-by-id/{id}")]
    public async Task<IActionResult> GetById([FromRoute] string id)
    {
        var employee = await _employeeCollection
            .Find(Builders<Employee>.Filter.Eq(p => p.Id, id))
            .FirstOrDefaultAsync();

        return Ok(employee);
    }
    
    // Update an entire document
    [HttpPut("replace/{id}")]
    public async Task<IActionResult> Replace([FromRoute] string id)
    {
        var filter = Builders<Employee>.Filter.Eq(p => p.Id, id);
        var employee = new Employee { Id = id, Name = "Updated Name", Age = 40 };
        var result = await _employeeCollection.ReplaceOneAsync(filter, employee);

        return Ok(result);
    }
    
    // Delete a document
    [HttpDelete("delete/{id}")]
    public async Task<IActionResult> Delete([FromRoute] string id)
    {
        var filter = Builders<Employee>.Filter.Eq(p => p.Id, id);
        var result = await _employeeCollection.DeleteOneAsync(filter);

        return Ok(result);
    }
    
    // Total document count in a collection
    [HttpGet("count")]
    public async Task<IActionResult> CountDocuments()
    {
        var count = await _employeeCollection.CountDocumentsAsync(Builders<Employee>.Filter.Empty);
        return Ok(count);
    }
    
    // Get estimated count of documents
    [HttpGet("count/estimated")]
    public async Task<IActionResult> EstimatedDocumentCount()
    {
        var count = await _employeeCollection.EstimatedDocumentCountAsync();
        return Ok(count);
    }
    
    // Delete all documents
    [HttpDelete("delete/all")]
    public async Task<IActionResult> DeleteAll()
    {
        var filter = Builders<Employee>.Filter.Empty;
        var result = await _employeeCollection.DeleteManyAsync(filter);
        return Ok(result);
    }
}