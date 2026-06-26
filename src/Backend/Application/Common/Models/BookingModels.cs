namespace Maza.Application.Common.Models;

public sealed record BookingRequestDto(
    Guid VenueId,
    DateTimeOffset BookingAtUtc,
    int PartySize,
    string ContactName,
    string ContactPhone,
    string? SpecialRequest);

public sealed record BookingResponseDto(
    Guid BookingId,
    string Status,
    DateTimeOffset BookingAtUtc);

