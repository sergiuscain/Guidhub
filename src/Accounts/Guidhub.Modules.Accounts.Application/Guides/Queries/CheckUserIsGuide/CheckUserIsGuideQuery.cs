using MediatR;

namespace Guidhub.Modules.Accounts.Application.Guides.Queries.CheckUserIsGuide;

public sealed record CheckUserIsGuideQuery(Guid UserId) : IRequest<Unit>;
