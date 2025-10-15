namespace Million.RealEstate.Application.Configuration;

/// <summary>
/// Configuration settings for pagination.
/// </summary>
public class PaginationSettings
{
    /// <summary>
    /// Gets or sets the default page size for paginated results.
    /// </summary>
    public int DefaultPageSize { get; set; } = 12;

    /// <summary>
    /// Gets or sets the maximum allowed page size.
    /// </summary>
    public int MaxPageSize { get; set; } = 100;
}