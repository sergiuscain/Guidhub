namespace Guidhub.Modules.Accounts.Application.Guides.Queries.GetMyGuideProfile;

public sealed record MyGuideProfileDto(
    Guid Id,
    string? Bio,
    string PaymentDetails,
    string SubscriptionTier,
    string Status);
