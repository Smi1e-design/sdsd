using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Maza.API.Catalog.Contracts;
using Maza.API.Catalog.Services;
using Maza.Infrastructure.Persistence;

namespace Maza.API.Controllers.v1;

[ApiController]
[Route("api/restaurants")]
[Route("api/v1/restaurants")]
[Route("api/v1/venues")]
public sealed class VenuesController(CatalogService catalogService, MazaDbContext dbContext) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(CatalogListResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<CatalogListResponse>> Search(
        [FromQuery] string? query,
        [FromQuery] string? city,
        [FromQuery] string? cuisineCategory,
        [FromQuery] string? venueType,
        [FromQuery] string? district,
        [FromQuery] string? mood,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] decimal? ratingFrom,
        [FromQuery] bool? hasDelivery,
        [FromQuery] bool? hasPickup,
        [FromQuery] bool? openNow,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await catalogService.SearchAsync(
            query,
            city,
            cuisineCategory,
            venueType,
            district,
            mood,
            ratingFrom,
            minPrice,
            maxPrice,
            hasDelivery,
            hasPickup,
            openNow,
            page,
            pageSize,
            cancellationToken));

    [HttpGet("meta")]
    [ProducesResponseType(typeof(CatalogMetaResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<CatalogMetaResponse>> Meta(CancellationToken cancellationToken)
        => Ok(await catalogService.GetMetaAsync(cancellationToken));

    [HttpGet("{slug}")]
    [ProducesResponseType(typeof(CatalogRestaurantDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CatalogRestaurantDetailsDto>> GetBySlug(string slug, CancellationToken cancellationToken)
    {
        var venue = await catalogService.GetBySlugAsync(slug, cancellationToken);
        return venue is null ? NotFound() : Ok(venue);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(CatalogRestaurantDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CatalogRestaurantDetailsDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var venue = await catalogService.GetByIdAsync(id, cancellationToken);
        return venue is null ? NotFound() : Ok(venue);
    }

    [HttpGet("{id:guid}/menu")]
    [ProducesResponseType(typeof(IReadOnlyCollection<CatalogMenuItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyCollection<CatalogMenuItemDto>>> GetMenu(Guid id, CancellationToken cancellationToken)
    {
        var venue = await catalogService.GetByIdAsync(id, cancellationToken);
        return venue is null ? NotFound() : Ok(venue.Menu);
    }

    [HttpGet("{id:guid}/route")]
    [ProducesResponseType(typeof(AdminRestaurantRouteResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AdminRestaurantRouteResponse>> GetRoute(
        Guid id,
        [FromQuery] decimal? originLat,
        [FromQuery] decimal? originLng,
        CancellationToken cancellationToken)
    {
        var venue = await catalogService.GetByIdAsync(id, cancellationToken);
        if (venue is null)
        {
            return NotFound();
        }

        var coordinates = venue.Coordinates;
        var destination = $"{coordinates.Latitude.ToString(System.Globalization.CultureInfo.InvariantCulture)},{coordinates.Longitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}";
        var origin = originLat.HasValue && originLng.HasValue
            ? $"{originLat.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)},{originLng.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)}"
            : null;

        var google = $"https://www.google.com/maps/dir/?api=1&destination={destination}";
        var apple = $"https://maps.apple.com/?daddr={destination}";
        var yandex = $"https://yandex.com/maps/?rtext=~{destination}&rtt=auto";

        if (!string.IsNullOrWhiteSpace(origin))
        {
            google = $"{google}&origin={origin}";
            apple = $"{apple}&saddr={origin}";
            yandex = $"https://yandex.com/maps/?rtext={origin}~{destination}&rtt=auto";
        }

        return Ok(new AdminRestaurantRouteResponse(
            venue.Id,
            venue.Name,
            coordinates,
            google,
            apple,
            yandex));
    }

    [HttpGet("{slug}/reviews")]
    [ProducesResponseType(typeof(CatalogVenueReviewsResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<CatalogVenueReviewsResponse>> GetReviews(string slug, CancellationToken cancellationToken)
    {
        var venue = await dbContext.Venues
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Slug == slug, cancellationToken);

        if (venue is null)
        {
            return Ok(new CatalogVenueReviewsResponse(Array.Empty<CatalogVenueReviewDto>(), 0, 0));
        }

        var reviews = await dbContext.Reviews
            .AsNoTracking()
            .Include(review => review.User)
            .Where(review => review.VenueId == venue.Id)
            .OrderByDescending(review => review.CreatedAtUtc)
            .Take(8)
            .Select(review => new CatalogVenueReviewDto(
                review.Id,
                review.User.DisplayName,
                review.User.AvatarUrl,
                Math.Round((review.FoodRating + review.ServiceRating + review.AtmosphereRating + review.PriceRating + review.CleanlinessRating) / 5m, 1, MidpointRounding.AwayFromZero),
                string.IsNullOrWhiteSpace(review.Text) ? review.Title : review.Text,
                review.CreatedAtUtc))
            .ToArrayAsync(cancellationToken);

        var averageRating = reviews.Length == 0
            ? 0
            : Math.Round(reviews.Average(review => review.Rating), 1, MidpointRounding.AwayFromZero);

        return Ok(new CatalogVenueReviewsResponse(reviews, averageRating, reviews.Length));
    }
}
