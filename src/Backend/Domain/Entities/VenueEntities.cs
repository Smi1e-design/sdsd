using Maza.Domain.Common;
using Maza.Domain.Enums;
using Maza.Domain.ValueObjects;

namespace Maza.Domain.Entities;

public sealed class Venue : AuditableEntity
{
    public Guid CategoryId { get; set; }
    public Guid CityId { get; set; }
    public Guid DistrictId { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public VenueKind Kind { get; set; }
    public VenueVerificationStatus VerificationStatus { get; set; }
    public Address Address { get; set; } = new("Tajikistan", string.Empty, string.Empty, string.Empty, string.Empty, null, null);
    public GeoPoint Location { get; set; } = new(38.5598, 68.7870);
    public string PhoneNumber { get; set; } = string.Empty;
    public string? TelegramHandle { get; set; }
    public string? WebsiteUrl { get; set; }
    public decimal PriceLevelMin { get; set; }
    public decimal PriceLevelMax { get; set; }
    public bool HalalCertified { get; set; }
    public bool ServesAlcohol { get; set; }
    public bool HasPrayerRoom { get; set; }
    public bool SupportsRamadanMode { get; set; }
    public bool SupportsMigrantGiftOrders { get; set; }
    public bool HasDelivery { get; set; }
    public int Capacity { get; set; }
    public decimal AverageRating { get; set; }
    public decimal HonestyScore { get; set; }
    public int ReviewCount { get; set; }
    public int FavoriteCount { get; set; }
    public int CurrentOccupancyPercent { get; set; }
    public VenueCategory Category { get; set; } = null!;
    public City City { get; set; } = null!;
    public District District { get; set; } = null!;
    public ICollection<VenueCuisine> Cuisines { get; set; } = new List<VenueCuisine>();
    public ICollection<VenueFeature> Features { get; set; } = new List<VenueFeature>();
    public ICollection<VenueHour> Hours { get; set; } = new List<VenueHour>();
    public ICollection<VenueMedia> Media { get; set; } = new List<VenueMedia>();
    public ICollection<MenuCategory> MenuCategories { get; set; } = new List<MenuCategory>();
}

public sealed class VenueCuisine : AuditableEntity
{
    public Guid VenueId { get; set; }
    public Guid CuisineId { get; set; }
    public Venue Venue { get; set; } = null!;
    public Cuisine Cuisine { get; set; } = null!;
}

public sealed class VenueFeature : AuditableEntity
{
    public Guid VenueId { get; set; }
    public Guid FeatureId { get; set; }
    public Venue Venue { get; set; } = null!;
    public Feature Feature { get; set; } = null!;
}

public sealed class VenueHour : AuditableEntity
{
    public Guid VenueId { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeOnly OpensAt { get; set; }
    public TimeOnly ClosesAt { get; set; }
    public bool IsClosed { get; set; }
    public Venue Venue { get; set; } = null!;
}

public sealed class VenueMedia : AuditableEntity
{
    public Guid VenueId { get; set; }
    public MediaKind Kind { get; set; }
    public string Url { get; set; } = string.Empty;
    public string BlurHash { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
    public int SortOrder { get; set; }
    public Venue Venue { get; set; } = null!;
}

public sealed class MenuCategory : AuditableEntity
{
    public Guid VenueId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public Venue Venue { get; set; } = null!;
    public ICollection<MenuItem> Items { get; set; } = new List<MenuItem>();
}

public sealed class MenuItem : AuditableEntity
{
    public Guid VenueId { get; set; }
    public Guid MenuCategoryId { get; set; }
    public Guid? DishId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Currency { get; set; } = "TJS";
    public decimal? PreviousPrice { get; set; }
    public bool IsAvailable { get; set; } = true;
    public string? PhotoUrl { get; set; }
    public Venue Venue { get; set; } = null!;
    public MenuCategory MenuCategory { get; set; } = null!;
    public Dish? Dish { get; set; }
}

public sealed class Vacancy : AuditableEntity
{
    public Guid VenueId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal SalaryFrom { get; set; }
    public decimal SalaryTo { get; set; }
    public bool IsPublished { get; set; }
    public Venue Venue { get; set; } = null!;
}

public sealed class VenueStaff : AuditableEntity
{
    public Guid VenueId { get; set; }
    public Guid UserId { get; set; }
    public string Position { get; set; } = string.Empty;
    public bool CanManageBookings { get; set; }
    public bool CanManageMenu { get; set; }
}

public sealed class VenueStatsDaily : AuditableEntity
{
    public Guid VenueId { get; set; }
    public DateOnly Day { get; set; }
    public int Views { get; set; }
    public int Favorites { get; set; }
    public int Bookings { get; set; }
    public int Orders { get; set; }
    public decimal Revenue { get; set; }
}
