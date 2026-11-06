using Guidhub.Shared.Primitives;

namespace Guidhub.Modules.Accounts.Domain.Users;

public sealed class UserChild : Entity
{
    public Guid UserId { get; private set; }
    public string FullName { get; private set; } = default!;
    public DateOnly? DateOfBirth { get; private set; }

    private UserChild() { }

    public static UserChild Create(Guid userId, string fullName, DateOnly? dateOfBirth)
    {
        return new UserChild
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            FullName = fullName,
            DateOfBirth = dateOfBirth,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }
}
