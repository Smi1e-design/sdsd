using MediatR;
using Maza.Application.Abstractions.Persistence;
using Maza.Application.Common.Models;
using Microsoft.EntityFrameworkCore;

namespace Maza.Application.Features.Auth.Commands.RefreshSession;

public sealed record RefreshSessionCommand(string RefreshToken) : IRequest<AccessTokenResponse>;

public sealed class RefreshSessionCommandHandler(
    IMazaDbContext dbContext,
    Abstractions.Auth.IJwtTokenService jwtTokenService)
    : IRequestHandler<RefreshSessionCommand, AccessTokenResponse>
{
    public async Task<AccessTokenResponse> Handle(RefreshSessionCommand request, CancellationToken cancellationToken)
    {
        var refreshToken = await dbContext.RefreshTokens
            .Include(x => x.User)
            .FirstOrDefaultAsync(
                x => x.TokenHash == request.RefreshToken && x.RevokedAtUtc == null,
                cancellationToken);

        if (refreshToken is null || refreshToken.ExpiresAtUtc <= DateTimeOffset.UtcNow)
        {
            throw new UnauthorizedAccessException("Refresh token is invalid or expired.");
        }

        refreshToken.RevokedAtUtc = DateTimeOffset.UtcNow;
        refreshToken.ReplacedByTokenHash = Guid.NewGuid().ToString("N");
        await dbContext.SaveChangesAsync(cancellationToken);

        return jwtTokenService.CreateTokens(refreshToken.User);
    }
}

