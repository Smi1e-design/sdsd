using System.Globalization;
using System.IO.Compression;
using System.Net;
using System.Security;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Maza.API.Catalog.Contracts;
using Maza.API.Catalog.Persistence;

namespace Maza.API.Catalog.Services;

public sealed class CatalogSeedService(IWebHostEnvironment environment)
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private readonly string _repositoryRoot = ResolveRepositoryRoot(environment.ContentRootPath);

    public string TaxonomyPath => Path.Combine(_repositoryRoot, "seed", "catalog-taxonomy.json");
    public string GeneratedFoodPlacesPath => Path.Combine(_repositoryRoot, "seed", "food-places-osm.generated.json");
    public string PublicFoodPlacesPath => Path.Combine(_repositoryRoot, "seed", "food-places-public.partial.json");
    public string SampleRestaurantsPath => Path.Combine(_repositoryRoot, "seed", "sample-restaurants.json");

    public async Task<IReadOnlyCollection<string>> ReadCategoriesAsync(CancellationToken cancellationToken = default)
    {
        var document = await ReadTaxonomyDocumentAsync(cancellationToken);
        return document.Categories;
    }

    public async Task<IReadOnlyCollection<string>> ReadCitiesAsync(CancellationToken cancellationToken = default)
    {
        var document = await ReadTaxonomyDocumentAsync(cancellationToken);
        return document.Cities;
    }

    public async Task<IReadOnlyCollection<string>> ReadVenueTypesAsync(CancellationToken cancellationToken = default)
    {
        var document = await ReadTaxonomyDocumentAsync(cancellationToken);
        return document.VenueTypes;
    }

    public async Task<CatalogSeedDocument> ReadSampleRestaurantsAsync(CancellationToken cancellationToken = default)
    {
        var seedPath = File.Exists(GeneratedFoodPlacesPath)
            ? GeneratedFoodPlacesPath
            : File.Exists(PublicFoodPlacesPath)
                ? PublicFoodPlacesPath
                : SampleRestaurantsPath;

        if (!File.Exists(seedPath))
        {
            return new CatalogSeedDocument();
        }

        await using var stream = File.OpenRead(seedPath);
        return await JsonSerializer.DeserializeAsync<CatalogSeedDocument>(stream, SerializerOptions, cancellationToken)
            ?? new CatalogSeedDocument();
    }

    private async Task<CatalogSeedDocument> ReadTaxonomyDocumentAsync(CancellationToken cancellationToken)
    {
        if (!File.Exists(TaxonomyPath))
        {
            return new CatalogSeedDocument();
        }

        await using var stream = File.OpenRead(TaxonomyPath);
        return await JsonSerializer.DeserializeAsync<CatalogSeedDocument>(stream, SerializerOptions, cancellationToken)
            ?? new CatalogSeedDocument();
    }

    private static string ResolveRepositoryRoot(string contentRootPath)
    {
        var current = new DirectoryInfo(contentRootPath);

        while (current is not null)
        {
            if (Directory.Exists(Path.Combine(current.FullName, "seed")))
            {
                return current.FullName;
            }

            current = current.Parent;
        }

        return contentRootPath;
    }
}

public static class CatalogDatabaseInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, ILogger logger, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
        var seedService = scope.ServiceProvider.GetRequiredService<CatalogSeedService>();

        var databaseDirectory = Path.GetDirectoryName(db.Database.GetDbConnection().DataSource);
        if (!string.IsNullOrWhiteSpace(databaseDirectory))
        {
            Directory.CreateDirectory(databaseDirectory);
        }

        await db.Database.EnsureCreatedAsync(cancellationToken);
        await EnsureRestaurantSchemaAsync(db, cancellationToken);

        var document = await seedService.ReadSampleRestaurantsAsync(cancellationToken);
        if (await db.Restaurants.AnyAsync(cancellationToken))
        {
            if (document.Restaurants.Count == 0 || !await ShouldReplaceDemoCatalogAsync(db, cancellationToken))
            {
                return;
            }

            db.MenuItems.RemoveRange(db.MenuItems);
            db.Restaurants.RemoveRange(db.Restaurants);
            await db.SaveChangesAsync(cancellationToken);
        }

        var now = DateTimeOffset.UtcNow;

        foreach (var restaurantSeed in document.Restaurants)
        {
            var restaurant = new CatalogRestaurant
            {
                Id = restaurantSeed.Id ?? Guid.NewGuid(),
                Name = restaurantSeed.Name.Trim(),
                Slug = CatalogText.Slugify(restaurantSeed.Slug ?? restaurantSeed.Name),
                VenueType = string.IsNullOrWhiteSpace(restaurantSeed.VenueType) ? "restaurant" : restaurantSeed.VenueType.Trim(),
                CuisineCategory = restaurantSeed.CuisineCategory.Trim(),
                City = restaurantSeed.City.Trim(),
                Address = restaurantSeed.Address.Trim(),
                District = restaurantSeed.District?.Trim(),
                Phone = restaurantSeed.Phone?.Trim(),
                WhatsApp = restaurantSeed.WhatsApp?.Trim(),
                Telegram = restaurantSeed.Telegram?.Trim(),
                InstagramUrl = restaurantSeed.InstagramUrl?.Trim(),
                WebsiteUrl = restaurantSeed.WebsiteUrl?.Trim(),
                GoogleMapsUrl = restaurantSeed.GoogleMapsUrl?.Trim(),
                Rating = restaurantSeed.Rating,
                ReviewsCount = restaurantSeed.ReviewsCount,
                OpeningHours = restaurantSeed.OpeningHours?.Trim(),
                HasDelivery = restaurantSeed.HasDelivery,
                HasPickup = restaurantSeed.HasPickup,
                ImageUrl = restaurantSeed.ImageUrl?.Trim(),
                Latitude = restaurantSeed.Latitude,
                Longitude = restaurantSeed.Longitude,
                SourceUrlsJson = CatalogText.SerializeSourceUrls(restaurantSeed.SourceUrls),
                DataStatus = string.IsNullOrWhiteSpace(restaurantSeed.DataStatus) ? "needs_manual_review" : restaurantSeed.DataStatus.Trim(),
                SourceQuality = string.IsNullOrWhiteSpace(restaurantSeed.SourceQuality) ? "partial" : restaurantSeed.SourceQuality.Trim(),
                ReviewNeeded = restaurantSeed.ReviewNeeded,
                MoodTagsJson = CatalogText.SerializeStringList(restaurantSeed.MoodTags),
                MenuCategoryHintsJson = CatalogText.SerializeStringList(restaurantSeed.MenuCategoryHints),
                LastCheckedAt = restaurantSeed.LastCheckedAt ?? now,
                CreatedAt = now,
                UpdatedAt = now
            };

            foreach (var menuItemSeed in restaurantSeed.Menu)
            {
                restaurant.Menu.Add(new CatalogMenuItem
                {
                    Id = menuItemSeed.Id ?? Guid.NewGuid(),
                    MenuCategory = menuItemSeed.MenuCategory.Trim(),
                    Name = menuItemSeed.Name.Trim(),
                    Description = menuItemSeed.Description?.Trim(),
                    PortionSize = menuItemSeed.PortionSize?.Trim(),
                    Price = menuItemSeed.Price,
                    Currency = string.IsNullOrWhiteSpace(menuItemSeed.Currency) ? "TJS" : menuItemSeed.Currency.Trim().ToUpperInvariant(),
                    ImageUrl = menuItemSeed.ImageUrl?.Trim(),
                    AvailabilityStatus = string.IsNullOrWhiteSpace(menuItemSeed.AvailabilityStatus) ? "unknown" : menuItemSeed.AvailabilityStatus.Trim(),
                    SourceUrl = menuItemSeed.SourceUrl?.Trim(),
                    ConfidenceScore = menuItemSeed.ConfidenceScore,
                    LastCheckedAt = menuItemSeed.LastCheckedAt ?? restaurant.LastCheckedAt,
                    CreatedAt = now,
                    UpdatedAt = now
                });
            }

            db.Restaurants.Add(restaurant);
        }

        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Catalog database initialized with {RestaurantCount} restaurants and {MenuItemCount} menu items.",
            document.Restaurants.Count,
            document.Restaurants.Sum(x => x.Menu.Count));
    }

    private static async Task<bool> ShouldReplaceDemoCatalogAsync(CatalogDbContext db, CancellationToken cancellationToken)
    {
        var restaurants = await db.Restaurants
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        if (restaurants.Count == 0)
        {
            return false;
        }

        return restaurants.All(restaurant =>
        {
            var sourceUrls = CatalogText.DeserializeSourceUrls(restaurant.SourceUrlsJson);
            return sourceUrls.Count > 0 &&
                   sourceUrls.All(sourceUrl => sourceUrl.StartsWith("seed://sample-restaurants/", StringComparison.OrdinalIgnoreCase));
        });
    }

    private static async Task EnsureRestaurantSchemaAsync(CatalogDbContext db, CancellationToken cancellationToken)
    {
        await using var connection = db.Database.GetDbConnection();
        if (connection.State != System.Data.ConnectionState.Open)
        {
            await connection.OpenAsync(cancellationToken);
        }

        await using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA table_info('Restaurants');";

        var existingColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            existingColumns.Add(reader.GetString(1));
        }

        var alterStatements = new List<string>();
        if (!existingColumns.Contains("VenueType"))
        {
            alterStatements.Add("ALTER TABLE Restaurants ADD COLUMN VenueType TEXT NOT NULL DEFAULT 'restaurant';");
        }

        if (!existingColumns.Contains("SourceQuality"))
        {
            alterStatements.Add("ALTER TABLE Restaurants ADD COLUMN SourceQuality TEXT NOT NULL DEFAULT 'unknown';");
        }

        if (!existingColumns.Contains("ReviewNeeded"))
        {
            alterStatements.Add("ALTER TABLE Restaurants ADD COLUMN ReviewNeeded INTEGER NOT NULL DEFAULT 1;");
        }

        if (!existingColumns.Contains("mood_tags") && !existingColumns.Contains("MoodTagsJson"))
        {
            alterStatements.Add("ALTER TABLE Restaurants ADD COLUMN mood_tags TEXT NOT NULL DEFAULT '[]';");
        }

        if (!existingColumns.Contains("menu_category_hints") && !existingColumns.Contains("MenuCategoryHintsJson"))
        {
            alterStatements.Add("ALTER TABLE Restaurants ADD COLUMN menu_category_hints TEXT NOT NULL DEFAULT '[]';");
        }

        foreach (var sql in alterStatements)
        {
            await db.Database.ExecuteSqlRawAsync(sql, cancellationToken);
        }

        if (connection is SqliteConnection sqliteConnection)
        {
            await using var normalize = sqliteConnection.CreateCommand();
            normalize.CommandText = """
                UPDATE Restaurants
                SET VenueType = COALESCE(NULLIF(VenueType, ''), 'restaurant'),
                    SourceQuality = COALESCE(NULLIF(SourceQuality, ''), 'unknown'),
                    ReviewNeeded = COALESCE(ReviewNeeded, 1),
                    mood_tags = COALESCE(NULLIF(mood_tags, ''), '[]'),
                    menu_category_hints = COALESCE(NULLIF(menu_category_hints, ''), '[]');
                """;
            await normalize.ExecuteNonQueryAsync(cancellationToken);
        }
    }
}

