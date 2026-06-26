namespace Maza.API.Catalog.Contracts;

public sealed record CatalogCoordinatesDto(decimal Latitude, decimal Longitude);

public sealed record CatalogMenuItemDto(
    Guid Id,
    Guid RestaurantId,
    string MenuCategory,
    string Name,
    string? Description,
    string? PortionSize,
    decimal? Price,
    string Currency,
    string? ImageUrl,
    string AvailabilityStatus,
    string? SourceUrl,
    decimal ConfidenceScore,
    DateTimeOffset LastCheckedAt);

public sealed record CatalogRestaurantSummaryDto(
    Guid Id,
    string Name,
    string Slug,
    string VenueType,
    string CuisineCategory,
    string City,
    string Address,
    string? District,
    string? Phone,
    decimal Rating,
    int ReviewsCount,
    string? OpeningHours,
    bool HasDelivery,
    bool HasPickup,
    string? ImageUrl,
    CatalogCoordinatesDto Coordinates,
    decimal? PriceFrom,
    decimal? PriceTo,
    string DataStatus,
    string SourceQuality,
    bool ReviewNeeded,
    IReadOnlyCollection<string> MoodTags,
    IReadOnlyCollection<string> MenuCategoryHints,
    IReadOnlyCollection<string> SourceUrls,
    DateTimeOffset LastCheckedAt,
    bool OpenNow);

public sealed record CatalogRestaurantDetailsDto(
    Guid Id,
    string Name,
    string Slug,
    string VenueType,
    string CuisineCategory,
    string City,
    string Address,
    string? District,
    string? Phone,
    string? WhatsApp,
    string? Telegram,
    string? InstagramUrl,
    string? WebsiteUrl,
    string? GoogleMapsUrl,
    decimal Rating,
    int ReviewsCount,
    string? OpeningHours,
    bool HasDelivery,
    bool HasPickup,
    string? ImageUrl,
    CatalogCoordinatesDto Coordinates,
    string DataStatus,
    string SourceQuality,
    bool ReviewNeeded,
    IReadOnlyCollection<string> MoodTags,
    IReadOnlyCollection<string> MenuCategoryHints,
    IReadOnlyCollection<string> SourceUrls,
    DateTimeOffset LastCheckedAt,
    IReadOnlyCollection<CatalogMenuItemDto> Menu);

public sealed record CatalogListResponse(
    IReadOnlyCollection<CatalogRestaurantSummaryDto> Items,
    int Total,
    int Page,
    int PageSize,
    string Source);

public sealed record CatalogMetaResponse(
    IReadOnlyCollection<string> Categories,
    IReadOnlyCollection<string> Cities,
    IReadOnlyCollection<string> DataStatuses,
    IReadOnlyCollection<string> VenueTypes,
    IReadOnlyCollection<string> SourceQualities);

public sealed record CatalogRestaurantUpsertRequest(
    string Name,
    string? Slug,
    string VenueType,
    string CuisineCategory,
    string City,
    string Address,
    string? District,
    string? Phone,
    string? WhatsApp,
    string? Telegram,
    string? InstagramUrl,
    string? WebsiteUrl,
    string? GoogleMapsUrl,
    decimal Rating,
    int ReviewsCount,
    string? OpeningHours,
    bool HasDelivery,
    bool HasPickup,
    string? ImageUrl,
    decimal Latitude,
    decimal Longitude,
    IReadOnlyCollection<string>? SourceUrls,
    string? DataStatus,
    string? SourceQuality,
    bool? ReviewNeeded,
    IReadOnlyCollection<string>? MoodTags,
    IReadOnlyCollection<string>? MenuCategoryHints,
    DateTimeOffset? LastCheckedAt);

