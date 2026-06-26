using Microsoft.EntityFrameworkCore;

namespace Maza.API.Catalog.Persistence;

public sealed class CatalogDbContext(DbContextOptions<CatalogDbContext> options) : DbContext(options)
{
    public DbSet<CatalogRestaurant> Restaurants => Set<CatalogRestaurant>();
    public DbSet<CatalogMenuItem> MenuItems => Set<CatalogMenuItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CatalogRestaurant>(entity =>
        {
            entity.ToTable("Restaurants");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.Slug).IsUnique();
            entity.HasIndex(x => new { x.City, x.VenueType, x.CuisineCategory });

            entity.Property(x => x.Name).HasMaxLength(220).IsRequired();
            entity.Property(x => x.Slug).HasMaxLength(220).IsRequired();
            entity.Property(x => x.VenueType).HasMaxLength(80).HasDefaultValue("restaurant").IsRequired();
            entity.Property(x => x.CuisineCategory).HasMaxLength(120).IsRequired();
            entity.Property(x => x.City).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Address).HasMaxLength(400).IsRequired();
            entity.Property(x => x.District).HasMaxLength(220);
            entity.Property(x => x.Phone).HasMaxLength(80);
            entity.Property(x => x.WhatsApp).HasMaxLength(80);
            entity.Property(x => x.Telegram).HasMaxLength(120);
            entity.Property(x => x.InstagramUrl).HasMaxLength(500);
            entity.Property(x => x.WebsiteUrl).HasMaxLength(500);
            entity.Property(x => x.GoogleMapsUrl).HasMaxLength(500);
            entity.Property(x => x.OpeningHours).HasMaxLength(180);
            entity.Property(x => x.ImageUrl).HasMaxLength(800);
            entity.Property(x => x.SourceUrlsJson).HasColumnName("source_urls").HasDefaultValue("[]");
            entity.Property(x => x.DataStatus).HasMaxLength(80).HasDefaultValue("seeded");
            entity.Property(x => x.SourceQuality).HasMaxLength(80).HasDefaultValue("unknown");
            entity.Property(x => x.ReviewNeeded).HasDefaultValue(true);
            entity.Property(x => x.MoodTagsJson).HasColumnName("mood_tags").HasDefaultValue("[]");
            entity.Property(x => x.MenuCategoryHintsJson).HasColumnName("menu_category_hints").HasDefaultValue("[]");
            entity.Property(x => x.Rating).HasPrecision(3, 2);
            entity.Property(x => x.Latitude).HasPrecision(9, 6);
            entity.Property(x => x.Longitude).HasPrecision(9, 6);
        });

        modelBuilder.Entity<CatalogMenuItem>(entity =>
        {
            entity.ToTable("MenuItems");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.RestaurantId, x.MenuCategory });

            entity.Property(x => x.MenuCategory).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(220).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(1000);
            entity.Property(x => x.PortionSize).HasMaxLength(120);
            entity.Property(x => x.Currency).HasMaxLength(10).HasDefaultValue("TJS");
            entity.Property(x => x.ImageUrl).HasMaxLength(800);
            entity.Property(x => x.AvailabilityStatus).HasMaxLength(80).HasDefaultValue("unknown");
            entity.Property(x => x.SourceUrl).HasMaxLength(800);
            entity.Property(x => x.Price).HasPrecision(10, 2);
            entity.Property(x => x.ConfidenceScore).HasPrecision(4, 2);

            entity.HasOne(x => x.Restaurant)
                .WithMany(x => x.Menu)
                .HasForeignKey(x => x.RestaurantId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}

public sealed class CatalogRestaurant
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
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
    public string SourceUrlsJson { get; set; } = "[]";
    public string DataStatus { get; set; } = "seeded";
    public string SourceQuality { get; set; } = "unknown";
    public bool ReviewNeeded { get; set; } = true;
    public string MoodTagsJson { get; set; } = "[]";
    public string MenuCategoryHintsJson { get; set; } = "[]";
    public DateTimeOffset LastCheckedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    public ICollection<CatalogMenuItem> Menu { get; set; } = new List<CatalogMenuItem>();
}

public sealed class CatalogMenuItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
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
    public decimal ConfidenceScore { get; set; } = 0.5m;
    public DateTimeOffset LastCheckedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    public CatalogRestaurant Restaurant { get; set; } = null!;
}
