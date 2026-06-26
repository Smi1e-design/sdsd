namespace Maza.Application.Common.Models;

public sealed record ReviewAttachmentDto(string Url, string Kind);

public sealed record ReviewDto(
    Guid VenueId,
    Guid UserId,
    string Title,
    string Text,
    decimal FoodRating,
    decimal ServiceRating,
    decimal AtmosphereRating,
    decimal PriceRating,
    decimal CleanlinessRating,
    IReadOnlyCollection<string> Tags,
    IReadOnlyCollection<ReviewAttachmentDto> Attachments);

