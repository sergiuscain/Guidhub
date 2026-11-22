using Guidhub.Shared.Primitives;

namespace Guidhub.Modules.Accounts.Domain.Users;

public enum UserStatus { Active, Deactivated, PendingDeletion, Blocked }
public enum DeletionInitiator { Self, Admin, Moderator }

public sealed class User : AggregateRoot
{
    public long TelegramId { get; private set; }
    public string? TelegramUsername { get; private set; }
    public string Username { get; private set; } = default!;
    public string FirstName { get; private set; } = default!;
    public string? LastName { get; private set; }
    public string? MiddleName { get; private set; }
    public string FullName { get; private set; } = default!;
    public string Phone { get; private set; } = default!;
    public string? Email { get; private set; }
    public string? PhotoUrl { get; private set; }
    public DateOnly? DateOfBirth { get; private set; }
    public string? BloodType { get; private set; }
    public string? EmergencyContacts { get; private set; } // jsonb
    public bool IsProfilePublic { get; private set; } = true;
    public UserStatus Status { get; private set; } = UserStatus.Active;
    public string? BlockReason { get; private set; }
    public DateTime? BlockedAt { get; private set; }
    public Guid? BlockedBy { get; private set; }
    public int CoinBalance { get; private set; }
    public DateTime? DeletedAt { get; private set; }
    public DeletionInitiator? DeletionInitiator { get; private set; }

    private User() { }

    public static User Create(long telegramId, string telegramUsername, string username, string firstName, string fullName, string phone)
    {
        return new User
        {
            Id = Guid.NewGuid(),
            TelegramId = telegramId,
            TelegramUsername = telegramUsername,
            Username = username,
            FirstName = firstName,
            FullName = fullName,
            Phone = phone,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }
    public void UpdateProfile(
    string firstName,
    string? lastName,
    string? middleName,
    string phone,
    string? email,
    DateOnly? dateOfBirth,
    string? bloodType,
    bool isProfilePublic)
    {
        FirstName = firstName;
        LastName = lastName;
        MiddleName = middleName;
        FullName = $"{lastName} {firstName} {middleName}".Trim();
        if (string.IsNullOrWhiteSpace(FullName)) FullName = firstName; // fallback

        Phone = phone;
        Email = email;
        DateOfBirth = dateOfBirth;
        BloodType = bloodType;
        IsProfilePublic = isProfilePublic;
        UpdatedAt = DateTime.UtcNow;
    }
    public void SoftDelete(DeletionInitiator initiator)
    {
        if (Status == UserStatus.PendingDeletion)
            return;

        Status = UserStatus.PendingDeletion;
        DeletedAt = DateTime.UtcNow;
        DeletionInitiator = initiator;
        UpdatedAt = DateTime.UtcNow;
    }
    public void SetPrivacy(bool isPublic)
    {
        IsProfilePublic = isPublic;
        UpdatedAt = DateTime.UtcNow;
    }
    public void Block(string reason, Guid adminId)
    {
        Status = UserStatus.Blocked;
        BlockReason = reason;
        BlockedAt = DateTime.UtcNow;
        BlockedBy = adminId;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Unblock()
    {
        Status = UserStatus.Active;
        BlockReason = null;
        BlockedAt = null;
        BlockedBy = null;
        UpdatedAt = DateTime.UtcNow;
    }
}
