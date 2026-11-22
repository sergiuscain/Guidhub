using Guidhub.Modules.Slots.Application.Slots.Commands.CancelSlot;
using Guidhub.Modules.Slots.Application.Slots.Commands.CreateSlot;
using Guidhub.Modules.Slots.Application.Slots.Queries.GetMySlots;
using Guidhub.Modules.Slots.Application.Slots.Queries.GetPublicSlots;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;
using System.Security.Principal;

namespace Guidhub.Modules.Slots.Api;

public static class SlotsEndpoints
{
    public static IEndpointRouteBuilder MapSlotsEndpoints(this IEndpointRouteBuilder app)
    {
        MapPublicEndpoints(app);
        var group = app.MapGroup("/api/v1/slots")
            .RequireAuthorization()
            .WithTags("Slots (Guide)");

        group.MapPost("/events/{eventId:guid}", async (
            Guid eventId,
            CreateSlotRequest request,
            ClaimsPrincipal principal,
            IMediator mediator,
            CancellationToken ct) =>
        {
            var guideId = GetUserId(principal);
            var command = new CreateSlotCommand(guideId, eventId, request.StartsAt, request.Capacity);
            var slotId = await mediator.Send(command, ct);
            return Results.Ok(new { slotId });
        });

        group.MapPost("/{slotId:guid}/cancel", async (
            Guid slotId,
            ClaimsPrincipal principal,
            IMediator mediator,
            CancellationToken ct) =>
        {
            var guideId = GetUserId(principal);
            await mediator.Send(new CancelSlotCommand(slotId, guideId), ct);
            return Results.NoContent();
        });

        group.MapGet("/events/My/{eventId:guid}", async (
            Guid eventId,
            ClaimsPrincipal principal,
            IMediator mediator,
            CancellationToken ct) =>
        {
            var guidId = GetUserId(principal);
            var result = await mediator.Send(new GetMySlotsQuery(eventId, guidId), ct);
            return Results.Ok(result);
        });

        return app;
    }

    private static Guid GetUserId(ClaimsPrincipal principal)
    {
        var userIdStr = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
                     ?? principal.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
            throw new UnauthorizedAccessException("Invalid token.");

        return userId;
    }

    private static void MapPublicEndpoints(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/slots")
            .WithTags("Slots (Public)"); // Без RequireAuthorization!

        group.MapGet("/events/{eventId:guid}", async (Guid eventId, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(new GetPublicSlotsQuery(eventId), ct);
            return Results.Ok(result);
        });
    }
}

public sealed record CreateSlotRequest(DateTime StartsAt, int Capacity);
