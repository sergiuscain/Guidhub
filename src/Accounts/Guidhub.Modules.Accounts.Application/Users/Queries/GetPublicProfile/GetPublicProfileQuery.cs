using MediatR;

namespace Guidhub.Modules.Accounts.Application.Users.Queries.GetPublicProfile;

public sealed record GetPublicProfileQuery(string Username) : IRequest<PublicProfileDto>;
