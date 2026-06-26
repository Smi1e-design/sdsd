using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Maza.Application.Abstractions.Persistence;
using Maza.Domain.Entities;

namespace Maza.Infrastructure.Persistence;

public sealed class MazaDbContext(DbContextOptions<MazaDbContext> options)
    : DbContext(options), IMazaDbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<UserAuthMethod> UserAuthMethods => Set<UserAuthMethod>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<UserPreference> UserPreferences => Set<UserPreference>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<District> Districts => Set<District>();
    public DbSet<VenueCategory> VenueCategories => Set<VenueCategory>();
    public DbSet<Cuisine> Cuisines => Set<Cuisine>();
    public DbSet<Feature> Features => Set<Feature>();
    public DbSet<Dish> Dishes => Set<Dish>();
    public DbSet<Venue> Venues => Set<Venue>();
    public DbSet<VenueCuisine> VenueCuisines => Set<VenueCuisine>();
    public DbSet<VenueFeature> VenueFeatures => Set<VenueFeature>();
    public DbSet<VenueHour> VenueHours => Set<VenueHour>();
    public DbSet<VenueMedia> VenueMedia => Set<VenueMedia>();
    public DbSet<MenuCategory> MenuCategories => Set<MenuCategory>();
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<ReviewMedia> ReviewMedia => Set<ReviewMedia>();
    public DbSet<ReviewLike> ReviewLikes => Set<ReviewLike>();
    public DbSet<ReviewReply> ReviewReplies => Set<ReviewReply>();
    public DbSet<ReviewReport> ReviewReports => Set<ReviewReport>();
    public DbSet<ReviewTag> ReviewTags => Set<ReviewTag>();
    public DbSet<DishRating> DishRatings => Set<DishRating>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<BanquetRequest> BanquetRequests => Set<BanquetRequest>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Favorite> Favorites => Set<Favorite>();
    public DbSet<Visit> Visits => Set<Visit>();
    public DbSet<Promotion> Promotions => Set<Promotion>();
    public DbSet<PromoCode> PromoCodes => Set<PromoCode>();
    public DbSet<LoyaltyAccount> LoyaltyAccounts => Set<LoyaltyAccount>();
    public DbSet<PointTransaction> PointTransactions => Set<PointTransaction>();
    public DbSet<GiftCertificate> GiftCertificates => Set<GiftCertificate>();
    public DbSet<Collection> Collections => Set<Collection>();
    public DbSet<CollectionItem> CollectionItems => Set<CollectionItem>();
    public DbSet<VotingRoom> VotingRooms => Set<VotingRoom>();
    public DbSet<VotingCandidate> VotingCandidates => Set<VotingCandidate>();
    public DbSet<Vote> Votes => Set<Vote>();
    public DbSet<Follow> Follows => Set<Follow>();
    public DbSet<Badge> Badges => Set<Badge>();
    public DbSet<UserBadge> UserBadges => Set<UserBadge>();
    public DbSet<GastroPassport> GastroPassports => Set<GastroPassport>();
    public DbSet<VenueStaff> VenueStaff => Set<VenueStaff>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<PromotionCampaign> PromotionCampaigns => Set<PromotionCampaign>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Vacancy> Vacancies => Set<Vacancy>();
    public DbSet<VenueStatsDaily> VenueStatsDaily => Set<VenueStatsDaily>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<PushToken> PushTokens => Set<PushToken>();
    public DbSet<Translation> Translations => Set<Translation>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<ModerationQueue> ModerationQueue => Set<ModerationQueue>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}

