using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Maza.Domain.Entities;

namespace Maza.Infrastructure.Persistence.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        BaseEntityConfiguration.ConfigureAuditable(builder);
        builder.ToTable("users");
        builder.Property(x => x.PhoneNumber).HasMaxLength(32).IsRequired();
        builder.Property(x => x.DisplayName).HasMaxLength(128).IsRequired();
        builder.Property(x => x.PreferredLanguage).HasMaxLength(8).IsRequired();
        builder.HasIndex(x => x.PhoneNumber).IsUnique();
        builder.HasOne(x => x.Preferences)
            .WithOne(x => x.User)
            .HasForeignKey<UserPreference>(x => x.UserId);
    }
}

public sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        BaseEntityConfiguration.ConfigureAuditable(builder);
        builder.ToTable("roles");
        builder.Property(x => x.Code).HasMaxLength(64).IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();
    }
}

public sealed class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        BaseEntityConfiguration.ConfigureAuditable(builder);
        builder.ToTable("user_roles");
        builder.HasIndex(x => new { x.UserId, x.RoleId, x.VenueId }).IsUnique();
    }
}

public sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        BaseEntityConfiguration.ConfigureAuditable(builder);
        builder.ToTable("refresh_tokens");
        builder.Property(x => x.TokenHash).HasMaxLength(256).IsRequired();
        builder.HasIndex(x => x.TokenHash).IsUnique();
        builder.HasOne(x => x.User)
            .WithMany(x => x.RefreshTokens)
            .HasForeignKey(x => x.UserId);
    }
}