public sealed class CatalogService(CatalogDbContext db, CatalogSeedService seedService)
{
    public async Task<CatalogMetaResponse> GetMetaAsync(CancellationToken cancellationToken = default)
    {
        var categories = await seedService.ReadCategoriesAsync(cancellationToken);
        var cities = await seedService.ReadCitiesAsync(cancellationToken);
        var venueTypes = await seedService.ReadVenueTypesAsync(cancellationToken);
        var restaurants = await db.Restaurants
            .AsNoTracking()
            .Include(x => x.Menu)
            .ToListAsync(cancellationToken);

        var visibleCategories = CatalogCategoryIndex.GetVisibleCategories(restaurants, categories);

        return new CatalogMetaResponse(
            visibleCategories,
            cities,
            ["seeded", "verified", "needs_manual_review", "draft"],
            venueTypes,
            ["verified", "partial", "unknown"]);
    }

    public async Task<CatalogListResponse> SearchAsync(
        string? query,
        string? city,
        string? cuisineCategory,
        string? venueType,
        string? district,
        string? mood,
        decimal? ratingFrom,
        decimal? minPrice,
        decimal? maxPrice,
        bool? hasDelivery,
        bool? hasPickup,
        bool? openNow,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var restaurants = await db.Restaurants
            .AsNoTracking()
            .Include(x => x.Menu)
            .ToListAsync(cancellationToken);

        var filtered = restaurants.Where(restaurant =>
        {
            if (!string.IsNullOrWhiteSpace(query))
            {
                var haystack = string.Join(' ', new[]
                {
                    restaurant.Name,
                    restaurant.VenueType,
                    restaurant.CuisineCategory,
                    string.Join(' ', CatalogCategoryIndex.GetCategories(restaurant)),
                    restaurant.City,
                    restaurant.Address,
                    restaurant.District ?? string.Empty,
                    restaurant.Phone ?? string.Empty,
                    string.Join(' ', CatalogText.DeserializeStringList(restaurant.MoodTagsJson)),
                    string.Join(' ', CatalogText.DeserializeStringList(restaurant.MenuCategoryHintsJson)),
                    string.Join(' ', restaurant.Menu.Select(item => item.Name)),
                    string.Join(' ', restaurant.Menu.Select(item => item.MenuCategory))
                }).ToLowerInvariant();

                if (!haystack.Contains(query.Trim().ToLowerInvariant(), StringComparison.Ordinal))
                {
                    return false;
                }
            }

            if (!string.IsNullOrWhiteSpace(city) && !string.Equals(restaurant.City, city, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(cuisineCategory) && !CatalogCategoryIndex.MatchesCategory(restaurant, cuisineCategory))
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(venueType) && !string.Equals(restaurant.VenueType, venueType, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(district) && !string.Equals(restaurant.District, district, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(mood) &&
                !CatalogText.DeserializeStringList(restaurant.MoodTagsJson).Any(tag => string.Equals(tag, mood, StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }

            if (ratingFrom.HasValue && restaurant.Rating < ratingFrom.Value)
            {
                return false;
            }

            if (hasDelivery.HasValue && restaurant.HasDelivery != hasDelivery.Value)
            {
                return false;
            }

            if (hasPickup.HasValue && restaurant.HasPickup != hasPickup.Value)
            {
                return false;
            }

            var prices = restaurant.Menu.Where(item => item.Price.HasValue).Select(item => item.Price!.Value).ToArray();
            var priceFloor = prices.Length > 0 ? prices.Min() : (decimal?)null;
            var priceCeiling = prices.Length > 0 ? prices.Max() : (decimal?)null;

            if (minPrice.HasValue && priceCeiling.HasValue && priceCeiling.Value < minPrice.Value)
            {
                return false;
            }

            if (maxPrice.HasValue && priceFloor.HasValue && priceFloor.Value > maxPrice.Value)
            {
                return false;
            }

            if (openNow == true && !CatalogText.IsOpenNow(restaurant.OpeningHours))
            {
                return false;
            }

            return true;
        });

        var ordered = filtered
            .OrderByDescending(x => x.Rating)
            .ThenByDescending(x => x.ReviewsCount)
            .ThenBy(x => x.Name)
            .ToList();

        var total = ordered.Count;
        var items = ordered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(CatalogMapper.ToSummary)
            .ToArray();

        return new CatalogListResponse(items, total, page, pageSize, "sqlite");
    }

    public async Task<CatalogRestaurantDetailsDto?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        var restaurant = await db.Restaurants
            .AsNoTracking()
            .Include(x => x.Menu)
            .FirstOrDefaultAsync(x => x.Slug == slug, cancellationToken);

        return restaurant is null ? null : CatalogMapper.ToDetails(restaurant);
    }

    public async Task<CatalogRestaurantDetailsDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var restaurant = await db.Restaurants
            .AsNoTracking()
            .Include(x => x.Menu)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return restaurant is null ? null : CatalogMapper.ToDetails(restaurant);
    }

    public async Task<CatalogRestaurantDetailsDto> UpsertRestaurantAsync(Guid? id, CatalogRestaurantUpsertRequest request, CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        var restaurant = id.HasValue
            ? await db.Restaurants.Include(x => x.Menu).FirstOrDefaultAsync(x => x.Id == id.Value, cancellationToken)
            : null;

        if (restaurant is null)
        {
            restaurant = new CatalogRestaurant
            {
                Id = id ?? Guid.NewGuid(),
                CreatedAt = now
            };
            db.Restaurants.Add(restaurant);
        }

        restaurant.Name = request.Name.Trim();
        restaurant.Slug = CatalogText.Slugify(string.IsNullOrWhiteSpace(request.Slug) ? request.Name : request.Slug);
        restaurant.VenueType = string.IsNullOrWhiteSpace(request.VenueType) ? "restaurant" : request.VenueType.Trim();
        restaurant.CuisineCategory = request.CuisineCategory.Trim();
        restaurant.City = request.City.Trim();
        restaurant.Address = request.Address.Trim();
        restaurant.District = request.District?.Trim();
        restaurant.Phone = request.Phone?.Trim();
        restaurant.WhatsApp = request.WhatsApp?.Trim();
        restaurant.Telegram = request.Telegram?.Trim();
        restaurant.InstagramUrl = request.InstagramUrl?.Trim();
        restaurant.WebsiteUrl = request.WebsiteUrl?.Trim();
        restaurant.GoogleMapsUrl = request.GoogleMapsUrl?.Trim();
        restaurant.Rating = request.Rating;
        restaurant.ReviewsCount = Math.Max(0, request.ReviewsCount);
        restaurant.OpeningHours = request.OpeningHours?.Trim();
        restaurant.HasDelivery = request.HasDelivery;
        restaurant.HasPickup = request.HasPickup;
        restaurant.ImageUrl = request.ImageUrl?.Trim();
        restaurant.Latitude = request.Latitude;
        restaurant.Longitude = request.Longitude;
        restaurant.SourceUrlsJson = CatalogText.SerializeSourceUrls(request.SourceUrls);
        restaurant.DataStatus = string.IsNullOrWhiteSpace(request.DataStatus) ? restaurant.DataStatus : request.DataStatus.Trim();
        restaurant.SourceQuality = string.IsNullOrWhiteSpace(request.SourceQuality) ? restaurant.SourceQuality : request.SourceQuality.Trim();
        restaurant.ReviewNeeded = request.ReviewNeeded ?? restaurant.ReviewNeeded;
        restaurant.MoodTagsJson = CatalogText.SerializeStringList(request.MoodTags);
        restaurant.MenuCategoryHintsJson = CatalogText.SerializeStringList(request.MenuCategoryHints);
        restaurant.LastCheckedAt = request.LastCheckedAt ?? now;
        restaurant.UpdatedAt = now;

        await db.SaveChangesAsync(cancellationToken);
        return CatalogMapper.ToDetails(restaurant);
    }

    public async Task<bool> DeleteRestaurantAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var restaurant = await db.Restaurants.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (restaurant is null)
        {
            return false;
        }

        db.Restaurants.Remove(restaurant);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<CatalogMenuItemDto?> UpsertMenuItemAsync(Guid restaurantId, Guid? menuItemId, CatalogMenuItemUpsertRequest request, CancellationToken cancellationToken = default)
    {
        var restaurant = await db.Restaurants.Include(x => x.Menu).FirstOrDefaultAsync(x => x.Id == restaurantId, cancellationToken);
        if (restaurant is null)
        {
            return null;
        }

        var now = DateTimeOffset.UtcNow;
        var menuItem = menuItemId.HasValue
            ? restaurant.Menu.FirstOrDefault(x => x.Id == menuItemId.Value)
            : null;

        if (menuItem is null)
        {
            menuItem = new CatalogMenuItem
            {
                Id = menuItemId ?? Guid.NewGuid(),
                RestaurantId = restaurant.Id,
                CreatedAt = now
            };

            restaurant.Menu.Add(menuItem);
        }

        menuItem.MenuCategory = request.MenuCategory.Trim();
        menuItem.Name = request.Name.Trim();
        menuItem.Description = request.Description?.Trim();
        menuItem.PortionSize = request.PortionSize?.Trim();
        menuItem.Price = request.Price;
        menuItem.Currency = string.IsNullOrWhiteSpace(request.Currency) ? "TJS" : request.Currency.Trim().ToUpperInvariant();
        menuItem.ImageUrl = request.ImageUrl?.Trim();
        menuItem.AvailabilityStatus = string.IsNullOrWhiteSpace(request.AvailabilityStatus) ? "unknown" : request.AvailabilityStatus.Trim();
        menuItem.SourceUrl = request.SourceUrl?.Trim();
        menuItem.ConfidenceScore = request.ConfidenceScore ?? menuItem.ConfidenceScore;
        menuItem.LastCheckedAt = request.LastCheckedAt ?? now;
        menuItem.UpdatedAt = now;
        restaurant.UpdatedAt = now;

        await db.SaveChangesAsync(cancellationToken);
        return CatalogMapper.ToMenuItem(menuItem);
    }

    public async Task<bool> DeleteMenuItemAsync(Guid menuItemId, CancellationToken cancellationToken = default)
    {
        var menuItem = await db.MenuItems.FirstOrDefaultAsync(x => x.Id == menuItemId, cancellationToken);
        if (menuItem is null)
        {
            return false;
        }

        db.MenuItems.Remove(menuItem);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}

public sealed class CatalogAssistantService(CatalogDbContext db)
{
    public async Task<AssistantSuggestResponse> SuggestAsync(AssistantSuggestRequest request, CancellationToken cancellationToken = default)
    {
        var restaurants = await db.Restaurants
            .AsNoTracking()
            .Include(x => x.Menu)
            .ToListAsync(cancellationToken);

        if (restaurants.Count == 0)
        {
            return new AssistantSuggestResponse(
                "catalog-ai",
                "The assistant could not find restaurants in the local catalog yet.",
                ["empty catalog"],
                "Seed or import restaurants first, then ask again.",
                []);
        }

        var query = request.Query?.Trim() ?? string.Empty;
        if (query.Length < 3)
        {
            var defaults = restaurants
                .OrderByDescending(x => x.Rating)
                .ThenByDescending(x => x.ReviewsCount)
                .Take(3)
                .Select(x => CatalogMapper.ToRecommendation(x, x.Rating * 20, "Top-rated fallback from the local catalog."))
                .ToArray();

            return new AssistantSuggestResponse(
                "catalog-ai",
                "Ask for a city, cuisine, budget, or a dish and I will rank the best matching places.",
                ["top rated"],
                "Example: \"Dushanbe Turkish under 90\" or \"Khujand desserts\".",
                defaults);
        }

        var filters = AssistantText.ExtractFilters(query, request.Budget, restaurants);
        var ranked = restaurants
            .Select(restaurant => new
            {
                Restaurant = restaurant,
                Score = AssistantText.Score(restaurant, filters)
            })
            .OrderByDescending(x => x.Score)
            .ThenByDescending(x => x.Restaurant.Rating)
            .Take(5)
            .ToArray();

        var recommendations = ranked
            .Where(x => x.Score > 0)
            .Take(3)
            .Select(x => CatalogMapper.ToRecommendation(x.Restaurant, x.Score, AssistantText.BuildReason(x.Restaurant, filters)))
            .ToArray();

        if (recommendations.Length == 0)
        {
            recommendations = restaurants
                .OrderByDescending(x => x.Rating)
                .Take(3)
                .Select(x => CatalogMapper.ToRecommendation(x, x.Rating * 20, "Closest fallback match from the local catalog."))
                .ToArray();
        }

        var extractedFilters = AssistantText.ToLabels(filters);
        var summary = recommendations.Length > 0 && extractedFilters.Count > 0
            ? "Results are ranked by cuisine fit, city match, menu relevance, and visible price compatibility."
            : "I could not find an exact match, so I returned the nearest reliable options instead of weak guesses.";

        return new AssistantSuggestResponse(
            "catalog-ai",
            summary,
            extractedFilters,
            recommendations.Length == 0 ? "Try adding a city, cuisine category, or price ceiling." : null,
            recommendations);
    }
}

public sealed class CatalogImportService(CatalogDbContext db, CatalogActivityService activityService)
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    public async Task<ImportResultResponse> ImportRestaurantsFromJsonAsync(ImportRestaurantsJsonRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Json))
        {
            return new ImportResultResponse(0, 0, 0, 0, "JSON payload is empty.");
        }

        CatalogSeedDocument? document;

        try
        {
            document = JsonSerializer.Deserialize<CatalogSeedDocument>(request.Json, SerializerOptions);
        }
        catch (JsonException)
        {
            return new ImportResultResponse(0, 0, 0, 0, "JSON payload could not be parsed.");
        }

        if (document is null || document.Restaurants.Count == 0)
        {
            return new ImportResultResponse(0, 0, 0, 0, "No restaurants were found in the payload.");
        }

        var now = DateTimeOffset.UtcNow;
        var importedRestaurants = 0;
        var importedMenuItems = 0;
        var updatedRestaurants = 0;
        var flaggedForReview = 0;

        foreach (var seed in document.Restaurants)
        {
            var slug = CatalogText.Slugify(seed.Slug ?? seed.Name);
            var existing = await db.Restaurants
                .Include(x => x.Menu)
                .FirstOrDefaultAsync(x => x.Slug == slug, cancellationToken);

            if (existing is not null && !request.OverwriteExisting)
            {
                continue;
            }

            if (existing is null)
            {
                existing = new CatalogRestaurant
                {
                    Id = seed.Id ?? Guid.NewGuid(),
                    CreatedAt = now
                };
                db.Restaurants.Add(existing);
                importedRestaurants++;
            }
            else
            {
                existing.Menu.Clear();
                updatedRestaurants++;
            }

            existing.Name = seed.Name.Trim();
            existing.Slug = slug;
            existing.VenueType = string.IsNullOrWhiteSpace(seed.VenueType) ? "restaurant" : seed.VenueType.Trim();
            existing.CuisineCategory = seed.CuisineCategory.Trim();
            existing.City = seed.City.Trim();
            existing.Address = seed.Address.Trim();
            existing.District = seed.District?.Trim();
            existing.Phone = seed.Phone?.Trim();
            existing.WhatsApp = seed.WhatsApp?.Trim();
            existing.Telegram = seed.Telegram?.Trim();
            existing.InstagramUrl = seed.InstagramUrl?.Trim();
            existing.WebsiteUrl = seed.WebsiteUrl?.Trim();
            existing.GoogleMapsUrl = seed.GoogleMapsUrl?.Trim();
            existing.Rating = seed.Rating;
            existing.ReviewsCount = seed.ReviewsCount;
            existing.OpeningHours = seed.OpeningHours?.Trim();
            existing.HasDelivery = seed.HasDelivery;
            existing.HasPickup = seed.HasPickup;
            existing.ImageUrl = seed.ImageUrl?.Trim();
            existing.Latitude = seed.Latitude;
            existing.Longitude = seed.Longitude;
            existing.SourceUrlsJson = CatalogText.SerializeSourceUrls(seed.SourceUrls);
            existing.DataStatus = string.IsNullOrWhiteSpace(seed.DataStatus) ? "needs_manual_review" : seed.DataStatus.Trim();
            existing.SourceQuality = string.IsNullOrWhiteSpace(seed.SourceQuality) ? "partial" : seed.SourceQuality.Trim();
            existing.ReviewNeeded = seed.ReviewNeeded;
            existing.MoodTagsJson = CatalogText.SerializeStringList(seed.MoodTags);
            existing.MenuCategoryHintsJson = CatalogText.SerializeStringList(seed.MenuCategoryHints);
            existing.LastCheckedAt = seed.LastCheckedAt ?? now;
            existing.UpdatedAt = now;

            if (existing.DataStatus.Equals("needs_manual_review", StringComparison.OrdinalIgnoreCase))
            {
                flaggedForReview++;
            }

            foreach (var item in seed.Menu)
            {
                existing.Menu.Add(new CatalogMenuItem
                {
                    Id = item.Id ?? Guid.NewGuid(),
                    MenuCategory = item.MenuCategory.Trim(),
                    Name = item.Name.Trim(),
                    Description = item.Description?.Trim(),
                    PortionSize = item.PortionSize?.Trim(),
                    Price = item.Price,
                    Currency = string.IsNullOrWhiteSpace(item.Currency) ? "TJS" : item.Currency.Trim().ToUpperInvariant(),
                    ImageUrl = item.ImageUrl?.Trim(),
                    AvailabilityStatus = string.IsNullOrWhiteSpace(item.AvailabilityStatus) ? "unknown" : item.AvailabilityStatus.Trim(),
                    SourceUrl = item.SourceUrl?.Trim(),
                    ConfidenceScore = item.ConfidenceScore,
                    LastCheckedAt = item.LastCheckedAt ?? now,
                    CreatedAt = now,
                    UpdatedAt = now
                });

                importedMenuItems++;
            }
        }

        await db.SaveChangesAsync(cancellationToken);

        await activityService.AppendAsync(
            "import",
            "completed",
            "Restaurant JSON import completed.",
            importedRestaurants + updatedRestaurants,
            importedMenuItems,
            cancellationToken);

        return new ImportResultResponse(
            importedRestaurants,
            importedMenuItems,
            updatedRestaurants,
            flaggedForReview,
            "Restaurant JSON import completed.");
    }

