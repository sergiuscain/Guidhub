using MediatR;

namespace Guidhub.Modules.Accounts.Application.Users.Queries.CheckUserRole;

public sealed record CheckUserRoleQuery(Guid UserId, string RoleName) : IRequest<bool>;
