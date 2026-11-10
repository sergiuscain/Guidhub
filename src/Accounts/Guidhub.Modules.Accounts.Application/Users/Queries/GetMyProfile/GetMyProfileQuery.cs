using MediatR;

namespace Guidhub.Modules.Accounts.Application.Users.Queries.GetMyProfile;

public sealed record GetMyProfileQuery(Guid UserId) : IRequest<UserProfileDto>;
