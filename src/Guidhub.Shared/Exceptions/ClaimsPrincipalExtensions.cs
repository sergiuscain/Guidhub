using System.Security.Claims;

namespace Guidhub.Shared.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal principal)
    {
        string? sub = principal.FindFirst("sub")?.Value
                   ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(sub) || !Guid.TryParse(sub, out Guid userId))
            throw new UnauthorizedAccessException("User id claim is missing or invalid.");

        return userId;
    }
}
