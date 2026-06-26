namespace Maza.Application.Common.Models;

public sealed record AssistantSuggestRequest(
    string Query,
    decimal? Budget,
    double? Latitude,
    double? Longitude,
    bool VoiceInput);

public sealed record AssistantRecommendationDto(
    Guid VenueId,
    string Name,
    string Reason,
    decimal Score);

public sealed record AssistantSuggestResponse(
    string Intent,
    IReadOnlyCollection<string> ExtractedFilters,
    IReadOnlyCollection<AssistantRecommendationDto> Recommendations);

