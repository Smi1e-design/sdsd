using Maza.Application.Abstractions.Auth;
using Maza.Application.Features.Auth.Commands.RequestOtp;

namespace Maza.UnitTests.Application;

public sealed class RequestOtpCommandTests
{
    [Fact]
    public async Task RequestOtp_ReturnsChallenge_WhenCooldownAllows()
    {
        var handler = new RequestOtpCommandHandler(new StubOtpService());
        var response = await handler.Handle(new RequestOtpCommand("+992900000001"), CancellationToken.None);

        Assert.Equal("+992900000001", response.PhoneNumber);
        Assert.Equal(60, response.CooldownSeconds);
    }

    private sealed class StubOtpService : IOtpService
    {
        public Task<bool> CanRequestCodeAsync(string phoneNumber, CancellationToken cancellationToken) => Task.FromResult(true);

        public Task<string> GenerateCodeAsync(string phoneNumber, CancellationToken cancellationToken) => Task.FromResult("123456");
    }
}

