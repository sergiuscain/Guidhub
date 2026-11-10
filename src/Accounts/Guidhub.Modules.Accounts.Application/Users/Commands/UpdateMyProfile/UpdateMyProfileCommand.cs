using MediatR;

namespace Guidhub.Modules.Accounts.Application.Users.Commands.UpdateMyProfile;

public sealed record UpdateMyProfileCommand(
    Guid UserId,
    string FirstName,
    string? LastName,
    string? MiddleName,
    string Phone,
    string? Email,
    DateOnly? DateOfBirth,
    string? BloodType,
    bool IsProfilePublic
) : IRequest<Unit>;
