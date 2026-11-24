using Guidhub.Modules.Accounts.Application.Guides.Commands.BecomeGuide;
using Guidhub.Modules.Accounts.Application.Guides.Commands.UpdateMyGuideProfile;
using Guidhub.Modules.Accounts.Application.Guides.Queries.GetMyGuideProfile;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace Guidhub.Modules.Accounts.Api;

public static class GuideEndpoints
{
    public static IEndpointRouteBuilder MapGuideEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/v1/guides")
            .RequireAuthorization("NotBlocked")
            .WithTags("Guides");

        group.MapPost("/become", async (BecomeGuideDto dto, ClaimsPrincipal principal, IMediator mediator, CancellationToken ct) =>
        {
            Guid userId = principal.GetUserId();

            BecomeGuideCommand command = new BecomeGuideCommand(userId, dto.Bio ?? string.Empty, dto.PaymentDetails ?? string.Empty);
            await mediator.Send(command, ct);

            return Results.Ok(new { message = "You are now a guide!" });
        })
        .WithSummary("Стать гидом")
        .WithDescription("Создает профиль гида и выдает соответствующую роль.");

        group.MapGet("/me", async (ClaimsPrincipal principal, IMediator mediator, CancellationToken ct) =>
        {
            Guid userId = principal.GetUserId();

            try
            {
                MyGuideProfileDto result = await mediator.Send(new GetMyGuideProfileQuery(userId), ct);
                return Results.Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return Results.NotFound(new { error = ex.Message });
            }
        })
        .WithSummary("Получить мой профиль гида")
        .WithDescription("Возвращает профиль текущего авторизованного гида (Bio, реквизиты, тариф, статус). 404, если у пользователя нет записи гида.");

        group.MapPut("/me", async (UpdateGuideProfileDto dto, ClaimsPrincipal principal, IMediator mediator, CancellationToken ct) =>
        {
            Guid userId = principal.GetUserId();

            const int minLength = 10;
            const int maxLength = 1000;

            string? bio = dto.Bio?.Trim();
            string? paymentDetails = dto.PaymentDetails?.Trim();

            if (bio is null || bio.Length < minLength || bio.Length > maxLength)
                return Results.BadRequest(new { error = $"Bio must be between {minLength} and {maxLength} characters." });

            if (paymentDetails is null || paymentDetails.Length < minLength || paymentDetails.Length > maxLength)
                return Results.BadRequest(new { error = $"PaymentDetails must be between {minLength} and {maxLength} characters." });

            try
            {
                UpdateMyGuideProfileCommand command = new UpdateMyGuideProfileCommand(userId, bio, paymentDetails);
                MyGuideProfileDto result = await mediator.Send(command, ct);
                return Results.Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return Results.NotFound(new { error = ex.Message });
            }
        })
        .WithSummary("Обновить мой профиль гида")
        .WithDescription("Обновляет Bio и реквизиты для перевода текущего авторизованного гида. Bio и PaymentDetails — от 10 до 1000 символов. 400 при невалидных полях, 404 если у пользователя нет записи гида.");

        return app;
    }
}