public sealed record CatalogMenuItemUpsertRequest(
    string MenuCategory,
    string Name,
    string? Description,
    string? PortionSize,
    decimal? Price,
    string? Currency,
    string? ImageUrl,
    string? AvailabilityStatus,
    string? SourceUrl,
    decimal? ConfidenceScore,
    DateTimeOffset? LastCheckedAt);

public sealed record AssistantSuggestRequest(string Query, decimal? Budget);

public sealed record AssistantRecommendationResponse(
    Guid RestaurantId,
    string Slug,
    string Name,
    string CuisineCategory,
    string City,
    string Address,
    string Reason,
    decimal Score,
    string PriceHint,
    string? BestMenuItem);

public sealed record AssistantSuggestResponse(
    string Source,
    string Summary,
    IReadOnlyCollection<string> ExtractedFilters,
    string? Notice,
    IReadOnlyCollection<AssistantRecommendationResponse> Recommendations);

public sealed record ImportRestaurantsJsonRequest(string Json, bool OverwriteExisting);

public sealed record ImportResultResponse(
    int ImportedRestaurants,
    int ImportedMenuItems,
    int UpdatedRestaurants,
    int FlaggedForReview,
    string Message);

public sealed record ParseMenuDocumentRequest(
    string Content,
    string? ContentType,
    string? SourceUrl,
    Guid? RestaurantId,
    bool Persist);

public sealed record ParseMenuDocumentResponse(
    string Parser,
    string Status,
    string Message,
    IReadOnlyCollection<CatalogMenuItemDto> Items);

public sealed record CatalogDashboardResponse(
    int TotalRestaurants,
    int TotalMenuItems,
    int CitiesCovered,
    int TargetCities,
    int CategoriesCovered,
    int TargetCategories,
    int VenueTypesCovered,
    int TargetVenueTypes,
    int PendingReviews,
    int VerifiedRestaurants,
    int RestaurantsWithSourceUrls,
    int RestaurantsWith100MenuItems,
    decimal CoveragePercent,
    decimal MenuCompletionPercent,
    decimal SourceBackedPercent,
    int DraftRestaurants,
    int AverageMenuItemsPerRestaurant,
    CatalogOperationSnapshot? LastImport,
    CatalogOperationSnapshot? LastExport);

public sealed record AdminDashboardImportSnapshot(
    Guid Id,
    string Status,
    string Message,
    DateTimeOffset CreatedAt,
    int RestaurantsAffected,
    int MenuItemsAffected);

public sealed record AdminDashboardSystemStatus(
    bool ApiHealthy,
    bool DatabaseHealthy,
    string Service,
    string DataStore,
    DateTimeOffset GeneratedAt);

public sealed record AdminDashboardResponse(
    int TotalRestaurants,
    int TotalMenus,
    decimal CoverageRate,
    int ReviewBacklog,
    IReadOnlyCollection<string> Cities,
    IReadOnlyCollection<AdminDashboardImportSnapshot> RecentImports,
    IReadOnlyDictionary<string, int> MenuCompleteness,
    AdminDashboardSystemStatus SystemStatus,
    int TotalMenuItems,
    int RestaurantsWithoutMenu,
    int PendingReviews,
    int ActiveImports,
    int CompletedImports,
    int FailedImports,
    decimal SourceBackedRate,
    int CitiesCovered,
    int TargetCities,
    int CategoriesCovered,
    int TargetCategories,
    int VenueTypesCovered,
    int TargetVenueTypes,
    int VerifiedRestaurants,
    int RestaurantsWithSourceUrls,
    int RestaurantsWith100MenuItems,
    decimal CoveragePercent,
    decimal MenuCompletionPercent,
    decimal SourceBackedPercent,
    int DraftRestaurants,
    int AverageMenuItemsPerRestaurant,
    CatalogOperationSnapshot? LastImport,
    CatalogOperationSnapshot? LastExport);

public sealed record AdminRestaurantMenuResponse(
    Guid RestaurantId,
    string RestaurantName,
    IReadOnlyCollection<CatalogMenuItemDto> Items);

