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
            .RequireAuthorization("NotBlocked")
            .WithTags("Users");

        group.MapGet("/me", async (ClaimsPrincipal principal, IMediator mediator, CancellationToken ct) =>
        {
            Guid userId = GetUserId(principal);
            UserProfileDto result = await mediator.Send(new GetMyProfileQuery(userId), ct);
            return Results.Ok(result);
        })
        .WithSummary("Получить мой профиль")
        .WithDescription("Возвращает данные текущего авторизованного пользователя.");

        group.MapPut("/me", async (UpdateMyProfileCommand command, ClaimsPrincipal principal, IMediator mediator, CancellationToken ct) =>
        {
            Guid userId = GetUserId(principal);
            UpdateMyProfileCommand safeCommand = command with { UserId = userId };
            await mediator.Send(safeCommand, ct);
            return Results.NoContent();
        })
        .WithSummary("Обновить мой профиль")
        .WithDescription("Обновляет ФИО, телефон, email, группу крови и настройки приватности.");

        group.MapDelete("/me", async (ClaimsPrincipal principal, IMediator mediator, HttpContext http, CancellationToken ct) =>
        {
            Guid userId = GetUserId(principal);
            await mediator.Send(new DeleteMyProfileCommand(userId), ct);
            http.Response.Cookies.Delete("guidhub_auth");
            return Results.NoContent();
        })
        .WithSummary("Удалить мой аккаунт")
        .WithDescription("Мягкое удаление (Soft-delete). Пользователь разлогинивается. Физическое удаление произойдет через 30 дней.");

        group.MapPatch("/me/privacy", async (TogglePrivacyRequest request, ClaimsPrincipal principal, IMediator mediator, CancellationToken ct) =>
        {
            Guid userId = GetUserId(principal);
            await mediator.Send(new TogglePrivacyCommand(userId, request.IsPublic), ct);
            return Results.NoContent();
        })
        .WithSummary("Переключить приватность профиля")
        .WithDescription("Скрывает или показывает профиль в публичном доступе.");

        RouteGroupBuilder childrenGroup = group.MapGroup("/me/children");

        childrenGroup.MapGet("/", async (ClaimsPrincipal principal, IMediator mediator, CancellationToken ct) =>
        {
            Guid userId = GetUserId(principal);
            return Results.Ok(await mediator.Send(new GetMyChildrenQuery(userId), ct));
        })
        .WithSummary("Получить список моих детей")
        .WithDescription("Возвращает сохраненных в профиле детей.");

        childrenGroup.MapPost("/", async (AddChildRequest request, ClaimsPrincipal principal, IMediator mediator, CancellationToken ct) =>
        {
            Guid userId = GetUserId(principal);
            AddChildCommand command = new AddChildCommand(userId, request.FullName, request.DateOfBirth);
            Guid childId = await mediator.Send(command, ct);
            return Results.Ok(new { childId });
        })
        .WithSummary("Добавить ребенка")
        .WithDescription("Сохраняет данные ребенка в профиль для быстрого заполнения заявок.");

        childrenGroup.MapDelete("/{childId:guid}", async (Guid childId, ClaimsPrincipal principal, IMediator mediator, CancellationToken ct) =>
        {
            Guid userId = GetUserId(principal);
            await mediator.Send(new RemoveChildCommand(userId, childId), ct);
            return Results.NoContent();
        })
        .WithSummary("Удалить ребенка")
        .WithDescription("Удаляет данные ребенка из профиля.");

        return app;
    }

    private static Guid GetUserId(ClaimsPrincipal principal)
    {
        string? sub = principal.FindFirst("sub")?.Value ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.Parse(sub!);
    }
}
