using Microsoft.AspNetCore.Identity;
using TaskFlow.Application.Common.Interfaces;

namespace TaskFlow.Infrastructure.Identity;

public class IdentityService(
    UserManager<ApplicationUser> userManager,
    JwtTokenGenerator tokenGenerator) : IIdentityService
{
    public async Task<AuthResult> RegisterAsync(string email, string password, string? displayName, CancellationToken ct = default)
    {
        var existing = await userManager.FindByEmailAsync(email);
        if (existing is not null)
            throw new InvalidOperationException("An account with this email already exists.");

        var user = new ApplicationUser
        {
            Email = email,
            UserName = email,
            DisplayName = displayName
        };

        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Registration failed: {errors}");
        }

        var (token, expires) = tokenGenerator.Generate(user);
        return new AuthResult(user.Id, user.Email!, token, expires);
    }

    public async Task<AuthResult> LoginAsync(string email, string password, CancellationToken ct = default)
    {
        var user = await userManager.FindByEmailAsync(email)
            ?? throw new UnauthorizedAccessException("Invalid email or password.");

        if (!await userManager.CheckPasswordAsync(user, password))
            throw new UnauthorizedAccessException("Invalid email or password.");

        var (token, expires) = tokenGenerator.Generate(user);
        return new AuthResult(user.Id, user.Email!, token, expires);
    }
}
