using Guidhub.Modules.Bookings.Application.Bookings.Commands.ApproveBooking;
using Guidhub.Modules.Bookings.Application.Bookings.Commands.CancelBooking;
using Guidhub.Modules.Bookings.Application.Bookings.Commands.CreateBooking;
using Guidhub.Modules.Bookings.Application.Bookings.Commands.RejectBooking;
using Guidhub.Modules.Bookings.Application.Bookings.Queries.GetGuideBookings;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace Guidhub.Modules.Bookings.Api;

public static class BookingsEndpoints
{
    public static IEndpointRouteBuilder MapBookingsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/bookings")
            .RequireAuthorization()
            .WithTags("Bookings (Client)");

        group.MapPost("/", async (
            CreateBookingRequest request,
            ClaimsPrincipal principal,
            IMediator mediator,
            CancellationToken ct) =>
        {
            var clientUserId = GetUserId(principal);

            var command = new CreateBookingCommand(
                clientUserId,
                request.SlotId,
                request.EventId,
                request.GuideId,
                request.AdultsCount,
                request.ChildrenCount,
                request.Phone,
                request.Comment,
                request.Children,
                request.TotalPrice
            );

            var bookingId = await mediator.Send(command, ct);
            return Results.Ok(new { bookingId });
        });

        // Группа для гида
        var guideGroup = app.MapGroup("/api/v1/bookings")
            .RequireAuthorization()
            .WithTags("Bookings (Guide)");

        // Список всех входящих заявок гида
        guideGroup.MapGet("/guide", async (ClaimsPrincipal principal, IMediator mediator, CancellationToken ct) =>
        {
            var guideId = GetUserId(principal);
            var result = await mediator.Send(new GetGuideBookingsQuery(guideId), ct);
            return Results.Ok(result);
        });

        // Подтверждение
        guideGroup.MapPost("/{bookingId:guid}/approve", async (
            Guid bookingId,
            ClaimsPrincipal principal,
            IMediator mediator,
            CancellationToken ct) =>
        {
            var guideId = GetUserId(principal);
            await mediator.Send(new ApproveBookingCommand(bookingId, guideId), ct);
            return Results.NoContent();
        });

        // Отказ
        guideGroup.MapPost("/{bookingId:guid}/reject", async (
            Guid bookingId,
            RejectBookingRequest request,
            ClaimsPrincipal principal,
            IMediator mediator,
            CancellationToken ct) =>
        {
            var guideId = GetUserId(principal);
            await mediator.Send(new RejectBookingCommand(bookingId, guideId, request.Reason), ct);
            return Results.NoContent();
        });

        group.MapPost("/{bookingId:guid}/cancel", async (
            Guid bookingId,
            CancelBookingRequest request,
            ClaimsPrincipal principal,
            IMediator mediator,
            CancellationToken ct) =>
        {
            var userId = GetUserId(principal);

            // Проверяем роль из токена, чтобы понять, действует ли он как гид
            var role = principal.FindFirst(ClaimTypes.Role)?.Value;
            var isGuide = role == "Guide" || role == "Admin"; // Упрощенно, но работает

            await mediator.Send(new CancelBookingCommand(bookingId, userId), ct);
            return Results.NoContent();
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
}

public sealed record CreateBookingRequest(
    Guid SlotId,
    Guid EventId,
    Guid GuideId,
    int AdultsCount,
    int ChildrenCount,
    string Phone,
    string? Comment,
    List<ChildDto> Children,
    decimal TotalPrice
);

public sealed record RejectBookingRequest(string Reason);

public sealed record CancelBookingRequest(string? Reason); // Причину пока не используем, но оставим на будущее