    public async Task<ParseMenuDocumentResponse> ParseMenuDocumentAsync(ParseMenuDocumentRequest request, CancellationToken cancellationToken = default)
    {
        var contentType = request.ContentType?.Trim().ToLowerInvariant() ?? "text/plain";
        if (contentType.Contains("pdf", StringComparison.Ordinal) || contentType.Contains("image", StringComparison.Ordinal))
        {
            return new ParseMenuDocumentResponse(
                "manual-review",
                "needs_manual_review",
                "PDF and image parsing are scaffolded but require manual confirmation in the admin panel.",
                []);
        }

        var text = contentType.Contains("html", StringComparison.Ordinal)
            ? CatalogText.NormalizeHtmlToText(request.Content)
            : request.Content;

        var parsedItems = CatalogText.ParseMenuLines(text, request.SourceUrl);
        if (parsedItems.Count == 0)
        {
            return new ParseMenuDocumentResponse(
                "text-parser",
                "needs_manual_review",
                "No structured menu lines were detected. Save the source for manual review.",
                []);
        }

        if (request.Persist && request.RestaurantId.HasValue)
        {
            var restaurant = await db.Restaurants.Include(x => x.Menu).FirstOrDefaultAsync(x => x.Id == request.RestaurantId.Value, cancellationToken);
            if (restaurant is not null)
            {
                var now = DateTimeOffset.UtcNow;
                foreach (var parsed in parsedItems)
                {
                    restaurant.Menu.Add(new CatalogMenuItem
                    {
                        Id = parsed.Id,
                        RestaurantId = restaurant.Id,
                        MenuCategory = parsed.MenuCategory,
                        Name = parsed.Name,
                        Description = parsed.Description,
                        PortionSize = parsed.PortionSize,
                        Price = parsed.Price,
                        Currency = parsed.Currency,
                        ImageUrl = parsed.ImageUrl,
                        AvailabilityStatus = parsed.AvailabilityStatus,
                        SourceUrl = parsed.SourceUrl,
                        ConfidenceScore = parsed.ConfidenceScore,
                        LastCheckedAt = parsed.LastCheckedAt,
                        CreatedAt = now,
                        UpdatedAt = now
                    });
                }

                restaurant.DataStatus = "needs_manual_review";
                restaurant.UpdatedAt = now;
                await db.SaveChangesAsync(cancellationToken);

                await activityService.AppendAsync(
                    "menu-parse",
                    "completed",
                    $"Parsed {parsedItems.Count} menu items into {restaurant.Name}.",
                    1,
                    parsedItems.Count,
                    cancellationToken);
            }
        }

        return new ParseMenuDocumentResponse(
            "text-parser",
            "parsed",
            $"Parsed {parsedItems.Count} menu lines from text input.",
            parsedItems);
    }
}

