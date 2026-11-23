using Guidhub.Modules.Slots.Application.Slots.Commands.CancelSlot;
using Guidhub.Modules.Slots.Application.Slots.Commands.CreateSlot;
using Guidhub.Modules.Slots.Application.Slots.Queries.GetMySlots;
using Guidhub.Modules.Slots.Application.Slots.Queries.GetPublicSlots;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace Guidhub.Modules.Slots.Api;

public static class SlotsEndpoints
{
    public static IEndpointRouteBuilder MapSlotsEndpoints(this IEndpointRouteBuilder app)
    {
        MapPublicEndpoints(app);
        MapSecuredEndpoints(app);
        return app;
    }

    private static void MapPublicEndpoints(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/v1/slots")
            .WithTags("Slots (Public)");

        group.MapGet("/events/{eventId:guid}", async (Guid eventId, IMediator mediator, CancellationToken ct) =>
        {
            List<PublicSlotDto> result = await mediator.Send(new GetPublicSlotsQuery(eventId), ct);
            return Results.Ok(result);
        })
        .WithSummary("Получить доступные слоты мероприятия")
        .WithDescription("Возвращает список активных слотов для указанного мероприятия (где есть свободные места).");
    }

    private static void MapSecuredEndpoints(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/v1/slots")
            .RequireAuthorization("NotBlocked")
            .WithTags("Slots (Guide)");

        group.MapGet("/events/my/{eventId:guid}", async (
            Guid eventId,
            ClaimsPrincipal principal,
            IMediator mediator,
            CancellationToken ct) =>
        {
            Guid guideId = GetUserId(principal);
            List<MySlotDto> result = await mediator.Send(new GetMySlotsQuery(eventId, guideId), ct);
            return Results.Ok(result);
        })
        .WithSummary("Получить все мои слоты для мероприятия")
        .WithDescription("Возвращает все слоты (включая отмененные) для указанного мероприятия. Доступно только владельцу.");

        group.MapPost("/events/{eventId:guid}", async (
            Guid eventId,
            CreateSlotRequest request,
            ClaimsPrincipal principal,
            IMediator mediator,
            CancellationToken ct) =>
        {
            Guid guideId = GetUserId(principal);
            CreateSlotCommand command = new CreateSlotCommand(guideId, eventId, request.StartsAt, request.Capacity);
            Guid slotId = await mediator.Send(command, ct);
            return Results.Ok(new { slotId });
        })
        .WithSummary("Создать слот для мероприятия")
        .WithDescription("Создает новое расписание (дату и время и количество мест) для мероприятия.");

        group.MapPost("/{slotId:guid}/cancel", async (
            Guid slotId,
            ClaimsPrincipal principal,
            IMediator mediator,
            CancellationToken ct) =>
        {
            Guid guideId = GetUserId(principal);
            await mediator.Send(new CancelSlotCommand(slotId, guideId), ct);
            return Results.NoContent();
        })
        .WithSummary("Отменить слот")
        .WithDescription("Помечает слот как отмененный. Все заявки на этот слот также отменяются.");
    }

    private static Guid GetUserId(ClaimsPrincipal principal)
    {
        string? userIdStr = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
                     ?? principal.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out Guid userId))
            throw new UnauthorizedAccessException("Invalid token.");

        return userId;
    }
}
