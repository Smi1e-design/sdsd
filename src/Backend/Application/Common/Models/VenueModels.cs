namespace Maza.Application.Common.Models;

public sealed record VenueSearchFilter(
    string? Query,
    decimal? PriceFrom,
    decimal? PriceTo,
    decimal? RatingFrom,
    double? Latitude,
    double? Longitude,
    double? DistanceKm,
    Guid? DistrictId,
    IReadOnlyCollection<Guid>? CuisineIds,
    IReadOnlyCollection<Guid>? CategoryIds,
    IReadOnlyCollection<Guid>? FeatureIds,
    IReadOnlyCollection<Guid>? DishIds,
    bool? HalalOnly,
    bool? OpenNow,
    bool? PaymentOnline,
    bool? SupportsRamadanMode,
    string SortBy,
    int Page,
    int PageSize);

public sealed record VenueListItemDto(
    Guid Id,
    string Slug,
    string Name,
    string Category,
    string District,
    decimal AverageRating,
    decimal PriceFrom,
    decimal PriceTo,
    bool HalalCertified,
    bool HasPrayerRoom,
    double? DistanceKm,
    string CoverImageUrl);

public sealed record VenueDetailsDto(
    Guid Id,
    string Slug,
    string Name,
    string Description,
    string Address,
    decimal AverageRating,
    decimal HonestyScore,
    int ReviewCount,
    bool HalalCertified,
    bool HasPrayerRoom,
    bool SupportsRamadanMode,
    IReadOnlyCollection<string> Features,
    IReadOnlyCollection<string> Gallery,
    IReadOnlyCollection<MenuCategoryDto> Menu);

public sealed record MenuCategoryDto(
    string Name,
    IReadOnlyCollection<MenuItemDto> Items);

public sealed record MenuItemDto(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    string Currency,
    string? PhotoUrl);

