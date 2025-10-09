using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Million.RealEstate.Domain.Entities;

/// <summary>
/// Represents an image associated with a property.
/// </summary>
public class PropertyImage
{
    /// <summary>
    /// Gets or sets the unique identifier for the property image.
    /// </summary>
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid IdPropertyImage { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the associated property.
    /// </summary>
    [BsonRepresentation(BsonType.String)]
    public Guid IdProperty { get; set; }

    /// <summary>
    /// Gets or sets the file path or URL of the image.
    /// </summary>
    public string File { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether the image is enabled.
    /// </summary>
    public bool Enabled { get; set; }
}