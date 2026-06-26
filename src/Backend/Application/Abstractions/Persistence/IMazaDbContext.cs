using Maza.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Maza.Application.Abstractions.Persistence;

public interface IMazaDbContext
{
    DbSet<User> Users { get; }
    DbSet<Role> Roles { get; }
    DbSet<UserRole> UserRoles { get; }
    DbSet<UserAuthMethod> UserAuthMethods { get; }
    DbSet<RefreshToken> RefreshTokens { get; }
    DbSet<UserPreference> UserPreferences { get; }
    DbSet<City> Cities { get; }
    DbSet<District> Districts { get; }
    DbSet<VenueCategory> VenueCategories { get; }
    DbSet<Cuisine> Cuisines { get; }
    DbSet<Feature> Features { get; }
    DbSet<Dish> Dishes { get; }
    DbSet<Venue> Venues { get; }
    DbSet<Review> Reviews { get; }
    DbSet<Booking> Bookings { get; }
    DbSet<BanquetRequest> BanquetRequests { get; }
    DbSet<Order> Orders { get; }
    DbSet<Favorite> Favorites { get; }
    DbSet<Collection> Collections { get; }
    DbSet<Notification> Notifications { get; }
    DbSet<ModerationQueue> ModerationQueue { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}

