using Maza.Application.Common.Models;
using Maza.Domain.Entities;

namespace Maza.Application.Abstractions.Auth;

public interface IJwtTokenService
{
    AccessTokenResponse CreateTokens(User user);
}

