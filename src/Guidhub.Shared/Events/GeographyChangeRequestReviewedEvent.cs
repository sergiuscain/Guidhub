using Guidhub.Shared.Primitives;

namespace Guidhub.Shared.Events;

public sealed record GeographyChangeRequestReviewedEvent(
    Guid ChangeRequestId,
    Guid RequestedByUserId,
    Guid ReviewedByUserId,
    bool IsApproved,
    string? ModeratorComment
) : IEvent;
