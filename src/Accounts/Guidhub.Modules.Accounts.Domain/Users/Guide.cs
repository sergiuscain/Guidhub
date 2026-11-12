using Guidhub.Shared.Primitives;

namespace Guidhub.Modules.Accounts.Domain.Guides;

public enum GuideStatus { Active, Suspended }
public enum SubscriptionTier { Free, Plus, Pro }

public sealed class Guide : AggregateRoot
{
    public Guid UserId { get; private set; }
    public string? Bio { get; private set; }
    public string PaymentDetails { get; private set; } = default!;
    public SubscriptionTier SubscriptionTier { get; private set; } = SubscriptionTier.Free;
    public GuideStatus Status { get; private set; } = GuideStatus.Active;
    public string? SuspendedReason { get; private set; }
    public DateTime? SuspendedAt { get; private set; }
    public Guid? SuspendedBy { get; private set; }

    private Guide() { }

    public static Guide Create(Guid userId, string paymentDetails)
    {
        return new Guide
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            PaymentDetails = paymentDetails,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }
    public void UpdateBio(string bio)
    {
        Bio = bio;
    }
}
