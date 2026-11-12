namespace Guidhub.Modules.Accounts.Application.Users.Children;

public sealed record AddChildRequest(string FullName, DateOnly? DateOfBirth);
