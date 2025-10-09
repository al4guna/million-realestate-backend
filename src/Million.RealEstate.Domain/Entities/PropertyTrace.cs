using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Million.RealEstate.Domain.Entities;

/// <summary>
/// Represents a trace or history record for a property.
/// </summary>
public class PropertyTrace
{
    /// <summary>
    /// Gets or sets the unique identifier for the property trace.
    /// </summary>
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid IdPropertyTrace { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the associated property.
    /// </summary>
    [BsonRepresentation(BsonType.String)]
    public Guid IdProperty { get; set; }

    /// <summary>
    /// Gets or sets the date of the sale.
    /// </summary>
    public DateTime DateSale { get; set; }

    /// <summary>
    /// Gets or sets the name or description of the trace.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the value of the transaction.
    /// </summary>
    public decimal Value { get; set; }

    /// <summary>
    /// Gets or sets the tax amount.
    /// </summary>
    public decimal Tax { get; set; }
}
