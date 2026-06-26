using Maza.Domain.Common;
using Maza.Domain.Enums;

namespace Maza.Domain.Entities;

public sealed class Review : AuditableEntity
{
    public Guid VenueId { get; set; }
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public decimal FoodRating { get; set; }
    public decimal ServiceRating { get; set; }
    public decimal AtmosphereRating { get; set; }
    public decimal PriceRating { get; set; }
    public decimal CleanlinessRating { get; set; }
    public bool IsVerifiedVisit { get; set; }
    public bool ReceiptVerified { get; set; }
    public bool QrVerified { get; set; }
    public decimal FraudScore { get; set; }
    public string LanguageCode { get; set; } = "ru";
    public Venue Venue { get; set; } = null!;
    public User User { get; set; } = null!;
    public ICollection<ReviewMedia> Media { get; set; } = new List<ReviewMedia>();
    public ICollection<ReviewTag> Tags { get; set; } = new List<ReviewTag>();
}

public sealed class ReviewMedia : AuditableEntity
{
    public Guid ReviewId { get; set; }
    public MediaKind Kind { get; set; }
    public string Url { get; set; } = string.Empty;
}

public sealed class ReviewLike : AuditableEntity
{
    public Guid ReviewId { get; set; }
    public Guid UserId { get; set; }
}

public sealed class ReviewReply : AuditableEntity
{
    public Guid ReviewId { get; set; }
    public Guid UserId { get; set; }
    public string Text { get; set; } = string.Empty;
}

public sealed class ReviewReport : AuditableEntity
{
    public Guid ReviewId { get; set; }
    public Guid ReporterUserId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public ModerationStatus Status { get; set; }
}

public sealed class ReviewTag : AuditableEntity
{
    public Guid ReviewId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string NameRu { get; set; } = string.Empty;
    public string NameTg { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
}

public sealed class DishRating : AuditableEntity
{
    public Guid VenueId { get; set; }
    public Guid DishId { get; set; }
    public Guid UserId { get; set; }
    public decimal Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
}

public sealed class Favorite : AuditableEntity
{
    public Guid UserId { get; set; }
    public Guid VenueId { get; set; }
}

public sealed class Visit : AuditableEntity
{
    public Guid UserId { get; set; }
    public Guid VenueId { get; set; }
    public DateTimeOffset VisitedAtUtc { get; set; }
    public bool IsVerified { get; set; }
}