public sealed class CatalogExportService(CatalogDbContext db, CatalogActivityService activityService)
{
    public async Task<byte[]> ExportJsonAsync(CancellationToken cancellationToken = default)
    {
        var restaurants = await db.Restaurants
            .AsNoTracking()
            .Include(x => x.Menu)
            .OrderBy(x => x.City)
            .ThenBy(x => x.Name)
            .ToListAsync(cancellationToken);

        var payload = restaurants.Select(CatalogMapper.ToDetails).ToArray();
        await activityService.AppendAsync(
            "export",
            "completed",
            "Exported catalog as JSON.",
            restaurants.Count,
            restaurants.Sum(item => item.Menu.Count),
            cancellationToken);
        return JsonSerializer.SerializeToUtf8Bytes(payload, new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            WriteIndented = true
        });
    }

    public async Task<byte[]> ExportCsvAsync(CancellationToken cancellationToken = default)
    {
        var rows = await BuildFlattenedRowsAsync(cancellationToken);
        var builder = new StringBuilder();
        builder.AppendLine("restaurant_id,restaurant_name,slug,venue_type,cuisine_category,city,district,address,rating,reviews_count,data_status,source_quality,review_needed,menu_category,menu_item,portion_size,price,currency,availability_status,source_url,last_checked_at");

        foreach (var row in rows)
        {
            builder.AppendLine(string.Join(',',
                Csv(row.RestaurantId),
                Csv(row.RestaurantName),
                Csv(row.Slug),
                Csv(row.VenueType),
                Csv(row.CuisineCategory),
                Csv(row.City),
                Csv(row.District),
                Csv(row.Address),
                Csv(row.Rating),
                Csv(row.ReviewsCount),
                Csv(row.DataStatus),
                Csv(row.SourceQuality),
                Csv(row.ReviewNeeded),
                Csv(row.MenuCategory),
                Csv(row.MenuItem),
                Csv(row.PortionSize),
                Csv(row.Price),
                Csv(row.Currency),
                Csv(row.AvailabilityStatus),
                Csv(row.SourceUrl),
                Csv(row.LastCheckedAt)));
        }

        await activityService.AppendAsync(
            "export",
            "completed",
            "Exported catalog as CSV.",
            rows.Select(item => item.RestaurantId).Distinct(StringComparer.OrdinalIgnoreCase).Count(),
            rows.Count,
            cancellationToken);

        return Encoding.UTF8.GetBytes(builder.ToString());
    }

    public async Task<byte[]> ExportXlsxAsync(CancellationToken cancellationToken = default)
    {
        var rows = await BuildFlattenedRowsAsync(cancellationToken);
        await using var stream = new MemoryStream();
        using var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true);

        AddEntry(archive, "[Content_Types].xml", """
<?xml version="1.0" encoding="UTF-8"?>
<Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
  <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
  <Default Extension="xml" ContentType="application/xml"/>
  <Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/>
  <Override PartName="/xl/worksheets/sheet1.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/>
  <Override PartName="/xl/styles.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml"/>
</Types>
""");

        AddEntry(archive, "_rels/.rels", """
<?xml version="1.0" encoding="UTF-8"?>
<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/>
</Relationships>
""");

        AddEntry(archive, "xl/workbook.xml", """
<?xml version="1.0" encoding="UTF-8"?>
<workbook xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships">
  <sheets>
    <sheet name="Catalog" sheetId="1" r:id="rId1"/>
  </sheets>
</workbook>
""");

        AddEntry(archive, "xl/_rels/workbook.xml.rels", """
<?xml version="1.0" encoding="UTF-8"?>
<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet1.xml"/>
  <Relationship Id="rId2" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles" Target="styles.xml"/>
</Relationships>
""");

        AddEntry(archive, "xl/styles.xml", """
<?xml version="1.0" encoding="UTF-8"?>
<styleSheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">
  <fonts count="1"><font><sz val="11"/><name val="Calibri"/></font></fonts>
  <fills count="1"><fill><patternFill patternType="none"/></fill></fills>
  <borders count="1"><border/></borders>
  <cellStyleXfs count="1"><xf numFmtId="0" fontId="0" fillId="0" borderId="0"/></cellStyleXfs>
  <cellXfs count="1"><xf numFmtId="0" fontId="0" fillId="0" borderId="0" xfId="0"/></cellXfs>
  <cellStyles count="1"><cellStyle name="Normal" xfId="0" builtinId="0"/></cellStyles>
</styleSheet>
""");

        AddEntry(archive, "xl/worksheets/sheet1.xml", BuildWorksheetXml(rows));

        await stream.FlushAsync(cancellationToken);
        await activityService.AppendAsync(
            "export",
            "completed",
            "Exported catalog as XLSX.",
            rows.Select(item => item.RestaurantId).Distinct(StringComparer.OrdinalIgnoreCase).Count(),
            rows.Count,
            cancellationToken);
        return stream.ToArray();
    }

    private async Task<List<FlattenedExportRow>> BuildFlattenedRowsAsync(CancellationToken cancellationToken)
    {
        var restaurants = await db.Restaurants
            .AsNoTracking()
            .Include(x => x.Menu)
            .OrderBy(x => x.City)
            .ThenBy(x => x.Name)
            .ToListAsync(cancellationToken);

        return restaurants
            .SelectMany(restaurant => restaurant.Menu.DefaultIfEmpty(), (restaurant, item) => new FlattenedExportRow(
                restaurant.Id.ToString(),
                restaurant.Name,
                restaurant.Slug,
                restaurant.VenueType,
                restaurant.CuisineCategory,
                restaurant.City,
                restaurant.District ?? string.Empty,
                restaurant.Address,
                restaurant.Rating.ToString(CultureInfo.InvariantCulture),
                restaurant.ReviewsCount.ToString(CultureInfo.InvariantCulture),
                restaurant.DataStatus,
                restaurant.SourceQuality,
                restaurant.ReviewNeeded ? "true" : "false",
                item?.MenuCategory ?? string.Empty,
                item?.Name ?? string.Empty,
                item?.PortionSize ?? string.Empty,
                item?.Price?.ToString("0.##", CultureInfo.InvariantCulture) ?? string.Empty,
                item?.Currency ?? "TJS",
                item?.AvailabilityStatus ?? string.Empty,
                item?.SourceUrl ?? string.Empty,
                item?.LastCheckedAt.ToString("O") ?? restaurant.LastCheckedAt.ToString("O")))
            .ToList();
    }

    private static string Csv(string value)
    {
        var normalized = value.Replace("\"", "\"\"");
        return $"\"{normalized}\"";
    }

    private static void AddEntry(ZipArchive archive, string path, string content)
    {
        var entry = archive.CreateEntry(path, CompressionLevel.Fastest);
        using var writer = new StreamWriter(entry.Open(), new UTF8Encoding(false));
        writer.Write(content);
    }

    private static string BuildWorksheetXml(IReadOnlyCollection<FlattenedExportRow> rows)
    {
        var headers = new[]
        {
            "Restaurant ID", "Restaurant Name", "Slug", "Venue Type", "Cuisine Category", "City", "District", "Address",
            "Rating", "Reviews Count", "Data Status", "Source Quality", "Review Needed", "Menu Category", "Menu Item",
            "Portion Size", "Price", "Currency", "Availability Status", "Source URL", "Last Checked At"
        };

        var allRows = new List<string>
        {
            BuildRow(1, headers)
        };

        var rowIndex = 2;
        foreach (var row in rows)
        {
            allRows.Add(BuildRow(rowIndex++, [
                row.RestaurantId,
                row.RestaurantName,
                row.Slug,
                row.VenueType,
                row.CuisineCategory,
                row.City,
                row.District,
                row.Address,
                row.Rating,
                row.ReviewsCount,
                row.DataStatus,
                row.SourceQuality,
                row.ReviewNeeded,
                row.MenuCategory,
                row.MenuItem,
                row.PortionSize,
                row.Price,
                row.Currency,
                row.AvailabilityStatus,
                row.SourceUrl,
                row.LastCheckedAt
            ]));
        }

        return $$"""
<?xml version="1.0" encoding="UTF-8"?>
<worksheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">
  <sheetData>
    {{string.Join(Environment.NewLine, allRows)}}
  </sheetData>
</worksheet>
""";
    }

    private static string BuildRow(int rowIndex, IReadOnlyList<string> values)
    {
        var cells = values.Select((value, index) =>
        {
            var column = ToExcelColumn(index + 1);
            return $"""<c r="{column}{rowIndex}" t="inlineStr"><is><t>{SecurityElement.Escape(value) ?? string.Empty}</t></is></c>""";
        });

        return $"""<row r="{rowIndex}">{string.Join(string.Empty, cells)}</row>""";
    }

    private static string ToExcelColumn(int index)
    {
        var result = string.Empty;
        while (index > 0)
        {
            index--;
            result = (char)('A' + (index % 26)) + result;
            index /= 26;
        }

        return result;
    }

    private sealed record FlattenedExportRow(
        string RestaurantId,
        string RestaurantName,
        string Slug,
        string VenueType,
        string CuisineCategory,
        string City,
        string District,
        string Address,
        string Rating,
        string ReviewsCount,
        string DataStatus,
        string SourceQuality,
        string ReviewNeeded,
        string MenuCategory,
        string MenuItem,
        string PortionSize,
        string Price,
        string Currency,
        string AvailabilityStatus,
        string SourceUrl,
        string LastCheckedAt);
}

