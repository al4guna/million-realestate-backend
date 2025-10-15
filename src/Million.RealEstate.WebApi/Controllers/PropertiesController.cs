using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Million.RealEstate.Application.Configuration;
using Million.RealEstate.Application.DTOs;
using Million.RealEstate.Application.Interfaces;
using Million.RealEstate.Domain.Entities;

namespace Million.RealEstate.WebApi.Controllers;

/// <summary>
/// Controller for managing property operations.
/// </summary>
[ApiController]
[Route("api/properties")]
public class PropertiesController : ControllerBase
{
    private readonly IPropertyRepository _propertyRepository;
    private readonly PaginationSettings _paginationSettings;

    /// <summary>
    /// Initializes a new instance of the <see cref="PropertiesController"/> class.
    /// </summary>
    /// <param name="propertyRepository">The property repository.</param>
    /// <param name="paginationSettings">The pagination settings.</param>
    public PropertiesController(
        IPropertyRepository propertyRepository,
        IOptions<PaginationSettings> paginationSettings)
    {
        _propertyRepository = propertyRepository ?? throw new ArgumentNullException(nameof(propertyRepository));
        _paginationSettings = paginationSettings?.Value ?? throw new ArgumentNullException(nameof(paginationSettings));
    }

    /// <summary>
    /// Gets a filtered and paginated list of properties.
    /// </summary>
    /// <param name="name">Optional property name filter.</param>
    /// <param name="address">Optional property address filter.</param>
    /// <param name="minPrice">Optional minimum price filter.</param>
    /// <param name="maxPrice">Optional maximum price filter.</param>
    /// <param name="pageNumber">The page number to retrieve (default: 1).</param>
    /// <returns>A paginated list of properties matching the filter criteria.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResultDto<PropertyListDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PaginatedResultDto<PropertyListDto>>> GetProperties(
        [FromQuery] string? name,
        [FromQuery] string? address,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] int? pageNumber = null)
    {
        // Use configured defaults
        var actualPageNumber = pageNumber ?? 1;
        var actualPageSize = _paginationSettings.DefaultPageSize;

        // Validate page number
        if (actualPageNumber < 1)
        {
            actualPageNumber = 1;
        }

        var paginatedProperties = await _propertyRepository.GetFilteredPaginatedAsync(
            name, address, minPrice, maxPrice, actualPageNumber, actualPageSize);

        return Ok(paginatedProperties);
    }

    /// <summary>
    /// Gets detailed information about a specific property.
    /// </summary>
    /// <param name="id">The unique identifier of the property.</param>
    /// <returns>The property details or 404 if not found.</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(PropertyDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PropertyDetailsDto>> GetPropertyById(Guid id)
    {
        var property = await _propertyRepository.GetByIdAsync(id);

        if (property == null)
        {
            return NotFound(new { message = $"Property with ID {id} not found." });
        }

        return Ok(property);
    }

    /// <summary>
    /// Creates a new property.
    /// </summary>
    /// <param name="propertyDto">The property details to create.</param>
    /// <returns>201 Created with the location of the new property.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(PropertyDetailsDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PropertyDetailsDto>> CreateProperty([FromBody] PropertyDetailsDto propertyDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Map DTO to entity
        var property = new Property
        {
            IdProperty = propertyDto.IdProperty == Guid.Empty ? Guid.NewGuid() : propertyDto.IdProperty,
            IdOwner = propertyDto.IdOwner,
            OwnerName = propertyDto.OwnerName,
            Name = propertyDto.Name,
            Address = propertyDto.Address,
            Price = propertyDto.Price,
            CodeInternal = propertyDto.CodeInternal,
            Year = propertyDto.Year,
            Images = propertyDto.Images?.Select(img => new PropertyImage
            {
                IdPropertyImage = img.IdPropertyImage == Guid.Empty ? Guid.NewGuid() : img.IdPropertyImage,
                IdProperty = propertyDto.IdProperty,
                File = img.File,
                Enabled = img.Enabled
            }).ToList() ?? new List<PropertyImage>(),
            Traces = propertyDto.Traces?.Select(trace => new PropertyTrace
            {
                IdPropertyTrace = trace.IdPropertyTrace == Guid.Empty ? Guid.NewGuid() : trace.IdPropertyTrace,
                IdProperty = propertyDto.IdProperty,
                DateSale = trace.DateSale,
                Name = trace.Name,
                Value = trace.Value,
                Tax = trace.Tax
            }).ToList() ?? new List<PropertyTrace>()
        };

        await _propertyRepository.CreateAsync(property);

        // Return the created resource with its location
        return CreatedAtAction(
            nameof(GetPropertyById),
            new { id = property.IdProperty },
            propertyDto);
    }

    /// <summary>
    /// Updates an existing property.
    /// </summary>
    /// <param name="id">The unique identifier of the property to update.</param>
    /// <param name="propertyDto">The updated property details.</param>
    /// <returns>204 No Content on success.</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateProperty(Guid id, [FromBody] PropertyDetailsDto propertyDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (id != propertyDto.IdProperty)
        {
            return BadRequest(new { message = "ID in URL does not match ID in body." });
        }

        // Check if property exists
        var existingProperty = await _propertyRepository.GetByIdAsync(id);
        if (existingProperty == null)
        {
            return NotFound(new { message = $"Property with ID {id} not found." });
        }

        // Map DTO to entity
        var property = new Property
        {
            IdProperty = propertyDto.IdProperty,
            IdOwner = propertyDto.IdOwner,
            OwnerName = propertyDto.OwnerName,
            Name = propertyDto.Name,
            Address = propertyDto.Address,
            Price = propertyDto.Price,
            CodeInternal = propertyDto.CodeInternal,
            Year = propertyDto.Year,
            Images = propertyDto.Images?.Select(img => new PropertyImage
            {
                IdPropertyImage = img.IdPropertyImage,
                IdProperty = propertyDto.IdProperty,
                File = img.File,
                Enabled = img.Enabled
            }).ToList() ?? new List<PropertyImage>(),
            Traces = propertyDto.Traces?.Select(trace => new PropertyTrace
            {
                IdPropertyTrace = trace.IdPropertyTrace,
                IdProperty = propertyDto.IdProperty,
                DateSale = trace.DateSale,
                Name = trace.Name,
                Value = trace.Value,
                Tax = trace.Tax
            }).ToList() ?? new List<PropertyTrace>()
        };

        await _propertyRepository.UpdateAsync(property);

        return NoContent();
    }

    /// <summary>
    /// Deletes a property.
    /// </summary>
    /// <param name="id">The unique identifier of the property to delete.</param>
    /// <returns>204 No Content on success.</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteProperty(Guid id)
    {
        // Check if property exists
        var existingProperty = await _propertyRepository.GetByIdAsync(id);
        if (existingProperty == null)
        {
            return NotFound(new { message = $"Property with ID {id} not found." });
        }

        await _propertyRepository.DeleteAsync(id);

        return NoContent();
    }
}
