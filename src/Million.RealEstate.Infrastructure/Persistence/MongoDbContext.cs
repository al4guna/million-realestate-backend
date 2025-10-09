using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using Million.RealEstate.Domain.Entities;

namespace Million.RealEstate.Infrastructure.Persistence;

/// <summary>
/// MongoDB database context for managing collections and database operations.
/// </summary>
public class MongoDbContext
{
    private readonly IMongoDatabase _database;

    /// <summary>
    /// Initializes a new instance of the <see cref="MongoDbContext"/> class.
    /// </summary>
    /// <param name="configuration">The application configuration.</param>
    public MongoDbContext(IConfiguration configuration)
    {
        var connectionString = configuration["MongoDb:ConnectionString"]
            ?? throw new ArgumentNullException(nameof(configuration), "MongoDb:ConnectionString is not configured.");
        var databaseName = configuration["MongoDb:Database"]
            ?? throw new ArgumentNullException(nameof(configuration), "MongoDb:Database is not configured.");

        var client = new MongoClient(connectionString);
        _database = client.GetDatabase(databaseName);
    }
    
    // 🔹 Propiedad para obtener el nombre de la base
    public string DatabaseName => _database.DatabaseNamespace.DatabaseName;

    // (opcional) acceso directo a la base si necesitas operaciones personalizadas
    public IMongoDatabase Database => _database;

    /// <summary>
    /// Gets the Properties collection.
    /// </summary>
    public IMongoCollection<Property> Properties => _database.GetCollection<Property>("Properties");

    /// <summary>
    /// Gets the Owners collection.
    /// </summary>
    public IMongoCollection<Owner> Owners => _database.GetCollection<Owner>("Owners");

    /// <summary>
    /// Initializes database indexes for optimized query performance.
    /// </summary>
    public async Task InitializeIndexesAsync()
    {
        // Create text index on Name for text search
        var nameIndexModel = new CreateIndexModel<Property>(
            Builders<Property>.IndexKeys.Text(p => p.Name),
            new CreateIndexOptions { Name = "Name_text" }
        );

        // Create ascending index on Address
        var addressIndexModel = new CreateIndexModel<Property>(
            Builders<Property>.IndexKeys.Ascending(p => p.Address),
            new CreateIndexOptions { Name = "Address_1" }
        );

        // Create ascending index on Price
        var priceIndexModel = new CreateIndexModel<Property>(
            Builders<Property>.IndexKeys.Ascending(p => p.Price),
            new CreateIndexOptions { Name = "Price_1" }
        );

        await Properties.Indexes.CreateManyAsync(new[]
        {
            nameIndexModel,
            addressIndexModel,
            priceIndexModel
        });
    }
}
