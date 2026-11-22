using Guidhub.Modules.Accounts.Application.Users.Commands.BlockUser;
using Guidhub.Modules.Accounts.Application.Users.Queries.GetUserRoles;
using Guidhub.Modules.Admin.Application.Common;
using Guidhub.Modules.Admin.Domain.Audit;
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
        var group = app.MapGroup("/api/v1/admin")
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
            var adminId = GetUserId(principal);

            var targetRoles = await mediator.Send(new GetUserRolesQuery(userId), ct);

            var actorRoles = principal.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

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
            var adminId = GetUserId(principal);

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

        return app;
    }

    private static Guid GetUserId(ClaimsPrincipal principal)
    {
        var sub = principal.FindFirst("sub")?.Value ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.Parse(sub!);
    }
}

public sealed record BlockUserRequest(string Reason);
