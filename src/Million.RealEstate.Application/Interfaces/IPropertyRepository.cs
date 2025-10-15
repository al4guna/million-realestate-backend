using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Million.RealEstate.Application.DTOs;
using Million.RealEstate.Domain.Entities;

namespace Million.RealEstate.Application.Interfaces;

/// <summary>
/// Repository interface for property data access operations.
/// </summary>
public interface IPropertyRepository
{
    /// <summary>
    /// Gets a filtered list of properties based on optional search criteria.
    /// </summary>
    /// <param name="name">Optional property name filter.</param>
    /// <param name="address">Optional property address filter.</param>
    /// <param name="minPrice">Optional minimum price filter.</param>
    /// <param name="maxPrice">Optional maximum price filter.</param>
    /// <returns>A list of property list DTOs matching the criteria.</returns>
    Task<List<PropertyListDto>> GetFilteredAsync(string? name, string? address, decimal? minPrice, decimal? maxPrice);

    /// <summary>
    /// Gets a paginated and filtered list of properties based on optional search criteria.
    /// </summary>
    /// <param name="name">Optional property name filter.</param>
    /// <param name="address">Optional property address filter.</param>
    /// <param name="minPrice">Optional minimum price filter.</param>
    /// <param name="maxPrice">Optional maximum price filter.</param>
    /// <param name="pageNumber">The page number to retrieve (1-based).</param>
    /// <param name="pageSize">The number of items per page.</param>
    /// <returns>A paginated result containing property list DTOs matching the criteria.</returns>
    Task<PaginatedResultDto<PropertyListDto>> GetFilteredPaginatedAsync(
        string? name,
        string? address,
        decimal? minPrice,
        decimal? maxPrice,
        int pageNumber,
        int pageSize);

    /// <summary>
    /// Gets detailed property information by identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the property.</param>
    /// <returns>The property details DTO, or null if not found.</returns>
    Task<PropertyDetailsDto?> GetByIdAsync(Guid id);

    /// <summary>
    /// Creates a new property.
    /// </summary>
    /// <param name="property">The property entity to create.</param>
    Task CreateAsync(Property property);

    /// <summary>
    /// Updates an existing property.
    /// </summary>
    /// <param name="property">The property entity with updated values.</param>
    Task UpdateAsync(Property property);

    /// <summary>
    /// Deletes a property by identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the property to delete.</param>
    Task DeleteAsync(Guid id);
}
