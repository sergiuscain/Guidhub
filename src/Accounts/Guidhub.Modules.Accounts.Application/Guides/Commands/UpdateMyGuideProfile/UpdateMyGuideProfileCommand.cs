using Guidhub.Modules.Accounts.Application.Guides.Queries.GetMyGuideProfile;
using MediatR;

namespace Guidhub.Modules.Accounts.Application.Guides.Commands.UpdateMyGuideProfile;

public sealed record UpdateMyGuideProfileCommand(Guid UserId, string Bio, string PaymentDetails)
    : IRequest<MyGuideProfileDto>;
