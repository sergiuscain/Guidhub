using MediatR;

namespace Guidhub.Modules.Accounts.Application.Users.Queries.GetUserStatus;

public sealed record UserStatusDto(string Status, string? BlockReason);

public sealed record GetUserStatusQuery(Guid UserId) : IRequest<UserStatusDto>;
