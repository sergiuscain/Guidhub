namespace Guidhub.Modules.Accounts.Application.Users.Queries.GetPublicProfile;

public sealed record PublicProfileDto(
    string Username,
    string FirstName,
    string? LastName,
    string FullName,
    string? PhotoUrl,
    string? Bio, // Для гида
    bool IsGuide // Флаг, чтобы фронт знал, показывать ли кнопки
);
