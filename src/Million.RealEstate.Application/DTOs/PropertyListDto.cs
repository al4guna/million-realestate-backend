using System;

namespace Million.RealEstate.Application.DTOs;

/// <summary>
/// Data transfer object for property list representation.
/// </summary>
public class PropertyListDto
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
    /// Gets or sets the image filename or URL.
    /// </summary>
    public string Image { get; set; } = string.Empty;
}
