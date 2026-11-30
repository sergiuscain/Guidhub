using Guidhub.Shared.Primitives;

namespace Guidhub.Shared.Events;

public sealed record GeographyChangeRequestCreatedEvent(
    Guid ChangeRequestId,
    Guid RequestedByUserId,
    string RequestedText
) : IEvent;