internal static class CatalogMapper
{
    public static CatalogRestaurantSummaryDto ToSummary(CatalogRestaurant restaurant)
    {
        var prices = restaurant.Menu.Where(item => item.Price.HasValue).Select(item => item.Price!.Value).ToArray();
        return new CatalogRestaurantSummaryDto(
            restaurant.Id,
            restaurant.Name,
            restaurant.Slug,
            restaurant.VenueType,
            restaurant.CuisineCategory,
            restaurant.City,
            restaurant.Address,
            restaurant.District,
            restaurant.Phone,
            restaurant.Rating,
            restaurant.ReviewsCount,
            restaurant.OpeningHours,
            restaurant.HasDelivery,
            restaurant.HasPickup,
            restaurant.ImageUrl,
            new CatalogCoordinatesDto(restaurant.Latitude, restaurant.Longitude),
            prices.Length > 0 ? prices.Min() : null,
            prices.Length > 0 ? prices.Max() : null,
            restaurant.DataStatus,
            restaurant.SourceQuality,
            restaurant.ReviewNeeded,
            CatalogText.DeserializeStringList(restaurant.MoodTagsJson),
            CatalogText.DeserializeStringList(restaurant.MenuCategoryHintsJson),
            CatalogText.DeserializeSourceUrls(restaurant.SourceUrlsJson),
            restaurant.LastCheckedAt,
            CatalogText.IsOpenNow(restaurant.OpeningHours));
    }

