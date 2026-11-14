namespace Guidhub.Modules.Accounts.Application.Users.Queries.GetMyProfile;

public sealed record UserProfileDto(
    Guid Id,
    string Username,
    string FirstName,
    string? LastName,
    string? MiddleName,
    string FullName,
    string Phone,
    string? Email,
    string? PhotoUrl,
    DateOnly? DateOfBirth,
    string? BloodType,
    bool IsProfilePublic,
    List<string> Roles
);
