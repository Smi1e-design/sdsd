namespace Maza.Admin.Models;

public sealed class AdminOverviewModel
{
    public int TotalRestaurants { get; set; }
    public int TotalMenuItems { get; set; }
    public int NeedsManualReview { get; set; }
    public int CitiesCovered { get; set; }
}

public sealed class DashboardInsightsModel
{
    public int TotalRestaurants { get; set; }
    public int TotalMenuItems { get; set; }
    public int TotalMenus { get; set; }
    public int CitiesCovered { get; set; }
    public int TargetCities { get; set; }
    public int CategoriesCovered { get; set; }
    public int TargetCategories { get; set; }
    public int VenueTypesCovered { get; set; }
    public int TargetVenueTypes { get; set; }
    public int PendingReviews { get; set; }
    public int VerifiedRestaurants { get; set; }
    public int RestaurantsWithSourceUrls { get; set; }
    public int RestaurantsWith100MenuItems { get; set; }
    public decimal CoveragePercent { get; set; }
    public decimal MenuCompletionPercent { get; set; }
    public decimal SourceBackedPercent { get; set; }
    public int DraftRestaurants { get; set; }
    public int AverageMenuItemsPerRestaurant { get; set; }
    public decimal CoverageRate { get; set; }
    public int ReviewBacklog { get; set; }
    public int RestaurantsWithoutMenu { get; set; }
    public int ActiveImports { get; set; }
    public int CompletedImports { get; set; }
    public int FailedImports { get; set; }
    public decimal SourceBackedRate { get; set; }
    public List<string> Cities { get; set; } = [];
    public Dictionary<string, int> MenuCompleteness { get; set; } = [];
    public DashboardSystemStatusModel SystemStatus { get; set; } = new();
    public List<OperationSnapshotModel> RecentImports { get; set; } = [];
    public OperationSnapshotModel? LastImport { get; set; }
    public OperationSnapshotModel? LastExport { get; set; }
}

public sealed class DashboardSystemStatusModel
{
    public bool ApiHealthy { get; set; }
    public bool DatabaseHealthy { get; set; }
    public string Service { get; set; } = string.Empty;
    public string DataStore { get; set; } = string.Empty;
    public DateTimeOffset GeneratedAt { get; set; }
}

public sealed class AdminRestaurantRouteModel
{
    public Guid RestaurantId { get; set; }
    public string RestaurantName { get; set; } = string.Empty;
    public CatalogCoordinatesModel Coordinates { get; set; } = new();
    public string GoogleMapsUrl { get; set; } = string.Empty;
    public string AppleMapsUrl { get; set; } = string.Empty;
    public string YandexMapsUrl { get; set; } = string.Empty;
}

public sealed class CatalogMetaModel
{
    public List<string> Categories { get; set; } = [];
    public List<string> Cities { get; set; } = [];
    public List<string> DataStatuses { get; set; } = [];
    public List<string> VenueTypes { get; set; } = [];
    public List<string> SourceQualities { get; set; } = [];
}

public sealed class ReviewQueueResponseModel
{
    public List<ReviewQueueItemModel> Items { get; set; } = [];
    public int Total { get; set; }
}