    public static CatalogRestaurantDetailsDto ToDetails(CatalogRestaurant restaurant)
        => new(
            restaurant.Id,
            restaurant.Name,
            restaurant.Slug,
            restaurant.VenueType,
            restaurant.CuisineCategory,
            restaurant.City,
            restaurant.Address,
            restaurant.District,
            restaurant.Phone,
            restaurant.WhatsApp,
            restaurant.Telegram,
            restaurant.InstagramUrl,
            restaurant.WebsiteUrl,
            restaurant.GoogleMapsUrl,
            restaurant.Rating,
            restaurant.ReviewsCount,
            restaurant.OpeningHours,
            restaurant.HasDelivery,
            restaurant.HasPickup,
            restaurant.ImageUrl,
            new CatalogCoordinatesDto(restaurant.Latitude, restaurant.Longitude),
            restaurant.DataStatus,
            restaurant.SourceQuality,
            restaurant.ReviewNeeded,
            CatalogText.DeserializeStringList(restaurant.MoodTagsJson),
            CatalogText.DeserializeStringList(restaurant.MenuCategoryHintsJson),
            CatalogText.DeserializeSourceUrls(restaurant.SourceUrlsJson),
            restaurant.LastCheckedAt,
            restaurant.Menu
                .OrderBy(x => x.MenuCategory)
                .ThenBy(x => x.Name)
                .Select(ToMenuItem)
                .ToArray());

    public static CatalogMenuItemDto ToMenuItem(CatalogMenuItem item)
        => new(
            item.Id,
            item.RestaurantId,
            item.MenuCategory,
            item.Name,
            item.Description,
            item.PortionSize,
            item.Price,
            item.Currency,
            item.ImageUrl,
            item.AvailabilityStatus,
            item.SourceUrl,
            item.ConfidenceScore,
            item.LastCheckedAt);

    public static AssistantRecommendationResponse ToRecommendation(CatalogRestaurant restaurant, decimal score, string reason)
    {
        var prices = restaurant.Menu.Where(item => item.Price.HasValue).Select(item => item.Price!.Value).ToArray();
        var priceHint = prices.Length > 0
            ? $"{prices.Min():0} - {prices.Max():0} TJS"
            : "Price needs review";

        return new AssistantRecommendationResponse(
            restaurant.Id,
            restaurant.Slug,
            restaurant.Name,
            restaurant.CuisineCategory,
            restaurant.City,
            restaurant.Address,
            reason,
            Math.Round(score, 2),
            priceHint,
            restaurant.Menu.OrderBy(x => x.Price ?? decimal.MaxValue).FirstOrDefault()?.Name);
    }
}

public static class CatalogCategoryIndex
{
    public static IReadOnlyCollection<string> GetVisibleCategories(
        IReadOnlyCollection<CatalogRestaurant> restaurants,
        IReadOnlyCollection<string> taxonomyCategories)
    {
        var liveCategories = restaurants
            .SelectMany(GetCategories)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        return taxonomyCategories
            .Where(category => liveCategories.Contains(category))
            .ToArray();
    }

    public static bool MatchesCategory(CatalogRestaurant restaurant, string category)
        => GetCategories(restaurant).Contains(category, StringComparer.OrdinalIgnoreCase);

