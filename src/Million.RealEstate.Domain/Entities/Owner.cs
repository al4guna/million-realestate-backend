using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Million.RealEstate.Domain.Entities;

/// <summary>
/// Represents a property owner.
/// </summary>
public class Owner
{
    /// <summary>
    /// Gets or sets the unique identifier for the owner.
    /// </summary>
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid IdOwner { get; set; }

    /// <summary>
    /// Gets or sets the name of the owner.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the address of the owner.
    /// </summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the photo URL or path of the owner.
    /// </summary>
    public string Photo { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the birthday of the owner.
    /// </summary>
    public DateTime Birthday { get; set; }
}