using MediatR;

namespace Guidhub.Modules.Accounts.Application.Guides.Queries.GetPublicGuideProfile;

public sealed record GetPublicGuideProfileQuery(string Username)
    : IRequest<PublicGuideProfileDto?>;
