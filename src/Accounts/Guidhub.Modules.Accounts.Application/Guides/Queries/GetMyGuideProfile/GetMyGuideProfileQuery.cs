using MediatR;

namespace Guidhub.Modules.Accounts.Application.Guides.Queries.GetMyGuideProfile;

public sealed record GetMyGuideProfileQuery(Guid UserId)
    : IRequest<MyGuideProfileDto>;
