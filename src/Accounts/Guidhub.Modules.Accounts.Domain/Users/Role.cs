namespace Guidhub.Modules.Accounts.Domain.Users;

public sealed class Role
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string DisplayName { get; set; } = default!;
}