    public static IReadOnlyCollection<string> GetCategories(CatalogRestaurant restaurant)
    {
        var categories = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (!string.IsNullOrWhiteSpace(restaurant.CuisineCategory))
        {
            categories.Add(restaurant.CuisineCategory);
        }

        switch (restaurant.VenueType.Trim().ToLowerInvariant())
        {
            case "bar":
                categories.Add("Bar");
                break;
            case "cafe":
                categories.Add("Cafe");
                break;
            case "coffee shop":
                categories.Add("Coffee shops");
                categories.Add("Cafe");
                break;
            case "tea house":
                categories.Add("Choyhona / tea house");
                break;
            case "fast food":
                categories.Add("Fast food");
                break;
            case "pizzeria":
                categories.Add("Pizza");
                break;
            case "dessert shop":
                categories.Add("Desserts / pastry");
                break;
            case "family venue":
                categories.Add("Family restaurants");
                break;
            case "premium venue":
                categories.Add("Premium restaurants");
                break;
        }

        var moodTags = CatalogText.DeserializeStringList(restaurant.MoodTagsJson);
        var menuHints = CatalogText.DeserializeStringList(restaurant.MenuCategoryHintsJson);
        var name = restaurant.Name.ToLowerInvariant();
        var hintText = string.Join(' ', menuHints).ToLowerInvariant();

        if (moodTags.Any(tag => string.Equals(tag, "premium", StringComparison.OrdinalIgnoreCase)))
        {
            categories.Add("Premium restaurants");
        }

        if (name.Contains("grill", StringComparison.Ordinal) || hintText.Contains("grill", StringComparison.Ordinal) || hintText.Contains("steak", StringComparison.Ordinal))
        {
            categories.Add("Steaks / grill");
        }

        if ((restaurant.VenueType.Equals("cafe", StringComparison.OrdinalIgnoreCase) ||
             restaurant.VenueType.Equals("coffee shop", StringComparison.OrdinalIgnoreCase)) &&
            (hintText.Contains("coffee", StringComparison.Ordinal) || hintText.Contains("tea", StringComparison.Ordinal)))
        {
            categories.Add("Coffee shops");
            categories.Add("Cafe");
        }

        return categories.ToArray();
    }
}

