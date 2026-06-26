namespace Maza.Infrastructure.Configuration;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "maza-api";
    public string Audience { get; set; } = "maza-clients";
    public string SigningKey { get; set; } = "replace-this-with-a-longer-secret-key-at-least-32-characters";
    public int AccessTokenMinutes { get; set; } = 15;
    public int RefreshTokenDays { get; set; } = 30;
}

