using Maza.Domain.Common;

namespace Maza.Domain.Entities;

public sealed class Collection : AuditableEntity
{
    public Guid OwnerUserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsPublic { get; set; }
    public ICollection<CollectionItem> Items { get; set; } = new List<CollectionItem>();
}

public sealed class CollectionItem : AuditableEntity
{
    public Guid CollectionId { get; set; }
    public Guid VenueId { get; set; }
    public int SortOrder { get; set; }
}

public sealed class VotingRoom : AuditableEntity
{
    public Guid OwnerUserId { get; set; }
    public string AccessCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public DateTimeOffset ExpiresAtUtc { get; set; }
    public ICollection<VotingCandidate> Candidates { get; set; } = new List<VotingCandidate>();
}

public sealed class VotingCandidate : AuditableEntity
{
    public Guid VotingRoomId { get; set; }
    public Guid VenueId { get; set; }
    public int SortOrder { get; set; }
}

public sealed class Vote : AuditableEntity
{
    public Guid VotingRoomId { get; set; }
    public Guid VotingCandidateId { get; set; }
    public Guid UserId { get; set; }
    public bool IsLike { get; set; }
}

public sealed class Follow : AuditableEntity
{
    public Guid FollowerUserId { get; set; }
    public Guid FollowingUserId { get; set; }
}

public sealed class Badge : AuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string IconUrl { get; set; } = string.Empty;
}

public sealed class UserBadge : AuditableEntity
{
    public Guid UserId { get; set; }
    public Guid BadgeId { get; set; }
    public DateTimeOffset AwardedAtUtc { get; set; }
}

public sealed class GastroPassport : AuditableEntity
{
    public Guid UserId { get; set; }
    public int StampsCount { get; set; }
    public int CompletedRoutes { get; set; }
    public decimal CompletionPercent { get; set; }
}
