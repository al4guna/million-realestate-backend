using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MongoDB.Driver;
using Million.RealEstate.Application.DTOs;
using Million.RealEstate.Application.Interfaces;
using Million.RealEstate.Domain.Entities;
using Million.RealEstate.Infrastructure.Persistence;

namespace Million.RealEstate.Infrastructure.Repositories;

/// <summary>
/// MongoDB implementation of the property repository.
/// </summary>
public class PropertyRepository : IPropertyRepository
{
    private readonly MongoDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="PropertyRepository"/> class.
    /// </summary>
    /// <param name="context">The MongoDB context.</param>
    public PropertyRepository(MongoDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <inheritdoc/>
    public async Task<List<PropertyListDto>> GetFilteredAsync(string? name, string? address, decimal? minPrice, decimal? maxPrice)
    {
        var filterBuilder = Builders<Property>.Filter;
        var filter = FilterDefinition<Property>.Empty;

        // Apply name filter with case-insensitive regex
        if (!string.IsNullOrWhiteSpace(name))
        {
            filter &= filterBuilder.Regex(p => p.Name, new MongoDB.Bson.BsonRegularExpression(name, "i"));
        }

        // Apply address filter with case-insensitive regex
        if (!string.IsNullOrWhiteSpace(address))
        {
            filter &= filterBuilder.Regex(p => p.Address, new MongoDB.Bson.BsonRegularExpression(address, "i"));
        }

        // Apply minimum price filter
        if (minPrice.HasValue)
        {
            filter &= filterBuilder.Gte(p => p.Price, minPrice.Value);
        }

        // Apply maximum price filter
        if (maxPrice.HasValue)
        {
            filter &= filterBuilder.Lte(p => p.Price, maxPrice.Value);
        }

        var properties = await _context.Properties
            .Find(filter)
            .ToListAsync();

        // Map to PropertyListDto and select first enabled image
        return properties.Select(p => new PropertyListDto
        {
            IdProperty = p.IdProperty,
            IdOwner = p.IdOwner,
            OwnerName = p.OwnerName,
            Name = p.Name,
            Address = p.Address,
            Price = p.Price,
            Image = p.Images?.FirstOrDefault(img => img.Enabled)?.File ?? string.Empty
        }).ToList();
    }

    /// <inheritdoc/>
    public async Task<PropertyDetailsDto?> GetByIdAsync(Guid id)
    {
        var filter = Builders<Property>.Filter.Eq(p => p.IdProperty, id);
        var property = await _context.Properties
            .Find(filter)
            .FirstOrDefaultAsync();

        if (property == null)
        {
            return null;
        }

        // Map to PropertyDetailsDto including embedded collections
        return new PropertyDetailsDto
        {
            IdProperty = property.IdProperty,
            IdOwner = property.IdOwner,
            OwnerName = property.OwnerName,
            Name = property.Name,
            Address = property.Address,
            Price = property.Price,
            CodeInternal = property.CodeInternal,
            Year = property.Year,
            Images = property.Images?.Select(img => new PropertyImageDto
            {
                IdPropertyImage = img.IdPropertyImage,
                File = img.File,
                Enabled = img.Enabled
            }).ToList() ?? new List<PropertyImageDto>(),
            Traces = property.Traces?.Select(trace => new PropertyTraceDto
            {
                IdPropertyTrace = trace.IdPropertyTrace,
                DateSale = trace.DateSale,
                Name = trace.Name,
                Value = trace.Value,
                Tax = trace.Tax
            }).ToList() ?? new List<PropertyTraceDto>()
        };
    }

    /// <inheritdoc/>
    public async Task CreateAsync(Property property)
    {
        if (property == null)
        {
            throw new ArgumentNullException(nameof(property));
        }

        await _context.Properties.InsertOneAsync(property);
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(Property property)
    {
        if (property == null)
        {
            throw new ArgumentNullException(nameof(property));
        }

        var filter = Builders<Property>.Filter.Eq(p => p.IdProperty, property.IdProperty);
        await _context.Properties.ReplaceOneAsync(filter, property);
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(Guid id)
    {
        var filter = Builders<Property>.Filter.Eq(p => p.IdProperty, id);
        await _context.Properties.DeleteOneAsync(filter);
    }

    /// <inheritdoc/>
    public async Task<PaginatedResultDto<PropertyListDto>> GetFilteredPaginatedAsync(
        string? name,
        string? address,
        decimal? minPrice,
        decimal? maxPrice,
        int pageNumber,
        int pageSize)
    {
        var filterBuilder = Builders<Property>.Filter;
        var filter = FilterDefinition<Property>.Empty;

        // Apply name filter with case-insensitive regex
        if (!string.IsNullOrWhiteSpace(name))
        {
            filter &= filterBuilder.Regex(p => p.Name, new MongoDB.Bson.BsonRegularExpression(name, "i"));
        }

        // Apply address filter with case-insensitive regex
        if (!string.IsNullOrWhiteSpace(address))
        {
            filter &= filterBuilder.Regex(p => p.Address, new MongoDB.Bson.BsonRegularExpression(address, "i"));
        }

        // Apply minimum price filter
        if (minPrice.HasValue)
        {
            filter &= filterBuilder.Gte(p => p.Price, minPrice.Value);
        }

        // Apply maximum price filter
        if (maxPrice.HasValue)
        {
            filter &= filterBuilder.Lte(p => p.Price, maxPrice.Value);
        }

        // Get total count for pagination
        var totalItems = await _context.Properties.CountDocumentsAsync(filter);

        // Calculate pagination values
        var skip = (pageNumber - 1) * pageSize;
        var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

        // Get paginated properties
        var properties = await _context.Properties
            .Find(filter)
            .Skip(skip)
            .Limit(pageSize)
            .ToListAsync();

        // Map to PropertyListDto and select first enabled image
        var propertyDtos = properties.Select(p => new PropertyListDto
        {
            IdProperty = p.IdProperty,
            IdOwner = p.IdOwner,
            OwnerName = p.OwnerName,
            Name = p.Name,
            Address = p.Address,
            Price = p.Price,
            Image = p.Images?.FirstOrDefault(img => img.Enabled)?.File ?? string.Empty
        }).ToList();

        return new PaginatedResultDto<PropertyListDto>
        {
            Data = propertyDtos,
            CurrentPage = pageNumber,
            TotalPages = totalPages,
            PageSize = pageSize,
            TotalItems = (int)totalItems
        };
    }
}
