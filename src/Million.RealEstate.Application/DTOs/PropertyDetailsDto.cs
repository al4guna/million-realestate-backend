using System;
using System.Collections.Generic;

namespace Million.RealEstate.Application.DTOs;

/// <summary>
/// Data transfer object for detailed property information.
/// </summary>
public class PropertyDetailsDto
{
    /// <summary>
    /// Gets or sets the unique identifier of the property.
    /// </summary>
    public Guid IdProperty { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the property owner.
    /// </summary>
    public Guid IdOwner { get; set; }

    /// <summary>
    /// Gets or sets the name of the property owner.
    /// </summary>
    public string OwnerName { get; set; } = string.Empty;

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
    /// Gets or sets the collection of property images.
    /// </summary>
    public List<PropertyImageDto> Images { get; set; } = new();

    /// <summary>
    /// Gets or sets the collection of property traces.
    /// </summary>
    public List<PropertyTraceDto> Traces { get; set; } = new();
}

/// <summary>
/// Data transfer object for property image information.
/// </summary>
public class PropertyImageDto
{
    /// <summary>
    /// Gets or sets the unique identifier of the property image.
    /// </summary>
    public Guid IdPropertyImage { get; set; }

    /// <summary>
    /// Gets or sets the file path or URL of the image.
    /// </summary>
    public string File { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether the image is enabled.
    /// </summary>
    public bool Enabled { get; set; }
}

/// <summary>
/// Data transfer object for property trace information.
/// </summary>
public class PropertyTraceDto
{
    /// <summary>
    /// Gets or sets the unique identifier of the property trace.
    /// </summary>
    public Guid IdPropertyTrace { get; set; }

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
