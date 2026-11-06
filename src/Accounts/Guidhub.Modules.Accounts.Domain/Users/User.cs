using Guidhub.Shared.Primitives;

namespace Guidhub.Modules.Accounts.Domain.Users;

public sealed class User : AggregateRoot
{
    public long TelegramId { get; private set; }
    public string? TelegramUsername { get; private set; }
    public string Username { get; private set; } = default!;
    public string FirstName { get; private set; } = default!;
    public string? LastName { get; private set; }
    public string FullName { get; private set; } = default!;
    public string Phone { get; private set; } = default!;
    public bool IsProfilePublic { get; private set; } = true;
    public int CoinBalance { get; private set; }

    private User() { } // для EF

    public static User Create(long telegramId, string username, string firstName, string fullName, string phone)
    {
        return new User
        {
            Id = Guid.NewGuid(),
            TelegramId = telegramId,
            Username = username,
            FirstName = firstName,
            FullName = fullName,
            Phone = phone,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }
}
