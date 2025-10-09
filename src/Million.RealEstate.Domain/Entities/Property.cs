using System;
using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Million.RealEstate.Domain.Entities;

/// <summary>
/// Represents a real estate property.
/// </summary>
public class Property
{
    /// <summary>
    /// Gets or sets the unique identifier for the property.
    /// </summary>
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid IdProperty { get; set; }

    /// <summary>
    /// Gets or sets the name of the property.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the address of the property.
    /// </summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the price of the property.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Gets or sets the internal code of the property.
    /// </summary>
    public string CodeInternal { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the year of the property.
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the property owner.
    /// </summary>
    [BsonRepresentation(BsonType.String)]
    public Guid IdOwner { get; set; }

    /// <summary>
    /// Gets or sets the name of the property owner.
    /// </summary>
    public string OwnerName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the collection of property images.
    /// </summary>
    public List<PropertyImage> Images { get; set; } = new();

    /// <summary>
    /// Gets or sets the collection of property traces.
    /// </summary>
    public List<PropertyTrace> Traces { get; set; } = new();
}