using MediatR;
using Microsoft.AspNetCore.Mvc;
using Maza.Application.Common.Models;
using Maza.Application.Features.Auth.Commands.RefreshSession;
using Maza.Application.Features.Auth.Commands.RequestOtp;

namespace Maza.API.Controllers.v1;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController(ISender sender) : ControllerBase
{
    [HttpPost("otp/request")]
    [ProducesResponseType(typeof(OtpChallengeResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<OtpChallengeResponse>> RequestOtp(
        [FromBody] RequestOtpCommand command,
        CancellationToken cancellationToken)
        => Ok(await sender.Send(command, cancellationToken));

    [HttpPost("refresh")]
    [ProducesResponseType(typeof(AccessTokenResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<AccessTokenResponse>> Refresh(
        [FromBody] RefreshSessionCommand command,
        CancellationToken cancellationToken)
        => Ok(await sender.Send(command, cancellationToken));
}

