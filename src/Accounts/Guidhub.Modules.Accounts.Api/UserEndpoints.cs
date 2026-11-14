using Guidhub.Modules.Accounts.Application.Users.Children;
using Guidhub.Modules.Accounts.Application.Users.Commands.DeleteMyProfile;
using Guidhub.Modules.Accounts.Application.Users.Commands.TogglePrivacy;
using Guidhub.Modules.Accounts.Application.Users.Commands.UpdateMyProfile;
using Guidhub.Modules.Accounts.Application.Users.Queries.GetMyProfile;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace Guidhub.Modules.Accounts.Api;

public static class UserEndpoints
{
    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/v1/users")
            .RequireAuthorization()
            .WithTags("Users");

        group.MapGet("/me", async (ClaimsPrincipal principal, IMediator mediator, CancellationToken ct) =>
        {
            Guid userId = GetUserId(principal);
            UserProfileDto result = await mediator.Send(new GetMyProfileQuery(userId), ct);
            return Results.Ok(result);
        });

        group.MapPut("/me", async (UpdateMyProfileCommand command, ClaimsPrincipal principal, IMediator mediator, CancellationToken ct) =>
        {
            Guid userId = GetUserId(principal);
            // Подменяем ID в команде на того, кто авторизован (защита от подмены)
            UpdateMyProfileCommand safeCommand = command with { UserId = userId };

            await mediator.Send(safeCommand, ct);
            return Results.NoContent();
        });

        group.MapDelete("/me", async (ClaimsPrincipal principal, IMediator mediator, HttpContext http, CancellationToken ct) =>
        {
            Guid userId = GetUserId(principal);
            await mediator.Send(new DeleteMyProfileCommand(userId), ct);

            // Удаляем куку, чтобы пользователь сразу разлогинился
            http.Response.Cookies.Delete("guidhub_auth");

            return Results.NoContent();
        });
        group.MapPatch("/me/privacy", async (TogglePrivacyRequest request, ClaimsPrincipal principal, IMediator mediator, CancellationToken ct) =>
        {
            Guid userId = GetUserId(principal);
            await mediator.Send(new TogglePrivacyCommand(userId, request.IsPublic), ct);
            return Results.NoContent();
        });


        RouteGroupBuilder childrenGroup = group.MapGroup("/me/children");

        childrenGroup.MapGet("/", async (ClaimsPrincipal principal, IMediator mediator, CancellationToken ct) =>
        {
            Guid userId = GetUserId(principal);
            return Results.Ok(await mediator.Send(new GetMyChildrenQuery(userId), ct));
        });

        childrenGroup.MapPost("/", async (AddChildRequest request, ClaimsPrincipal principal, IMediator mediator, CancellationToken ct) =>
        {
            Guid userId = GetUserId(principal);
            AddChildCommand command = new AddChildCommand(userId, request.FullName, request.DateOfBirth);
            Guid childId = await mediator.Send(command, ct);
            return Results.Ok(new { childId });
        });

        childrenGroup.MapDelete("/{childId:guid}", async (Guid childId, ClaimsPrincipal principal, IMediator mediator, CancellationToken ct) =>
        {
            Guid userId = GetUserId(principal);
            await mediator.Send(new RemoveChildCommand(userId, childId), ct);
            return Results.NoContent();
        });

        return app;
    }

    private static Guid GetUserId(ClaimsPrincipal principal)
    {
        string? sub = principal.FindFirst("sub")?.Value ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.Parse(sub!);
    }
}