public sealed record AdminRestaurantRouteResponse(
    Guid RestaurantId,
    string RestaurantName,
    CatalogCoordinatesDto Coordinates,
    string GoogleMapsUrl,
    string AppleMapsUrl,
    string YandexMapsUrl);

public sealed record CatalogVenueReviewDto(
    Guid Id,
    string Name,
    string? AvatarUrl,
    decimal Rating,
    string Comment,
    DateTimeOffset CreatedAt);

public sealed record CatalogVenueReviewsResponse(
    IReadOnlyCollection<CatalogVenueReviewDto> Items,
    decimal AverageRating,
    int Total);

public sealed record CatalogReviewQueueItem(
    Guid RestaurantId,
    string RestaurantName,
    string VenueType,
    string City,
    string CuisineCategory,
    string DataStatus,
    string SourceQuality,
    bool ReviewNeeded,
    int MenuItemsCount,
    int MissingPricesCount,
    int MissingSourcesCount,
    int LowConfidenceCount,
    bool HasRestaurantSourceUrls,
    DateTimeOffset LastCheckedAt,
    IReadOnlyCollection<string> Issues);

public sealed record CatalogReviewQueueResponse(
    IReadOnlyCollection<CatalogReviewQueueItem> Items,
    int Total);

public sealed record CatalogOperationSnapshot(
    Guid Id,
    string OperationType,
    string Status,
    string Message,
    int RestaurantsAffected,
    int MenuItemsAffected,
    DateTimeOffset CreatedAt);

public sealed record GenerateDraftMenuRequest(
    int TargetItemCount,
    bool OverwriteExistingDraftItems);

public sealed record GenerateDraftMenuResponse(
    Guid RestaurantId,
    string RestaurantName,
    int ExistingItemsBefore,
    int ExistingItemsAfter,
    int DraftItemsAdded,
    string Status,
    string Message);

public sealed class CatalogSeedDocument
{
    public List<string> Categories { get; set; } = [];
    public List<string> Cities { get; set; } = [];
    public List<string> VenueTypes { get; set; } = [];
    public List<CatalogRestaurantSeedRecord> Restaurants { get; set; } = [];
}

public sealed class CatalogRestaurantSeedRecord
{
    public Guid? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string VenueType { get; set; } = "restaurant";
    public string CuisineCategory { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? District { get; set; }
    public string? Phone { get; set; }
    public string? WhatsApp { get; set; }
    public string? Telegram { get; set; }
    public string? InstagramUrl { get; set; }
    public string? WebsiteUrl { get; set; }
    public string? GoogleMapsUrl { get; set; }
    public decimal Rating { get; set; }
    public int ReviewsCount { get; set; }
    public string? OpeningHours { get; set; }
    public bool HasDelivery { get; set; }
    public bool HasPickup { get; set; }
    public string? ImageUrl { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public List<string> SourceUrls { get; set; } = [];
    public string DataStatus { get; set; } = "needs_manual_review";
    public string SourceQuality { get; set; } = "partial";
    public bool ReviewNeeded { get; set; } = true;
    public List<string> MoodTags { get; set; } = [];
    public List<string> MenuCategoryHints { get; set; } = [];
    public DateTimeOffset? LastCheckedAt { get; set; }
    public List<CatalogMenuItemSeedRecord> Menu { get; set; } = [];
}

public sealed class CatalogMenuItemSeedRecord
{
    public Guid? Id { get; set; }
    public string MenuCategory { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? PortionSize { get; set; }
    public decimal? Price { get; set; }
    public string Currency { get; set; } = "TJS";
    public string? ImageUrl { get; set; }
    public string AvailabilityStatus { get; set; } = "unknown";
    public string? SourceUrl { get; set; }
    public decimal ConfidenceScore { get; set; } = 0.5m;
    public DateTimeOffset? LastCheckedAt { get; set; }
}
