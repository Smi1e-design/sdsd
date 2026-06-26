using Maza.Domain.Common;
using Maza.Domain.Enums;

namespace Maza.Domain.Entities;

public sealed class Booking : AuditableEntity
{
    public Guid VenueId { get; set; }
    public Guid UserId { get; set; }
    public DateTimeOffset BookingAtUtc { get; set; }
    public int PartySize { get; set; }
    public BookingStatus Status { get; set; }
    public string ContactName { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string? SpecialRequest { get; set; }
}

public sealed class BanquetRequest : AuditableEntity
{
    public Guid VenueId { get; set; }
    public Guid UserId { get; set; }
    public DateOnly EventDate { get; set; }
    public int GuestsCount { get; set; }
    public decimal Budget { get; set; }
    public bool NeedsMusicians { get; set; }
    public bool NeedsDecor { get; set; }
    public bool NeedsTamada { get; set; }
    public bool NeedsParking { get; set; }
    public BanquetRequestStatus Status { get; set; }
}

public sealed class Order : AuditableEntity
{
    public Guid VenueId { get; set; }
    public Guid UserId { get; set; }
    public string DeliveryAddressJson { get; set; } = string.Empty;
    public OrderStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "TJS";
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}

public sealed class OrderItem : AuditableEntity
{
    public Guid OrderId { get; set; }
    public Guid MenuItemId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
}

public sealed class Promotion : AuditableEntity
{
    public Guid VenueId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTimeOffset StartsAtUtc { get; set; }
    public DateTimeOffset EndsAtUtc { get; set; }
    public bool IsPublished { get; set; }
}

public sealed class PromoCode : AuditableEntity
{
    public Guid PromotionId { get; set; }
    public string Code { get; set; } = string.Empty;
    public decimal DiscountAmount { get; set; }
    public decimal? DiscountPercent { get; set; }
    public int MaxUses { get; set; }
    public int UsedCount { get; set; }
}

public sealed class LoyaltyAccount : AuditableEntity
{
    public Guid UserId { get; set; }
    public decimal BalancePoints { get; set; }
    public decimal LifetimePoints { get; set; }
    public decimal CashbackRate { get; set; }
}

public sealed class PointTransaction : AuditableEntity
{
    public Guid LoyaltyAccountId { get; set; }
    public decimal Amount { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public sealed class GiftCertificate : AuditableEntity
{
    public Guid VenueId { get; set; }
    public Guid PurchasedByUserId { get; set; }
    public Guid? RedeemedByUserId { get; set; }
    public string Code { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTimeOffset ExpiresAtUtc { get; set; }
}

public sealed class Subscription : AuditableEntity
{
    public Guid UserId { get; set; }
    public Guid? VenueId { get; set; }
    public string PlanCode { get; set; } = string.Empty;
    public DateTimeOffset StartsAtUtc { get; set; }
    public DateTimeOffset EndsAtUtc { get; set; }
    public bool AutoRenew { get; set; }
}

public sealed class PromotionCampaign : AuditableEntity
{
    public Guid VenueId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Budget { get; set; }
    public DateTimeOffset StartsAtUtc { get; set; }
    public DateTimeOffset EndsAtUtc { get; set; }
    public string Goal { get; set; } = string.Empty;
}

public sealed class Payment : AuditableEntity
{
    public Guid UserId { get; set; }
    public Guid? BookingId { get; set; }
    public Guid? OrderId { get; set; }
    public Guid? BanquetRequestId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "TJS";
    public string Provider { get; set; } = string.Empty;
    public string ProviderReference { get; set; } = string.Empty;
    public PaymentStatus Status { get; set; }
}