internal static class CatalogText
{
    private static readonly Regex HtmlRegex = new("<[^>]+>", RegexOptions.Compiled);
    private static readonly Regex PriceRegex = new(@"(?<price>\d+(?:[.,]\d{1,2})?)\s*(?:tjs|somoni|сомони)?", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    public static string Slugify(string value)
    {
        var lowered = value.Trim().ToLowerInvariant();
        lowered = Regex.Replace(lowered, @"[^a-z0-9\s-]", string.Empty);
        lowered = Regex.Replace(lowered, @"\s+", "-");
        lowered = Regex.Replace(lowered, @"-+", "-").Trim('-');

        return string.IsNullOrWhiteSpace(lowered)
            ? $"restaurant-{Guid.NewGuid():N}"[..19]
            : lowered;
    }

    public static string SerializeSourceUrls(IReadOnlyCollection<string>? sourceUrls)
        => JsonSerializer.Serialize((sourceUrls ?? Array.Empty<string>())
            .Where(url => !string.IsNullOrWhiteSpace(url))
            .Select(url => url.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray(), SerializerOptions);

    public static string SerializeStringList(IReadOnlyCollection<string>? values)
        => JsonSerializer.Serialize((values ?? Array.Empty<string>())
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Select(value => value.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray(), SerializerOptions);

    public static IReadOnlyCollection<string> DeserializeSourceUrls(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<string[]>(json, SerializerOptions) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    public static IReadOnlyCollection<string> DeserializeStringList(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<string[]>(json, SerializerOptions) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    public static bool IsOpenNow(string? openingHours)
    {
        if (string.IsNullOrWhiteSpace(openingHours))
        {
            return false;
        }

        var normalized = openingHours.Replace(" ", string.Empty);
        var parts = normalized.Split('-', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length != 2 || !TimeOnly.TryParse(parts[0], out var opensAt) || !TimeOnly.TryParse(parts[1], out var closesAt))
        {
            return false;
        }

        var now = TimeOnly.FromDateTime(DateTime.Now);
        if (closesAt < opensAt)
        {
            return now >= opensAt || now <= closesAt;
        }

        return now >= opensAt && now <= closesAt;
    }

    public static string NormalizeHtmlToText(string html)
        => WebUtility.HtmlDecode(HtmlRegex.Replace(html, Environment.NewLine));

    public static IReadOnlyCollection<CatalogMenuItemDto> ParseMenuLines(string text, string? sourceUrl)
    {
        var lines = text
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(line => line.Length > 3)
            .ToArray();

        var items = new List<CatalogMenuItemDto>();
        foreach (var line in lines)
        {
            var match = PriceRegex.Match(line);
            if (!match.Success)
            {
                continue;
            }

            var price = decimal.Parse(match.Groups["price"].Value.Replace(',', '.'), CultureInfo.InvariantCulture);
            var left = line[..match.Index].Trim(' ', '-', '|', ':', '\t');
            if (string.IsNullOrWhiteSpace(left))
            {
                continue;
            }

            items.Add(new CatalogMenuItemDto(
                Guid.NewGuid(),
                Guid.Empty,
                GuessMenuCategory(left),
                left,
                null,
                null,
                price,
                "TJS",
                null,
                "unknown",
                sourceUrl,
                0.55m,
                DateTimeOffset.UtcNow));
        }

        return items;
    }

    private static string GuessMenuCategory(string name)
    {
        var value = name.ToLowerInvariant();
        if (value.Contains("tea") || value.Contains("coffee") || value.Contains("cola") || value.Contains("juice"))
        {
            return "Drinks";
        }

        if (value.Contains("pizza"))
        {
            return "Pizza";
        }

        if (value.Contains("soup"))
        {
            return "Soups";
        }

        if (value.Contains("cake") || value.Contains("dessert"))
        {
            return "Desserts";
        }

        return "Mains";
    }
}

internal static class AssistantText
{
    private static readonly IReadOnlyDictionary<string, string[]> CategoryKeywords = new Dictionary<string, string[]>
    {
        ["Tajik cuisine"] = ["tajik", "local", "national", "таджик", "плов", "qurutob", "osh"],
        ["Choyhona / tea house"] = ["choyhona", "teahouse", "tea house", "чайхана", "чойхона", "tea"],
        ["Turkish cuisine"] = ["turkish", "турец", "kebab", "doner", "baklava", "adana"],
        ["Italian cuisine"] = ["italian", "итальян", "pizza", "pasta", "lasagna", "tiramisu"],
        ["Japanese cuisine / sushi"] = ["japanese", "sushi", "ролл", "суши", "miso"],
        ["Chinese cuisine"] = ["chinese", "китай"],
        ["Korean cuisine"] = ["korean", "корей"],
        ["Indian cuisine"] = ["indian", "индий"],
        ["Uzbek cuisine"] = ["uzbek", "узбек"],
        ["European cuisine"] = ["european", "европ"],
        ["Russian cuisine"] = ["russian", "русск"],
        ["Fast food"] = ["fast food", "burger", "shawarma", "бургер", "шаурма"],
        ["Pizza"] = ["pizza", "пицца"],
        ["Coffee shops"] = ["coffee", "cafe", "latte", "кофе", "кафе"],
        ["Desserts / pastry"] = ["dessert", "cake", "sweet", "десерт", "торт", "пирож"],
        ["Steaks / grill"] = ["steak", "grill", "стейк", "гриль"],
        ["Fish restaurants"] = ["fish", "seafood", "рыба", "морепродукт"],
        ["Family restaurants"] = ["family", "kids", "семейн"],
        ["Premium restaurants"] = ["premium", "fine dining", "премиум"]
    };

    private static readonly IReadOnlyDictionary<string, string[]> VenueTypeKeywords = new Dictionary<string, string[]>
    {
        ["restaurant"] = ["restaurant", "dinner", "place to eat"],
        ["cafe"] = ["cafe", "casual", "brunch"],
        ["bar"] = ["bar", "cocktail", "drink", "night"],
        ["coffee shop"] = ["coffee", "latte", "espresso", "coffee shop"],
        ["tea house"] = ["tea", "teahouse", "tea house", "choyhona", "choekhanna"],
        ["fast food"] = ["fast food", "burger", "quick", "shawarma"],
        ["pizzeria"] = ["pizza", "pizzeria"],
        ["dessert shop"] = ["dessert", "cake", "pastry", "bakery"]
    };

    private static readonly IReadOnlyDictionary<string, string[]> MoodKeywords = new Dictionary<string, string[]>
    {
        ["family"] = ["family", "kids", "group"],
        ["business"] = ["business", "meeting", "client"],
        ["romantic"] = ["date", "romantic", "quiet"],
        ["late-night"] = ["late", "night", "cocktails"],
        ["casual"] = ["casual", "quick", "relaxed"],
        ["premium"] = ["premium", "fine dining", "formal"]
    };

    public sealed record Filters(
        string? Category,
        string? City,
        string? VenueType,
        string? Mood,
        string? MenuKeyword,
        decimal? Budget,
        bool? Delivery,
        bool? Pickup);

    public static Filters ExtractFilters(string query, decimal? budget, IReadOnlyCollection<CatalogRestaurant> restaurants)
    {
        var normalized = query.ToLowerInvariant();
        var city = restaurants.Select(x => x.City).Distinct(StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(x => normalized.Contains(x.ToLowerInvariant(), StringComparison.Ordinal));

        var category = restaurants.Select(x => x.CuisineCategory).Distinct(StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(x => normalized.Contains(x.ToLowerInvariant(), StringComparison.Ordinal));

        if (string.IsNullOrWhiteSpace(category))
        {
            category = CategoryKeywords.FirstOrDefault(entry => entry.Value.Any(keyword => normalized.Contains(keyword, StringComparison.Ordinal))).Key;
        }

        var venueType = restaurants.Select(x => x.VenueType).Distinct(StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(x => normalized.Contains(x.ToLowerInvariant(), StringComparison.Ordinal));

        if (string.IsNullOrWhiteSpace(venueType))
        {
            venueType = VenueTypeKeywords.FirstOrDefault(entry => entry.Value.Any(keyword => normalized.Contains(keyword, StringComparison.Ordinal))).Key;
        }

        var mood = restaurants
            .SelectMany(x => CatalogText.DeserializeStringList(x.MoodTagsJson))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(x => normalized.Contains(x.ToLowerInvariant(), StringComparison.Ordinal));

        if (string.IsNullOrWhiteSpace(mood))
        {
            mood = MoodKeywords.FirstOrDefault(entry => entry.Value.Any(keyword => normalized.Contains(keyword, StringComparison.Ordinal))).Key;
        }

        var menuKeyword = restaurants
            .SelectMany(x => x.Menu)
            .Select(x => x.Name)
            .FirstOrDefault(x => normalized.Contains(x.ToLowerInvariant(), StringComparison.Ordinal));

        var extractedBudget = budget ?? ExtractBudget(normalized);
        bool? delivery = normalized.Contains("delivery", StringComparison.Ordinal) || normalized.Contains("доставка", StringComparison.Ordinal)
            ? true
            : null;
        bool? pickup = normalized.Contains("pickup", StringComparison.Ordinal) || normalized.Contains("самовывоз", StringComparison.Ordinal)
            ? true
            : null;

        return new Filters(category, city, venueType, mood, menuKeyword, extractedBudget, delivery, pickup);
    }

    public static decimal Score(CatalogRestaurant restaurant, Filters filters)
    {
        var score = restaurant.Rating * 20;

        if (!string.IsNullOrWhiteSpace(filters.Category) && string.Equals(restaurant.CuisineCategory, filters.Category, StringComparison.OrdinalIgnoreCase))
        {
            score += 34;
        }

        if (!string.IsNullOrWhiteSpace(filters.City) && string.Equals(restaurant.City, filters.City, StringComparison.OrdinalIgnoreCase))
        {
            score += 22;
        }

        if (!string.IsNullOrWhiteSpace(filters.VenueType) && string.Equals(restaurant.VenueType, filters.VenueType, StringComparison.OrdinalIgnoreCase))
        {
            score += 18;
        }

        if (!string.IsNullOrWhiteSpace(filters.Mood) &&
            CatalogText.DeserializeStringList(restaurant.MoodTagsJson).Any(tag => string.Equals(tag, filters.Mood, StringComparison.OrdinalIgnoreCase)))
        {
            score += 14;
        }

        if (!string.IsNullOrWhiteSpace(filters.MenuKeyword) &&
            restaurant.Menu.Any(item => string.Equals(item.Name, filters.MenuKeyword, StringComparison.OrdinalIgnoreCase)))
        {
            score += 18;
        }

        if (filters.Delivery == true && restaurant.HasDelivery)
        {
            score += 12;
        }

        if (filters.Pickup == true && restaurant.HasPickup)
        {
            score += 8;
        }

        if (filters.Budget.HasValue)
        {
            var prices = restaurant.Menu.Where(item => item.Price.HasValue).Select(item => item.Price!.Value).ToArray();
            if (prices.Length > 0)
            {
                if (prices.Min() <= filters.Budget.Value)
                {
                    score += 10;
                }

                if (prices.Max() <= filters.Budget.Value)
                {
                    score += 10;
                }
            }
        }

        return score;
    }

    public static string BuildReason(CatalogRestaurant restaurant, Filters filters)
    {
        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(filters.Category) &&
            string.Equals(restaurant.CuisineCategory, filters.Category, StringComparison.OrdinalIgnoreCase))
        {
            parts.Add($"matches {filters.Category}");
        }

        if (!string.IsNullOrWhiteSpace(filters.City) &&
            string.Equals(restaurant.City, filters.City, StringComparison.OrdinalIgnoreCase))
        {
            parts.Add($"is in {restaurant.City}");
        }

        if (!string.IsNullOrWhiteSpace(filters.VenueType) &&
            string.Equals(restaurant.VenueType, filters.VenueType, StringComparison.OrdinalIgnoreCase))
        {
            parts.Add($"fits a {filters.VenueType} format");
        }

        if (!string.IsNullOrWhiteSpace(filters.Mood) &&
            CatalogText.DeserializeStringList(restaurant.MoodTagsJson).Any(tag => string.Equals(tag, filters.Mood, StringComparison.OrdinalIgnoreCase)))
        {
            parts.Add($"matches a {filters.Mood} mood");
        }

        if (!string.IsNullOrWhiteSpace(filters.MenuKeyword) &&
            restaurant.Menu.Any(item => string.Equals(item.Name, filters.MenuKeyword, StringComparison.OrdinalIgnoreCase)))
        {
            parts.Add($"includes {filters.MenuKeyword}");
        }

        if (filters.Budget.HasValue)
        {
            parts.Add($"has visible items near {filters.Budget:0} TJS");
        }

        if (parts.Count == 0)
        {
            parts.Add("has a stable rating and usable menu data");
        }

        return $"{restaurant.Name} {string.Join(", ", parts)}.";
    }

    public static IReadOnlyCollection<string> ToLabels(Filters filters)
    {
        var labels = new List<string>();
        if (!string.IsNullOrWhiteSpace(filters.Category))
        {
            labels.Add(filters.Category);
        }

        if (!string.IsNullOrWhiteSpace(filters.City))
        {
            labels.Add(filters.City);
        }

        if (!string.IsNullOrWhiteSpace(filters.VenueType))
        {
            labels.Add(filters.VenueType);
        }

        if (!string.IsNullOrWhiteSpace(filters.Mood))
        {
            labels.Add(filters.Mood);
        }

        if (!string.IsNullOrWhiteSpace(filters.MenuKeyword))
        {
            labels.Add(filters.MenuKeyword);
        }

        if (filters.Budget.HasValue)
        {
            labels.Add($"budget <= {filters.Budget:0}");
        }

        if (filters.Delivery == true)
        {
            labels.Add("delivery");
        }

        if (filters.Pickup == true)
        {
            labels.Add("pickup");
        }

        return labels;
    }

    private static decimal? ExtractBudget(string query)
    {
        var match = Regex.Match(query, @"(\d{2,4})");
        return match.Success ? decimal.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture) : null;
    }
}
