namespace Guidhub.Modules.Accounts.Domain.Users;

public sealed class UserRole
{
    public Guid UserId { get; set; }
    public int RoleId { get; set; }
    public DateTime AssignedAt { get; set; }
}
