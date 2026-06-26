using Maza.Domain.Common;
using Maza.Domain.Enums;

namespace Maza.Domain.Entities;

public sealed class User : AuditableEntity
{
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public string? Bio { get; set; }
    public string PreferredLanguage { get; set; } = "ru";
    public string? HomeCityCode { get; set; }
    public bool IsPhoneVerified { get; set; }
    public bool IsExpert { get; set; }
    public bool RamadanModeEnabled { get; set; }
    public bool IsBlocked { get; set; }
    public DateTimeOffset? LastSeenAtUtc { get; set; }
    public ICollection<UserRole> Roles { get; set; } = new List<UserRole>();
    public ICollection<UserAuthMethod> AuthMethods { get; set; } = new List<UserAuthMethod>();
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public UserPreference? Preferences { get; set; }
}

public sealed class Role : AuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}

public sealed class UserRole : AuditableEntity
{
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
    public Guid? VenueId { get; set; }
    public User User { get; set; } = null!;
    public Role Role { get; set; } = null!;
}

public sealed class UserAuthMethod : AuditableEntity
{
    public Guid UserId { get; set; }
    public AuthProvider Provider { get; set; }
    public string ProviderSubject { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
    public DateTimeOffset? LinkedAtUtc { get; set; }
    public User User { get; set; } = null!;
}

public sealed class RefreshToken : AuditableEntity
{
    public Guid UserId { get; set; }
    public string TokenHash { get; set; } = string.Empty;
    public string DeviceId { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;
    public string UserAgent { get; set; } = string.Empty;
    public DateTimeOffset ExpiresAtUtc { get; set; }
    public DateTimeOffset? RevokedAtUtc { get; set; }
    public string? ReplacedByTokenHash { get; set; }
    public User User { get; set; } = null!;
}

public sealed class UserPreference : AuditableEntity
{
    public Guid UserId { get; set; }
    public bool HalalOnly { get; set; }
    public bool ShowAlcoholVenues { get; set; } = true;
    public bool NeedsPrayerRoom { get; set; }
    public decimal? DefaultBudgetMin { get; set; }
    public decimal? DefaultBudgetMax { get; set; }
    public string[] FavoriteCuisineCodes { get; set; } = Array.Empty<string>();
    public string[] DietaryTags { get; set; } = Array.Empty<string>();
    public User User { get; set; } = null!;
}

