namespace Maza.Application.Common.Models;

public sealed record AccessTokenResponse(
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAtUtc,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAtUtc);

public sealed record OtpChallengeResponse(
    string PhoneNumber,
    DateTimeOffset ExpiresAtUtc,
    int CooldownSeconds);

