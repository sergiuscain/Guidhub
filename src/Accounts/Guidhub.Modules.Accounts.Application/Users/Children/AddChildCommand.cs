using MediatR;

namespace Guidhub.Modules.Accounts.Application.Users.Children;

public sealed record AddChildCommand(Guid UserId, string FullName, DateOnly? DateOfBirth) : IRequest<Guid>;
