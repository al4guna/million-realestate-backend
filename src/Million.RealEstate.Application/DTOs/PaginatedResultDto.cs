using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Million.RealEstate.Application.DTOs;

/// <summary>
/// Generic DTO for paginated responses.
/// </summary>
/// <typeparam name="T">The type of items in the paginated result.</typeparam>
public class PaginatedResultDto<T>
{
    /// <summary>
    /// Gets or sets the list of items for the current page.
    /// </summary>
    [JsonPropertyName("data")]
    public List<T> Data { get; set; } = new List<T>();

    /// <summary>
    /// Gets or sets the current page number (1-based).
    /// </summary>
    [JsonPropertyName("currentPage")]
    public int CurrentPage { get; set; }

    /// <summary>
    /// Gets or sets the total number of pages.
    /// </summary>
    [JsonPropertyName("totalPages")]
    public int TotalPages { get; set; }

    /// <summary>
    /// Gets or sets the page size (number of items per page).
    /// </summary>
    [JsonPropertyName("pageSize")]
    public int PageSize { get; set; }

    /// <summary>
    /// Gets or sets the total number of items across all pages.
    /// </summary>
    [JsonPropertyName("totalItems")]
    public int TotalItems { get; set; }
}