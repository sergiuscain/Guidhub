using System.Security.Claims;
using Guidhub.Modules.Accounts.Application.Users.Commands.UpdateMyProfile;
using Guidhub.Modules.Accounts.Application.Users.Queries.GetMyProfile;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Guidhub.Modules.Accounts.Api;

public static class UserEndpoints
{
    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/users")
            .RequireAuthorization()
            .WithTags("Users");

        group.MapGet("/me", async (ClaimsPrincipal principal, IMediator mediator, CancellationToken ct) =>
        {
            var userId = GetUserId(principal);
            var result = await mediator.Send(new GetMyProfileQuery(userId), ct);
            return Results.Ok(result);
        });

        group.MapPut("/me", async (UpdateMyProfileCommand command, ClaimsPrincipal principal, IMediator mediator, CancellationToken ct) =>
        {
            var userId = GetUserId(principal);
            // Подменяем ID в команде на того, кто авторизован (защита от подмены)
            var safeCommand = command with { UserId = userId };

            await mediator.Send(safeCommand, ct);
            return Results.NoContent();
        });

        return app;
    }

    private static Guid GetUserId(ClaimsPrincipal principal)
    {
        var sub = principal.FindFirst("sub")?.Value ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.Parse(sub!);
    }
}
