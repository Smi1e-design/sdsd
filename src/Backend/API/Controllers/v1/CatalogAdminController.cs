using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Maza.API.Catalog.Contracts;
using Maza.API.Catalog.Persistence;
using Maza.API.Catalog.Services;

namespace Maza.API.Controllers.v1;

[ApiController]
[Route("api/v1/admin/catalog")]
public sealed class CatalogAdminController(CatalogService catalogService, CatalogDbContext db) : ControllerBase
{
    [HttpGet("restaurants")]
    [ProducesResponseType(typeof(CatalogListResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<CatalogListResponse>> Restaurants(
        [FromQuery] string? query,
        [FromQuery] string? city,
        [FromQuery] string? cuisineCategory,
        [FromQuery] string? venueType,
        [FromQuery] string? district,
        [FromQuery] string? mood,
        [FromQuery] string? dataStatus,
        [FromQuery] bool? hasDelivery,
        [FromQuery] bool? hasPickup,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var response = await catalogService.SearchAsync(
            query,
            city,
            cuisineCategory,
            venueType,
            district,
            mood,
            null,
            null,
            null,
            hasDelivery,
            hasPickup,
            null,
            page,
            pageSize,
            cancellationToken);

        if (!string.IsNullOrWhiteSpace(dataStatus))
        {
            var filteredItems = response.Items
                .Where(item => string.Equals(item.DataStatus, dataStatus, StringComparison.OrdinalIgnoreCase))
                .ToArray();

            response = response with
            {
                Items = filteredItems,
                Total = filteredItems.Length
            };
        }

        return Ok(response);
    }

    [HttpGet("restaurants/{id:guid}")]
    [ProducesResponseType(typeof(CatalogRestaurantDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CatalogRestaurantDetailsDto>> Restaurant(Guid id, CancellationToken cancellationToken)
    {
        var restaurant = await catalogService.GetByIdAsync(id, cancellationToken);
        return restaurant is null ? NotFound() : Ok(restaurant);
    }

    [HttpPost("restaurants")]
    [ProducesResponseType(typeof(CatalogRestaurantDetailsDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<CatalogRestaurantDetailsDto>> CreateRestaurant(
        [FromBody] CatalogRestaurantUpsertRequest request,
        CancellationToken cancellationToken)
    {
        var restaurant = await catalogService.UpsertRestaurantAsync(null, request, cancellationToken);
        return CreatedAtAction(nameof(Restaurant), new { id = restaurant.Id }, restaurant);
    }

    [HttpPut("restaurants/{id:guid}")]
    [ProducesResponseType(typeof(CatalogRestaurantDetailsDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CatalogRestaurantDetailsDto>> UpdateRestaurant(
        Guid id,
        [FromBody] CatalogRestaurantUpsertRequest request,
        CancellationToken cancellationToken)
        => Ok(await catalogService.UpsertRestaurantAsync(id, request, cancellationToken));

    [HttpDelete("restaurants/{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteRestaurant(Guid id, CancellationToken cancellationToken)
        => await catalogService.DeleteRestaurantAsync(id, cancellationToken) ? NoContent() : NotFound();

    [HttpPost("restaurants/{restaurantId:guid}/menu-items")]
    [ProducesResponseType(typeof(CatalogMenuItemDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CatalogMenuItemDto>> CreateMenuItem(
        Guid restaurantId,
        [FromBody] CatalogMenuItemUpsertRequest request,
        CancellationToken cancellationToken)
    {
        var item = await catalogService.UpsertMenuItemAsync(restaurantId, null, request, cancellationToken);
        return item is null ? NotFound() : CreatedAtAction(nameof(Restaurant), new { id = restaurantId }, item);
    }

    [HttpPut("menu-items/{id:guid}")]
    [ProducesResponseType(typeof(CatalogMenuItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CatalogMenuItemDto>> UpdateMenuItem(
        Guid id,
        [FromBody] CatalogMenuItemUpsertRequest request,
        CancellationToken cancellationToken)
    {
        var existing = await db.MenuItems.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (existing is null)
        {
            return NotFound();
        }

        var item = await catalogService.UpsertMenuItemAsync(existing.RestaurantId, id, request, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpDelete("menu-items/{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteMenuItem(Guid id, CancellationToken cancellationToken)
        => await catalogService.DeleteMenuItemAsync(id, cancellationToken) ? NoContent() : NotFound();
}
