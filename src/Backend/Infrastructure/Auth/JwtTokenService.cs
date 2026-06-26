using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Maza.Application.Abstractions.Auth;
using Maza.Application.Common.Models;
using Maza.Domain.Entities;
using Maza.Infrastructure.Configuration;

namespace Maza.Infrastructure.Auth;

public sealed class JwtTokenService(IOptions<JwtOptions> options) : IJwtTokenService
{
    private readonly JwtOptions _options = options.Value;

    public AccessTokenResponse CreateTokens(User user)
    {
        var accessTokenExpiresAt = DateTimeOffset.UtcNow.AddMinutes(_options.AccessTokenMinutes);
        var refreshTokenExpiresAt = DateTimeOffset.UtcNow.AddDays(_options.RefreshTokenDays);
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SigningKey));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.MobilePhone, user.PhoneNumber),
            new Claim(ClaimTypes.Name, user.DisplayName)
        };

        var jwt = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            expires: accessTokenExpiresAt.UtcDateTime,
            signingCredentials: credentials);

        return new AccessTokenResponse(
            new JwtSecurityTokenHandler().WriteToken(jwt),
            accessTokenExpiresAt,
            Convert.ToHexString(RandomNumberGenerator.GetBytes(32)),
            refreshTokenExpiresAt);
    }
}

