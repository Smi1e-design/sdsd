using System.Security.Claims;
using Maza.Application.Abstractions.Auth;
using Microsoft.AspNetCore.Http;

namespace Maza.Infrastructure.Auth;

public sealed class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public Guid? UserId
        => Guid.TryParse(
            httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var userId)
            ? userId
            : null;

    public string? PhoneNumber => httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.MobilePhone);

    public bool IsAuthenticated => httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated ?? false;
}

