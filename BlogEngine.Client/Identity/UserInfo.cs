using System.Security.Claims;

namespace BlogEngine.Client.Identity;

public sealed class UserInfo
{
    public required string UserId { get; init; }
    public required string Email { get; init; }
    public required IEnumerable<ClaimValue> Claims { get; init; }
}