public sealed class ReviewQueueItemModel
{
    public Guid RestaurantId { get; set; }
    public string RestaurantName { get; set; } = string.Empty;
    public string VenueType { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string CuisineCategory { get; set; } = string.Empty;
    public string DataStatus { get; set; } = string.Empty;
    public string SourceQuality { get; set; } = string.Empty;
    public bool ReviewNeeded { get; set; }
    public int MenuItemsCount { get; set; }
    public int MissingPricesCount { get; set; }
    public int MissingSourcesCount { get; set; }
    public int LowConfidenceCount { get; set; }
    public bool HasRestaurantSourceUrls { get; set; }
    public DateTimeOffset LastCheckedAt { get; set; }
    public List<string> Issues { get; set; } = [];
}

public sealed class OperationSnapshotModel
{
    public Guid Id { get; set; }
    public string OperationType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public int RestaurantsAffected { get; set; }
    public int MenuItemsAffected { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public sealed class CatalogListResponse
{
    public List<CatalogRestaurantSummaryModel> Items { get; set; } = [];
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public string Source { get; set; } = string.Empty;
}

public sealed class CatalogCoordinatesModel
{
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
}

public class CatalogRestaurantSummaryModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string VenueType { get; set; } = string.Empty;
    public string CuisineCategory { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? District { get; set; }
    public string? Phone { get; set; }
    public decimal Rating { get; set; }
    public int ReviewsCount { get; set; }
    public string? OpeningHours { get; set; }
    public bool HasDelivery { get; set; }
    public bool HasPickup { get; set; }
    public string? ImageUrl { get; set; }
    public CatalogCoordinatesModel Coordinates { get; set; } = new();
    public decimal? PriceFrom { get; set; }
    public decimal? PriceTo { get; set; }
    public string DataStatus { get; set; } = string.Empty;
    public string SourceQuality { get; set; } = string.Empty;
    public bool ReviewNeeded { get; set; }
    public List<string> MoodTags { get; set; } = [];
    public List<string> MenuCategoryHints { get; set; } = [];
    public List<string> SourceUrls { get; set; } = [];
    public DateTimeOffset LastCheckedAt { get; set; }
    public bool OpenNow { get; set; }
}

public sealed class CatalogRestaurantDetailsModel : CatalogRestaurantSummaryModel
{
    public string? WhatsApp { get; set; }
    public string? Telegram { get; set; }
    public string? InstagramUrl { get; set; }
    public string? WebsiteUrl { get; set; }
    public string? GoogleMapsUrl { get; set; }
    public List<CatalogMenuItemModel> Menu { get; set; } = [];
}

public sealed class CatalogMenuItemModel
{
    public Guid Id { get; set; }
    public Guid RestaurantId { get; set; }
    public string MenuCategory { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? PortionSize { get; set; }
    public decimal? Price { get; set; }
    public string Currency { get; set; } = "TJS";
    public string? ImageUrl { get; set; }
    public string AvailabilityStatus { get; set; } = "unknown";
    public string? SourceUrl { get; set; }
    public decimal ConfidenceScore { get; set; }
    public DateTimeOffset LastCheckedAt { get; set; }
}

public sealed class RestaurantUpsertRequest
{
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
    public decimal Rating { get; set; } = 4.5m;
    public int ReviewsCount { get; set; }
    public string? OpeningHours { get; set; } = "10:00 - 22:00";
    public bool HasDelivery { get; set; }
    public bool HasPickup { get; set; } = true;
    public string? ImageUrl { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public List<string> SourceUrls { get; set; } = [];
    public string DataStatus { get; set; } = "draft";
    public string SourceQuality { get; set; } = "partial";
    public bool ReviewNeeded { get; set; } = true;
    public List<string> MoodTags { get; set; } = [];
    public List<string> MenuCategoryHints { get; set; } = [];
    public DateTimeOffset? LastCheckedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class MenuItemUpsertRequest
{
    public string MenuCategory { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? PortionSize { get; set; }
    public decimal? Price { get; set; }
    public string? Currency { get; set; } = "TJS";
    public string? ImageUrl { get; set; }
    public string? AvailabilityStatus { get; set; } = "available";
    public string? SourceUrl { get; set; }
    public decimal? ConfidenceScore { get; set; } = 0.5m;
    public DateTimeOffset? LastCheckedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class ImportRestaurantsJsonRequest
{
    public string Json { get; set; } = string.Empty;
    public bool OverwriteExisting { get; set; }
}

public sealed class ImportResultModel
{
    public int ImportedRestaurants { get; set; }
    public int ImportedMenuItems { get; set; }
    public int UpdatedRestaurants { get; set; }
    public int FlaggedForReview { get; set; }
    public string Message { get; set; } = string.Empty;
}

public sealed class GenerateDraftMenuRequest
{
    public int TargetItemCount { get; set; } = 100;
    public bool OverwriteExistingDraftItems { get; set; }
}

public sealed class GenerateDraftMenuResponse
{
    public Guid RestaurantId { get; set; }
    public string RestaurantName { get; set; } = string.Empty;
    public int ExistingItemsBefore { get; set; }
    public int ExistingItemsAfter { get; set; }
    public int DraftItemsAdded { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
