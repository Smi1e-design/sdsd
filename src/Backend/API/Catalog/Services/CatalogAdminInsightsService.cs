using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Maza.API.Catalog.Contracts;
using Maza.API.Catalog.Persistence;

namespace Maza.API.Catalog.Services;

public sealed class CatalogActivityService(IWebHostEnvironment environment)
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private static readonly SemaphoreSlim Gate = new(1, 1);
    private readonly string _logPath = Path.Combine(environment.ContentRootPath, "App_Data", "catalog-operations.json");

    public async Task<IReadOnlyCollection<CatalogOperationSnapshot>> GetRecentAsync(int limit = 20, CancellationToken cancellationToken = default)
    {
        var items = await ReadAsync(cancellationToken);
        return items
            .OrderByDescending(item => item.CreatedAt)
            .Take(Math.Max(1, limit))
            .ToArray();
    }

    public async Task<CatalogOperationSnapshot?> GetLatestAsync(string operationType, CancellationToken cancellationToken = default)
    {
        var items = await ReadAsync(cancellationToken);
        return items
            .Where(item => string.Equals(item.OperationType, operationType, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(item => item.CreatedAt)
            .FirstOrDefault();
    }

    public async Task AppendAsync(
        string operationType,
        string status,
        string message,
        int restaurantsAffected = 0,
        int menuItemsAffected = 0,
        CancellationToken cancellationToken = default)
    {
        await Gate.WaitAsync(cancellationToken);
        try
        {
            var items = (await ReadUnsafeAsync(cancellationToken)).ToList();
            items.Add(new CatalogOperationSnapshot(
                Guid.NewGuid(),
                operationType,
                status,
                message,
                restaurantsAffected,
                menuItemsAffected,
                DateTimeOffset.UtcNow));

            Directory.CreateDirectory(Path.GetDirectoryName(_logPath)!);
            await File.WriteAllTextAsync(_logPath, JsonSerializer.Serialize(items, SerializerOptions), cancellationToken);
        }
        finally
        {
            Gate.Release();
        }
    }

    private async Task<IReadOnlyCollection<CatalogOperationSnapshot>> ReadAsync(CancellationToken cancellationToken)
    {
        await Gate.WaitAsync(cancellationToken);
        try
        {
            return await ReadUnsafeAsync(cancellationToken);
        }
        finally
        {
            Gate.Release();
        }
    }

    private async Task<IReadOnlyCollection<CatalogOperationSnapshot>> ReadUnsafeAsync(CancellationToken cancellationToken)
    {
        if (!File.Exists(_logPath))
        {
            return [];
        }

        var json = await File.ReadAllTextAsync(_logPath, cancellationToken);
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<List<CatalogOperationSnapshot>>(json, SerializerOptions) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }
}

public sealed class CatalogAdminInsightsService(
    CatalogDbContext db,
    CatalogSeedService seedService,
    CatalogActivityService activityService)
{
    public async Task<AdminDashboardResponse> GetAdminDashboardAsync(CancellationToken cancellationToken = default)
    {
        var restaurants = await db.Restaurants
            .AsNoTracking()
            .Include(restaurant => restaurant.Menu)
            .ToListAsync(cancellationToken);

        var totalRestaurants = restaurants.Count;
        var restaurantsWithMenu = restaurants.Count(restaurant => restaurant.Menu.Count > 0);
        var restaurantsWithoutMenu = totalRestaurants - restaurantsWithMenu;
        var totalMenuItems = restaurants.Sum(restaurant => restaurant.Menu.Count);
        var targetCities = (await seedService.ReadCitiesAsync(cancellationToken)).Count;
        var taxonomyCategories = await seedService.ReadCategoriesAsync(cancellationToken);
        var targetCategories = taxonomyCategories.Count;
        var targetVenueTypes = (await seedService.ReadVenueTypesAsync(cancellationToken)).Count;
        var cities = restaurants
            .Select(restaurant => restaurant.City)
            .Where(city => !string.IsNullOrWhiteSpace(city))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(city => city)
            .ToArray();

        var coverageRate = totalRestaurants == 0 ? 0 : Math.Round((decimal)restaurantsWithMenu / totalRestaurants * 100, 1);
        var reviewBacklog = restaurants.Count(NeedsManualReview);
        var pendingReviews = reviewBacklog;
        var sourceBackedRate = totalRestaurants == 0 ? 0 : Math.Round((decimal)restaurants.Count(restaurant => CatalogText.DeserializeSourceUrls(restaurant.SourceUrlsJson).Count > 0) / totalRestaurants * 100, 1);
        var categoriesCovered = CatalogCategoryIndex.GetVisibleCategories(restaurants, taxonomyCategories).Count;
        var venueTypesCovered = restaurants.Select(restaurant => restaurant.VenueType).Distinct(StringComparer.OrdinalIgnoreCase).Count();
        var verifiedRestaurants = restaurants.Count(restaurant => string.Equals(restaurant.DataStatus, "verified", StringComparison.OrdinalIgnoreCase));
        var restaurantsWithSourceUrls = restaurants.Count(restaurant => CatalogText.DeserializeSourceUrls(restaurant.SourceUrlsJson).Count > 0);
        var restaurantsWith100MenuItems = restaurants.Count(restaurant => restaurant.Menu.Count >= 100);
        var draftRestaurants = restaurants.Count(restaurant => string.Equals(restaurant.DataStatus, "draft", StringComparison.OrdinalIgnoreCase));
        var averageMenuItems = totalRestaurants == 0 ? 0 : (int)Math.Round((decimal)totalMenuItems / totalRestaurants, MidpointRounding.AwayFromZero);
        var coveragePercent = targetCities == 0 ? 0 : Math.Round((decimal)cities.Length / targetCities * 100, 1);
        var menuCompletionPercent = totalRestaurants == 0 ? 0 : Math.Round((decimal)restaurantsWith100MenuItems / totalRestaurants * 100, 1);
        var sourceBackedPercent = sourceBackedRate;
        var lastImport = await activityService.GetLatestAsync("import", cancellationToken);
        var lastExport = await activityService.GetLatestAsync("export", cancellationToken);

        var recentImports = (await activityService.GetRecentAsync(25, cancellationToken))
            .Where(item => string.Equals(item.OperationType, "import", StringComparison.OrdinalIgnoreCase))
            .Take(10)
            .Select(item => new AdminDashboardImportSnapshot(
                item.Id,
                item.Status,
                item.Message,
                item.CreatedAt,
                item.RestaurantsAffected,
                item.MenuItemsAffected))
            .ToArray();

        var completedImports = recentImports.Count(item => item.Status.Equals("completed", StringComparison.OrdinalIgnoreCase));
        var failedImports = recentImports.Count(item => item.Status.Equals("failed", StringComparison.OrdinalIgnoreCase));
        var activeImports = 0;

        var menuCompleteness = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            ["withMenu"] = restaurantsWithMenu,
            ["withoutMenu"] = restaurantsWithoutMenu,
            ["with100Items"] = restaurants.Count(restaurant => restaurant.Menu.Count >= 100),
            ["missingPrices"] = restaurants.Sum(restaurant => restaurant.Menu.Count(item => !item.Price.HasValue)),
            ["missingSources"] = restaurants.Sum(restaurant => restaurant.Menu.Count(item => string.IsNullOrWhiteSpace(item.SourceUrl)))
        };

        return new AdminDashboardResponse(
            totalRestaurants,
            restaurantsWithMenu,
            coverageRate,
            reviewBacklog,
            cities,
            recentImports,
            menuCompleteness,
            new AdminDashboardSystemStatus(
                ApiHealthy: true,
                DatabaseHealthy: true,
                Service: "maza-api",
                DataStore: "sqlite",
                GeneratedAt: DateTimeOffset.UtcNow),
            totalMenuItems,
            restaurantsWithoutMenu,
            pendingReviews,
            activeImports,
            completedImports,
            failedImports,
            sourceBackedRate,
            cities.Length,
            targetCities,
            categoriesCovered,
            targetCategories,
            venueTypesCovered,
            targetVenueTypes,
            verifiedRestaurants,
            restaurantsWithSourceUrls,
            restaurantsWith100MenuItems,
            coveragePercent,
            menuCompletionPercent,
            sourceBackedPercent,
            draftRestaurants,
            averageMenuItems,
            lastImport,
            lastExport);
    }

    public async Task<CatalogDashboardResponse> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var restaurants = await db.Restaurants
            .AsNoTracking()
            .Include(restaurant => restaurant.Menu)
            .ToListAsync(cancellationToken);

        var targetCities = (await seedService.ReadCitiesAsync(cancellationToken)).Count;
        var taxonomyCategories = await seedService.ReadCategoriesAsync(cancellationToken);
        var targetCategories = taxonomyCategories.Count;
        var targetVenueTypes = (await seedService.ReadVenueTypesAsync(cancellationToken)).Count;

        var citiesCovered = restaurants.Select(restaurant => restaurant.City).Distinct(StringComparer.OrdinalIgnoreCase).Count();
        var categoriesCovered = CatalogCategoryIndex.GetVisibleCategories(restaurants, taxonomyCategories).Count;
        var venueTypesCovered = restaurants.Select(restaurant => restaurant.VenueType).Distinct(StringComparer.OrdinalIgnoreCase).Count();
        var pendingReviews = restaurants.Count(NeedsManualReview);
        var verifiedRestaurants = restaurants.Count(restaurant => string.Equals(restaurant.DataStatus, "verified", StringComparison.OrdinalIgnoreCase));
        var restaurantsWithSourceUrls = restaurants.Count(restaurant => CatalogText.DeserializeSourceUrls(restaurant.SourceUrlsJson).Count > 0);
        var restaurantsWith100MenuItems = restaurants.Count(restaurant => restaurant.Menu.Count >= 100);
        var totalMenuItems = restaurants.Sum(restaurant => restaurant.Menu.Count);
        var averageMenuItems = restaurants.Count == 0 ? 0 : (int)Math.Round((decimal)totalMenuItems / restaurants.Count, MidpointRounding.AwayFromZero);
        var draftRestaurants = restaurants.Count(restaurant => string.Equals(restaurant.DataStatus, "draft", StringComparison.OrdinalIgnoreCase));

        var coveragePercent = targetCities == 0 ? 0 : Math.Round((decimal)citiesCovered / targetCities * 100, 1);
        var menuCompletionPercent = restaurants.Count == 0 ? 0 : Math.Round((decimal)restaurantsWith100MenuItems / restaurants.Count * 100, 1);
        var sourceBackedPercent = restaurants.Count == 0 ? 0 : Math.Round((decimal)restaurantsWithSourceUrls / restaurants.Count * 100, 1);

        return new CatalogDashboardResponse(
            restaurants.Count,
            totalMenuItems,
            citiesCovered,
            targetCities,
            categoriesCovered,
            targetCategories,
            venueTypesCovered,
            targetVenueTypes,
            pendingReviews,
            verifiedRestaurants,
            restaurantsWithSourceUrls,
            restaurantsWith100MenuItems,
            coveragePercent,
            menuCompletionPercent,
            sourceBackedPercent,
            draftRestaurants,
            averageMenuItems,
            await activityService.GetLatestAsync("import", cancellationToken),
            await activityService.GetLatestAsync("export", cancellationToken));
    }

    public async Task<CatalogReviewQueueResponse> GetReviewQueueAsync(CancellationToken cancellationToken = default)
    {
        var restaurants = await db.Restaurants
            .AsNoTracking()
            .Include(restaurant => restaurant.Menu)
            .ToListAsync(cancellationToken);

        var items = restaurants
            .Select(restaurant =>
            {
                var sourceUrls = CatalogText.DeserializeSourceUrls(restaurant.SourceUrlsJson);
                var missingPricesCount = restaurant.Menu.Count(item => !item.Price.HasValue);
                var missingSourcesCount = restaurant.Menu.Count(item => string.IsNullOrWhiteSpace(item.SourceUrl));
                var lowConfidenceCount = restaurant.Menu.Count(item => item.ConfidenceScore < 0.6m);
                var issues = BuildIssues(restaurant, sourceUrls.Count > 0, missingPricesCount, missingSourcesCount, lowConfidenceCount);

                return new CatalogReviewQueueItem(
                    restaurant.Id,
                    restaurant.Name,
                    restaurant.VenueType,
                    restaurant.City,
                    restaurant.CuisineCategory,
                    restaurant.DataStatus,
                    restaurant.SourceQuality,
                    restaurant.ReviewNeeded,
                    restaurant.Menu.Count,
                    missingPricesCount,
                    missingSourcesCount,
                    lowConfidenceCount,
                    sourceUrls.Count > 0,
                    restaurant.LastCheckedAt,
                    issues);
            })
            .Where(item => item.Issues.Count > 0)
            .OrderByDescending(item => item.Issues.Count)
            .ThenBy(item => item.City)
            .ThenBy(item => item.RestaurantName)
            .ToArray();

        return new CatalogReviewQueueResponse(items, items.Length);
    }

    public Task<IReadOnlyCollection<CatalogOperationSnapshot>> GetOperationsAsync(int limit = 20, CancellationToken cancellationToken = default)
        => activityService.GetRecentAsync(limit, cancellationToken);

    public async Task<GenerateDraftMenuResponse> GenerateDraftMenuAsync(
        Guid restaurantId,
        GenerateDraftMenuRequest request,
        CancellationToken cancellationToken = default)
    {
        var restaurant = await db.Restaurants
            .Include(item => item.Menu)
            .FirstOrDefaultAsync(item => item.Id == restaurantId, cancellationToken);

        if (restaurant is null)
        {
            return new GenerateDraftMenuResponse(restaurantId, string.Empty, 0, 0, 0, "not_found", "Restaurant was not found.");
        }

        var targetItemCount = Math.Max(restaurant.Menu.Count, Math.Max(20, request.TargetItemCount));
        var existingItemsBefore = restaurant.Menu.Count;

        if (request.OverwriteExistingDraftItems)
        {
            var draftItems = restaurant.Menu
                .Where(item => item.SourceUrl is not null && item.SourceUrl.StartsWith("draft://template/", StringComparison.OrdinalIgnoreCase))
                .ToArray();

            if (draftItems.Length > 0)
            {
                db.MenuItems.RemoveRange(draftItems);
                foreach (var item in draftItems)
                {
                    restaurant.Menu.Remove(item);
                }
            }
        }

        var generatedItems = DraftMenuTemplateGenerator.Generate(restaurant.CuisineCategory, restaurant.Name, targetItemCount, restaurant.Menu.Count)
            .ToArray();

        var now = DateTimeOffset.UtcNow;
        foreach (var draftItem in generatedItems)
        {
            restaurant.Menu.Add(new CatalogMenuItem
            {
                Id = Guid.NewGuid(),
                RestaurantId = restaurant.Id,
                MenuCategory = draftItem.MenuCategory,
                Name = draftItem.Name,
                Description = draftItem.Description,
                PortionSize = draftItem.PortionSize,
                Price = null,
                Currency = "TJS",
                AvailabilityStatus = "unknown",
                SourceUrl = $"draft://template/{CatalogText.Slugify(restaurant.CuisineCategory)}",
                ConfidenceScore = 0.1m,
                LastCheckedAt = now,
                CreatedAt = now,
                UpdatedAt = now
            });
        }

        restaurant.DataStatus = "needs_manual_review";
        restaurant.SourceQuality = "partial";
        restaurant.ReviewNeeded = true;
        restaurant.UpdatedAt = now;
        await db.SaveChangesAsync(cancellationToken);

        await activityService.AppendAsync(
            "draft-menu",
            "completed",
            $"Generated {generatedItems.Length} draft menu items for {restaurant.Name}.",
            restaurantsAffected: 1,
            menuItemsAffected: generatedItems.Length,
            cancellationToken: cancellationToken);

        return new GenerateDraftMenuResponse(
            restaurant.Id,
            restaurant.Name,
            existingItemsBefore,
            restaurant.Menu.Count,
            generatedItems.Length,
            "completed",
            generatedItems.Length == 0
                ? "Restaurant already meets the target item count."
                : $"Added {generatedItems.Length} draft menu items. They remain unverified and need manual review.");
    }

    private static bool NeedsManualReview(CatalogRestaurant restaurant)
    {
        var sourceUrls = CatalogText.DeserializeSourceUrls(restaurant.SourceUrlsJson);
        if (string.Equals(restaurant.DataStatus, "needs_manual_review", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (string.Equals(restaurant.DataStatus, "draft", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (restaurant.ReviewNeeded)
        {
            return true;
        }

        if (string.Equals(restaurant.SourceQuality, "partial", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (sourceUrls.Count == 0 || restaurant.Menu.Count < 100)
        {
            return true;
        }

        return restaurant.Menu.Any(item =>
            !item.Price.HasValue ||
            string.IsNullOrWhiteSpace(item.SourceUrl) ||
            item.ConfidenceScore < 0.6m);
    }

    private static IReadOnlyCollection<string> BuildIssues(
        CatalogRestaurant restaurant,
        bool hasRestaurantSourceUrls,
        int missingPricesCount,
        int missingSourcesCount,
        int lowConfidenceCount)
    {
        var issues = new List<string>();

        if (string.Equals(restaurant.DataStatus, "draft", StringComparison.OrdinalIgnoreCase))
        {
            issues.Add("Restaurant is still in draft status.");
        }

        if (string.Equals(restaurant.DataStatus, "needs_manual_review", StringComparison.OrdinalIgnoreCase))
        {
            issues.Add("Restaurant is explicitly marked for manual review.");
        }

        if (restaurant.ReviewNeeded)
        {
            issues.Add("Restaurant is still flagged as review-needed.");
        }

        if (string.Equals(restaurant.SourceQuality, "partial", StringComparison.OrdinalIgnoreCase))
        {
            issues.Add("Source coverage is only partial.");
        }

        if (!hasRestaurantSourceUrls)
        {
            issues.Add("Restaurant has no source URLs.");
        }

        if (restaurant.Menu.Count < 100)
        {
            issues.Add($"Restaurant has only {restaurant.Menu.Count} menu items.");
        }

        if (missingPricesCount > 0)
        {
            issues.Add($"{missingPricesCount} menu items have no confirmed price.");
        }

        if (missingSourcesCount > 0)
        {
            issues.Add($"{missingSourcesCount} menu items have no source URL.");
        }

        if (lowConfidenceCount > 0)
        {
            issues.Add($"{lowConfidenceCount} menu items have low confidence.");
        }

        if (restaurant.LastCheckedAt < DateTimeOffset.UtcNow.AddDays(-30))
        {
            issues.Add("Restaurant has not been checked in the last 30 days.");
        }

        return issues;
    }
}

internal static class DraftMenuTemplateGenerator
{
    public static IReadOnlyCollection<(string MenuCategory, string Name, string Description, string PortionSize)> Generate(
        string cuisineCategory,
        string restaurantName,
        int targetItemCount,
        int existingCount)
    {
        var needed = Math.Max(0, targetItemCount - existingCount);
        if (needed == 0)
        {
            return [];
        }

        var profile = BuildProfile(cuisineCategory);
        var items = new List<(string MenuCategory, string Name, string Description, string PortionSize)>(needed);
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var category in profile.Categories)
        {
            foreach (var ingredient in profile.PrimaryIngredients)
            {
                foreach (var style in profile.Styles)
                {
                    var name = $"{style} {ingredient}".Trim();
                    if (!seen.Add($"{category}|{name}"))
                    {
                        continue;
                    }

                    items.Add((
                        category,
                        name,
                        $"{restaurantName} draft scaffold item for {cuisineCategory}. Requires source-backed description and price verification.",
                        profile.PortionSizes[(items.Count + category.Length) % profile.PortionSizes.Length]));

                    if (items.Count >= needed)
                    {
                        return items;
                    }
                }
            }
        }

        var counter = 1;
        while (items.Count < needed)
        {
            var category = profile.Categories[counter % profile.Categories.Length];
            items.Add((
                category,
                $"{cuisineCategory} house special {counter}",
                $"{restaurantName} draft scaffold item. Replace with a source-backed menu entry.",
                profile.PortionSizes[counter % profile.PortionSizes.Length]));
            counter++;
        }

        return items;
    }

    private static DraftProfile BuildProfile(string cuisineCategory)
    {
        var normalized = cuisineCategory.ToLowerInvariant();

        if (normalized.Contains("tajik") || normalized.Contains("choyhona") || normalized.Contains("uzbek"))
        {
            return new DraftProfile(
                ["Salads", "Soups", "Mains", "Plov", "Grill", "Tea", "Desserts"],
                ["plov", "qurutob", "mastoba", "sambusa", "lagman", "kebab", "tea set", "halva", "kurut", "mantu", "dolma", "shashlik"],
                ["house", "signature", "family", "classic", "chef", "festival", "seasonal", "royal", "silk road", "market"],
                ["250 g", "300 g", "350 g", "400 g", "1 portion", "500 ml"]);
        }

        if (normalized.Contains("turkish"))
        {
            return new DraftProfile(
                ["Meze", "Soups", "Grill", "Mains", "Bakery", "Desserts", "Drinks"],
                ["adana kebab", "iskender", "doner", "kofta", "pide", "lahmacun", "mercimek soup", "baklava", "ayran", "borek", "shish", "salad bowl"],
                ["istanbul", "anatolian", "charcoal", "house", "sultan", "traditional", "chef", "double", "smoked", "garden"],
                ["220 g", "280 g", "320 g", "360 g", "1 plate", "330 ml"]);
        }

        if (normalized.Contains("italian") || normalized.Contains("pizza"))
        {
            return new DraftProfile(
                ["Antipasti", "Pizza", "Pasta", "Risotto", "Desserts", "Coffee", "Drinks"],
                ["margherita", "pepperoni", "alfredo", "carbonara", "arrabbiata", "lasagna", "tiramisu", "espresso", "bruschetta", "risotto", "focaccia", "gelato"],
                ["roma", "trattoria", "wood-fired", "classic", "signature", "house", "double cheese", "garden", "chef", "late-night"],
                ["28 cm", "30 cm", "250 g", "320 g", "360 g", "180 ml"]);
        }

        if (normalized.Contains("japanese") || normalized.Contains("sushi"))
        {
            return new DraftProfile(
                ["Rolls", "Nigiri", "Soups", "Hot dishes", "Bento", "Desserts", "Drinks"],
                ["philadelphia roll", "california roll", "miso soup", "teriyaki bowl", "ramen", "salmon nigiri", "tempura", "gyoza", "matcha dessert", "sashimi set", "bento box", "rice bowl"],
                ["tokyo", "house", "signature", "chef", "spicy", "double", "crunch", "premium", "wasabi", "night market"],
                ["8 pcs", "10 pcs", "220 g", "280 g", "350 ml", "1 set"]);
        }

        if (normalized.Contains("coffee"))
        {
            return new DraftProfile(
                ["Coffee", "Brunch", "Sandwiches", "Pastry", "Desserts", "Tea", "Cold drinks"],
                ["latte", "flat white", "cappuccino", "espresso tonic", "croissant", "panini", "cheesecake", "tea pot", "brownie", "toast", "mocha", "iced latte"],
                ["house", "oat milk", "barista", "signature", "slow brew", "daily", "roastery", "golden", "vanilla", "caramel"],
                ["250 ml", "300 ml", "1 plate", "180 g", "1 piece", "450 ml"]);
        }

        if (normalized.Contains("dessert"))
        {
            return new DraftProfile(
                ["Cakes", "Pastry", "Desserts", "Ice cream", "Tea", "Coffee", "Cold drinks"],
                ["honey cake", "eclair", "tart", "brownie", "medovik", "napoleon", "gelato", "tea pot", "hot chocolate", "mousse", "croffle", "cookie"],
                ["house", "classic", "signature", "berry", "pistachio", "chocolate", "vanilla", "festival", "double", "daily"],
                ["120 g", "150 g", "1 slice", "2 scoops", "300 ml", "1 piece"]);
        }

        return new DraftProfile(
            ["Starters", "Soups", "Mains", "Grill", "Sides", "Desserts", "Drinks"],
            ["salad", "soup", "grill plate", "burger", "rice bowl", "fish plate", "steak", "dessert cup", "tea", "juice", "wrap", "pasta bowl"],
            ["house", "signature", "classic", "chef", "family", "premium", "spiced", "garden", "late-night", "seasonal"],
            ["220 g", "300 g", "350 g", "1 plate", "330 ml", "500 ml"]);
    }

    private sealed record DraftProfile(
        string[] Categories,
        string[] PrimaryIngredients,
        string[] Styles,
        string[] PortionSizes);
}
