namespace Guidhub.Modules.Accounts.Application.Users.Children;

public sealed record UserChildDto(Guid Id, string FullName, DateOnly? DateOfBirth);
