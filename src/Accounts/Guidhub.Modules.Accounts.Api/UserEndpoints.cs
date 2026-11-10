using System.Security.Claims;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Guidhub.Modules.Accounts.Api;

public static class UserEndpoints
{
    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        // .RequireAuthorization() означает, что без валидной куки вернется 401 Unauthorized
        app.MapGet("/api/v1/users/me", (ClaimsPrincipal user) =>
        {
            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                         ?? user.FindFirst("sub")?.Value;
            var username = user.Identity?.Name;
            var role = user.FindFirst(ClaimTypes.Role)?.Value;

            return Results.Ok(new { userId, username, role, message = "You are authorized!" });
        }).RequireAuthorization();

        return app;
    }
}
