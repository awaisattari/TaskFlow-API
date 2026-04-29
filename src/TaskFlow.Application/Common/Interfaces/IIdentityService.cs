namespace TaskFlow.Application.Common.Interfaces;

public record AuthResult(string UserId, string Email, string Token, DateTime ExpiresAt);

public interface IIdentityService
{
    Task<AuthResult> RegisterAsync(string email, string password, string? displayName, CancellationToken ct = default);
    Task<AuthResult> LoginAsync(string email, string password, CancellationToken ct = default);
}
