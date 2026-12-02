using MediatR;

namespace Guidhub.Shared.Contracts.Accounts;

public sealed record GetUserIdsByRoleQuery(string RoleName) : IRequest<List<Guid>>;
