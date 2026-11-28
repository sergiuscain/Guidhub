using Guidhub.Modules.Accounts.Application.Users.Commands.BlockUser;
using Guidhub.Modules.Accounts.Application.Users.Queries.GetUserRoles;
using Guidhub.Modules.Admin.Application.Common;
using Guidhub.Modules.Admin.Domain.Audit;
using Guidhub.Modules.Geography.Application.Commands.CreateCity;
using Guidhub.Modules.Geography.Application.Commands.CreateCountry;
using Guidhub.Modules.Geography.Application.Commands.CreateLocation;
using Guidhub.Modules.Geography.Application.Commands.CreateRegion;
using Guidhub.Modules.Geography.Application.Commands.ReviewChangeRequest;
using Guidhub.Modules.Geography.Application.Queries.GetChangeRequests;
using Guidhub.Shared.Extensions;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace Guidhub.Modules.Admin.Api;

public static class AdminEndpoints
{
    public static IEndpointRouteBuilder MapAdminEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/v1/admin")
            .RequireAuthorization(policy => policy.RequireRole("Admin", "Moderator"))
            .WithTags("Admin");

        group.MapPost("/users/{userId:guid}/block", async (
            Guid userId,
            BlockUserRequest request,
            ClaimsPrincipal principal,
            IMediator mediator,
            IAdminDbContext adminDb,
            CancellationToken ct) =>
        {
            Guid adminId = principal.GetUserId();

            List<string> targetRoles = await mediator.Send(new GetUserRolesQuery(userId), ct);

            List<string> actorRoles = principal.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

            if (actorRoles.Contains("Moderator") && !actorRoles.Contains("Admin"))
            {
                // Если он модератор, но не админ — проверяем цель
                if (targetRoles.Contains("Admin") || targetRoles.Contains("Moderator"))
                {
                    return Results.Forbid();
                }
            }

            await mediator.Send(new BlockUserCommand(userId, adminId, request.Reason), ct);

            adminDb.AuditLogs.Add(new AuditLog
            {
                Id = Guid.NewGuid(),
                ActorUserId = adminId,
                Action = "BlockUser",
                EntityType = "User",
                EntityId = userId,
                Payload = System.Text.Json.JsonSerializer.Serialize(new { Reason = request.Reason }),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
            await adminDb.SaveChangesAsync(ct);

            return Results.NoContent();
        })
        .WithSummary("Заблокировать пользователя")
        .WithDescription("Блокирует доступ пользователю с указанием причины.");

        group.MapPost("/users/{userId:guid}/unblock", async (
            Guid userId,
            ClaimsPrincipal principal,
            IMediator mediator,
            IAdminDbContext adminDb,
            CancellationToken ct) =>
        {
            Guid adminId = principal.GetUserId();

            await mediator.Send(new UnblockUserCommand(userId), ct);

            adminDb.AuditLogs.Add(new AuditLog
            {
                Id = Guid.NewGuid(),
                ActorUserId = adminId,
                Action = "UnblockUser",
                EntityType = "User",
                EntityId = userId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
            await adminDb.SaveChangesAsync(ct);

            return Results.NoContent();
        })
        .WithSummary("Разблокировать пользователя");

        group.MapGet("/geography-requests", async (IMediator mediator, CancellationToken ct) =>
        {
            List<ChangeRequestDto> result = await mediator.Send(new GetChangeRequestsQuery(), ct);
            return Results.Ok(result);
        })
.WithSummary("Список заявок на географию")
.WithDescription("Показывает все заявки от гидов на добавление стран/городов.");

        // 2. Рассмотреть заявку (одобрить/отклонить)
        group.MapPost("/geography-requests/{requestId:guid}/review", async (
            Guid requestId,
            ReviewRequestDto request,
            ClaimsPrincipal principal,
            IMediator mediator,
            IAdminDbContext adminDb,
            CancellationToken ct) =>
        {
            Guid adminId = principal.GetUserId();

            await mediator.Send(new ReviewChangeRequestCommand(requestId, adminId, request.IsApproved, request.Comment), ct);

            // Пишем аудит
            adminDb.AuditLogs.Add(new AuditLog
            {
                Id = Guid.NewGuid(),
                ActorUserId = adminId,
                Action = request.IsApproved ? "ApproveGeographyRequest" : "RejectGeographyRequest",
                EntityType = "GeographyChangeRequest",
                EntityId = requestId,
                Payload = System.Text.Json.JsonSerializer.Serialize(new { Comment = request.Comment }),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
            await adminDb.SaveChangesAsync(ct);

            return Results.NoContent();
        })
        .WithSummary("Рассмотреть заявку на географию");

        group.MapPost("/countries", async (CreateCountryRequest request, IMediator mediator, CancellationToken ct) =>
        {
            CreateCountryCommand command = new CreateCountryCommand(request.Name ?? string.Empty, request.Code ?? string.Empty);
            Guid countryId = await mediator.Send(command, ct);

            return Results.Ok(new { countryId });
        })
        .WithSummary("Создать страну")
        .WithDescription("Создает страну вручную (Admin/Moderator). Name до 128 символов, Code — ISO 3166-1 alpha-2 (2 символа, уникальный). 400 при невалидных полях, 409 если код уже существует.");

        group.MapPost("/regions", async (CreateRegionRequest request, IMediator mediator, CancellationToken ct) =>
        {
            CreateRegionCommand command = new CreateRegionCommand(request.CountryId, request.Name ?? string.Empty);
            Guid regionId = await mediator.Send(command, ct);

            return Results.Ok(new { regionId });
        })
        .WithSummary("Создать регион")
        .WithDescription("Создает регион вручную (Admin/Moderator). Name от 2 до 128 символов, уникален в рамках страны. 400 при невалидных полях, 404 если страна не найдена, 409 если регион с таким названием уже есть в стране.");


        group.MapPost("/cities", async (CreateCityRequest request, IMediator mediator, CancellationToken ct) =>
        {
            CreateCityCommand command = new CreateCityCommand(request.RegionId, request.Name ?? string.Empty);
            Guid cityId = await mediator.Send(command, ct);

            return Results.Ok(new { cityId });
        })
        .WithSummary("Создать город")
        .WithDescription("Создает город вручную (Admin/Moderator). Name от 2 до 128 символов, уникален в рамках региона. 400 при невалидных полях, 404 если регион не найден или неактивен, 409 если город с таким названием уже есть в регионе.");

        group.MapPost("/locations", async (CreateLocationRequest request, ClaimsPrincipal principal, IMediator mediator, CancellationToken ct) =>
        {
            Guid userId = principal.GetUserId();

            CreateLocationCommand command = new CreateLocationCommand(userId, request.CityId, request.Name ?? string.Empty, request.Description);
            Guid locationId = await mediator.Send(command, ct);

            return Results.Ok(new { locationId });
        })
        .WithSummary("Создать локацию (админ)")
        .WithDescription("Создает локацию вручную (Admin/Moderator). Name от 5 до 25 символов, Description до 2000 символов (опционально). 400 при невалидных полях, 404 если город не найден или неактивен, 409 если локация с таким названием уже есть в городе.");


        return app;
    }
}

public sealed record BlockUserRequest(string Reason);
public sealed record ReviewRequestDto(bool IsApproved, string? Comment);
public sealed record CreateRegionRequest(Guid CountryId, string? Name);
public sealed record CreateCityRequest(Guid RegionId, string? Name);
public sealed record CreateLocationRequest(Guid CityId, string? Name, string? Description);
public sealed record CreateCountryRequest(string? Name, string? Code);

