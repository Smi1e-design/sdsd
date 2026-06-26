using System.Security.Cryptography;
using Microsoft.Extensions.Caching.Distributed;
using Maza.Application.Abstractions.Auth;

namespace Maza.Infrastructure.Auth;

public sealed class OtpService(IDistributedCache cache) : IOtpService
{
    private const int CooldownSeconds = 60;

    public async Task<bool> CanRequestCodeAsync(string phoneNumber, CancellationToken cancellationToken)
        => await cache.GetStringAsync(GetCooldownKey(phoneNumber), cancellationToken) is null;

    public async Task<string> GenerateCodeAsync(string phoneNumber, CancellationToken cancellationToken)
    {
        var code = RandomNumberGenerator.GetInt32(100000, 999999).ToString();
        await cache.SetStringAsync(
            GetCodeKey(phoneNumber),
            code,
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
            },
            cancellationToken);

        await cache.SetStringAsync(
            GetCooldownKey(phoneNumber),
            "1",
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(CooldownSeconds)
            },
            cancellationToken);

        return code;
    }

    private static string GetCodeKey(string phoneNumber) => $"otp:code:{phoneNumber}";
    private static string GetCooldownKey(string phoneNumber) => $"otp:cooldown:{phoneNumber}";
}

