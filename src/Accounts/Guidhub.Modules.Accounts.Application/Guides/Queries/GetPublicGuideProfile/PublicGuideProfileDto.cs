namespace Guidhub.Modules.Accounts.Application.Guides.Queries.GetPublicGuideProfile;

public sealed record PublicGuideProfileDto(
    Guid Id,
    string Username,
    string FullName,
    string? Bio,
    string PaymentDetails,
    string SubscriptionTier);
