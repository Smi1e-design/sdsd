namespace Maza.Domain.Enums;

public enum PlatformRole
{
    Guest = 0,
    User = 1,
    Expert = 2,
    VenueManager = 3,
    Moderator = 4,
    ContentManager = 5,
    Admin = 6,
    SuperAdmin = 7
}

public enum AuthProvider
{
    PhoneOtp = 0,
    Google = 1,
    Apple = 2,
    Telegram = 3
}

public enum VenueKind
{
    Restaurant = 0,
    Choykhona = 1,
    Toykhona = 2,
    Cafe = 3,
    Bakery = 4,
    RecreationZone = 5,
    Delivery = 6
}

public enum VenueVerificationStatus
{
    Draft = 0,
    Pending = 1,
    Verified = 2,
    Rejected = 3,
    Suspended = 4
}

public enum BookingStatus
{
    Pending = 0,
    Confirmed = 1,
    Seated = 2,
    Completed = 3,
    Cancelled = 4,
    NoShow = 5
}

public enum BanquetRequestStatus
{
    Draft = 0,
    Submitted = 1,
    Quoted = 2,
    Accepted = 3,
    Rejected = 4,
    Cancelled = 5
}

public enum OrderStatus
{
    Pending = 0,
    Accepted = 1,
    Preparing = 2,
    Delivering = 3,
    Delivered = 4,
    Cancelled = 5
}

public enum PaymentStatus
{
    Pending = 0,
    Authorized = 1,
    Paid = 2,
    Failed = 3,
    Refunded = 4
}

public enum MediaKind
{
    Image = 0,
    Video = 1,
    Voice = 2,
    Document = 3
}

public enum ModerationStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2,
    Escalated = 3
}

public enum NotificationChannel
{
    Push = 0,
    Sms = 1,
    Email = 2,
    InApp = 3,
    Telegram = 4
}

