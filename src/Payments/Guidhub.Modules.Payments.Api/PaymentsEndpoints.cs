using Guidhub.Modules.Payments.Application.Payments.Commands.ConfirmPayment;
using Guidhub.Modules.Payments.Application.Payments.Commands.MarkPaymentAsPaid;
using Guidhub.Modules.Payments.Application.Payments.Commands.MarkPaymentAsRefunded;
using Guidhub.Modules.Payments.Domain.Payments;
using Guidhub.Shared.Extensions;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace Guidhub.Modules.Payments.Api;

public static class PaymentsEndpoints
{
    public static IEndpointRouteBuilder MapPaymentsEndpoints(this IEndpointRouteBuilder app)
    {
        // Группа для клиентов
        RouteGroupBuilder clientGroup = app.MapGroup("/api/v1/payments")
            .RequireAuthorization("NotBlocked")
            .WithTags("Payments (Client)");

        clientGroup.MapPost("/{paymentId:guid}/mark-paid", async (
            Guid paymentId,
            ClaimsPrincipal principal,
            IMediator mediator,
            CancellationToken ct) =>
        {
            Guid userId = principal.GetUserId();
            await mediator.Send(new MarkPaymentAsPaidCommand(paymentId, userId), ct);
            return Results.NoContent();
        })
        .WithSummary("Клиент: Я оплатил")
        .WithDescription("Клиент подтверждает, что перевел деньги по реквизитам гида.");

        clientGroup.MapPost("/{paymentId:guid}/mark-refunded", async (
            Guid paymentId,
            ClaimsPrincipal principal,
            IMediator mediator,
            CancellationToken ct) =>
                {
                    Guid userId = principal.GetUserId();

                    // Проверяем роль из токена
                    string? role = principal.FindFirst(ClaimTypes.Role)?.Value;

                    // Определяем, кто ставит отметку: клиент, админ или модератор
                    RefundedMarkedBy markedBy = RefundedMarkedBy.Client;
                    if (role == "Admin" || role == "Moderator")
                        markedBy = RefundedMarkedBy.Admin; // Или Moderator, если добавишь отдельный enum

                    await mediator.Send(new MarkPaymentAsRefundedCommand(paymentId, userId, markedBy), ct);
                    return Results.NoContent();
                })
        .WithSummary("Отметить возврат средств")
        .WithDescription("Клиент подтверждает, что получил возврат. Админ/Модератор могут сделать это принудительно при наличии доказательств (выписки из банка, скрины операций).");

        // Группа для гидов
        RouteGroupBuilder guideGroup = app.MapGroup("/api/v1/payments")
            .RequireAuthorization("NotBlocked")
            .WithTags("Payments (Guide)");

        guideGroup.MapPost("/{paymentId:guid}/confirm", async (
            Guid paymentId,
            ClaimsPrincipal principal,
            IMediator mediator,
            CancellationToken ct) =>
        {
            Guid guideId = principal.GetUserId();
            await mediator.Send(new ConfirmPaymentCommand(paymentId, guideId), ct);
            return Results.NoContent();
        })
        .WithSummary("Гид: Подтвердить получение денег")
        .WithDescription("Гид подтверждает, что деньги действительно пришли. Статус платежа становится Confirmed.");

        guideGroup.MapPost("/{paymentId:guid}/mark-refunded", async (
            Guid paymentId,
            ClaimsPrincipal principal,
            IMediator mediator,
            CancellationToken ct) =>
        {
            Guid userId = principal.GetUserId();
            await mediator.Send(new MarkPaymentAsRefundedCommand(paymentId, userId, RefundedMarkedBy.Guide), ct);
            return Results.NoContent();
        })
        .WithSummary("Гид: Отметить возврат средств")
        .WithDescription("Гид подтверждает, что вернул деньги клиенту. 403 если платёж не относится к брони гида.");

        return app;
    }
}
