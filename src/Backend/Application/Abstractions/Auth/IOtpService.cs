namespace Maza.Application.Abstractions.Auth;

public interface IOtpService
{
    Task<bool> CanRequestCodeAsync(string phoneNumber, CancellationToken cancellationToken);
    Task<string> GenerateCodeAsync(string phoneNumber, CancellationToken cancellationToken);
}

