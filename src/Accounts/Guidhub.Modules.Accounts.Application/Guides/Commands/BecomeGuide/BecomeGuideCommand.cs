using MediatR;

namespace Guidhub.Modules.Accounts.Application.Guides.Commands.BecomeGuide;

public sealed record BecomeGuideCommand(
    Guid UserId,
    string Bio,
    string PaymentDetails
) : IRequest<Unit>;
