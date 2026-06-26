using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Maza.Domain.Entities;

namespace Maza.Infrastructure.Persistence.Configurations;

public sealed class VenueConfiguration : IEntityTypeConfiguration<Venue>
{
    public void Configure(EntityTypeBuilder<Venue> builder)
    {
        BaseEntityConfiguration.ConfigureAuditable(builder);
        builder.ToTable("venues");
        builder.Property(x => x.Slug).HasMaxLength(160).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(256).IsRequired();
        builder.Property(x => x.PhoneNumber).HasMaxLength(32).IsRequired();
        builder.HasIndex(x => x.Slug).IsUnique();
        builder.HasIndex(x => new { x.CityId, x.DistrictId, x.CategoryId });
        builder.HasIndex(x => x.AverageRating);
        builder.OwnsOne(x => x.Address, address =>
        {
            address.Property(p => p.Country).HasColumnName("address_country").HasMaxLength(64);
            address.Property(p => p.City).HasColumnName("address_city").HasMaxLength(128);
            address.Property(p => p.District).HasColumnName("address_district").HasMaxLength(128);
            address.Property(p => p.Street).HasColumnName("address_street").HasMaxLength(128);
            address.Property(p => p.Building).HasColumnName("address_building").HasMaxLength(64);
            address.Property(p => p.Landmark).HasColumnName("address_landmark").HasMaxLength(128);
            address.Property(p => p.PostalCode).HasColumnName("address_postal_code").HasMaxLength(32);
        });
        builder.OwnsOne(x => x.Location, geo =>
        {
            geo.Property(p => p.Latitude).HasColumnName("latitude");
            geo.Property(p => p.Longitude).HasColumnName("longitude");
        });
    }
}

public sealed class MenuCategoryConfiguration : IEntityTypeConfiguration<MenuCategory>
{
    public void Configure(EntityTypeBuilder<MenuCategory> builder)
    {
        BaseEntityConfiguration.ConfigureAuditable(builder);
        builder.ToTable("menu_categories");
        builder.Property(x => x.Name).HasMaxLength(128).IsRequired();
        builder.HasIndex(x => new { x.VenueId, x.SortOrder });
    }
}

public sealed class MenuItemConfiguration : IEntityTypeConfiguration<MenuItem>
{
    public void Configure(EntityTypeBuilder<MenuItem> builder)
    {
        BaseEntityConfiguration.ConfigureAuditable(builder);
        builder.ToTable("menu_items");
        builder.Property(x => x.Name).HasMaxLength(160).IsRequired();
        builder.Property(x => x.Currency).HasMaxLength(8).IsRequired();
        builder.HasIndex(x => new { x.VenueId, x.MenuCategoryId });
    }
}

public sealed class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        BaseEntityConfiguration.ConfigureAuditable(builder);
        builder.ToTable("reviews");
        builder.Property(x => x.Title).HasMaxLength(160).IsRequired();
        builder.HasIndex(x => new { x.VenueId, x.UserId, x.CreatedAtUtc });
    }
}

public sealed class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        BaseEntityConfiguration.ConfigureAuditable(builder);
        builder.ToTable("bookings");
        builder.Property(x => x.ContactName).HasMaxLength(128).IsRequired();
        builder.Property(x => x.ContactPhone).HasMaxLength(32).IsRequired();
        builder.HasIndex(x => new { x.VenueId, x.BookingAtUtc, x.Status });
    }
}

