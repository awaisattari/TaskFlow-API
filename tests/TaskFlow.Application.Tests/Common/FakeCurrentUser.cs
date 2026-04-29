using TaskFlow.Application.Common.Interfaces;

namespace TaskFlow.Application.Tests.Common;

public class FakeCurrentUser(string userId = "user-1", string email = "test@example.com") : ICurrentUser
{
    public string? UserId { get; } = userId;
    public string? Email { get; } = email;
    public bool IsAuthenticated => true;
}
