using FluentValidation;
using MediatR;
using Maza.Application.Abstractions.Auth;
using Maza.Application.Common.Models;

namespace Maza.Application.Features.Auth.Commands.RequestOtp;

public sealed record RequestOtpCommand(string PhoneNumber) : IRequest<OtpChallengeResponse>;

public sealed class RequestOtpCommandValidator : AbstractValidator<RequestOtpCommand>
{
    public RequestOtpCommandValidator()
    {
        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .MinimumLength(9)
            .MaximumLength(20);
    }
}

public sealed class RequestOtpCommandHandler(IOtpService otpService)
    : IRequestHandler<RequestOtpCommand, OtpChallengeResponse>
{
    public async Task<OtpChallengeResponse> Handle(RequestOtpCommand request, CancellationToken cancellationToken)
    {
        var canRequest = await otpService.CanRequestCodeAsync(request.PhoneNumber, cancellationToken);
        if (!canRequest)
        {
            throw new InvalidOperationException("OTP cooldown is active for this phone number.");
        }

        await otpService.GenerateCodeAsync(request.PhoneNumber, cancellationToken);

        return new OtpChallengeResponse(
            request.PhoneNumber,
            DateTimeOffset.UtcNow.AddMinutes(5),
            CooldownSeconds: 60);
    }
}

