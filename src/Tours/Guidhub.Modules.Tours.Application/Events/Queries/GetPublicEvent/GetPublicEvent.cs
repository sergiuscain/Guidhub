using Guidhub.Modules.Tours.Domain.Events;

namespace Guidhub.Modules.Tours.Application.Events.Queries.GetPublicEvent;

public sealed record PublicEventDto(
    Guid Id,
    Guid GuideId,
    string Title,
    string Description,
    decimal Price,
    string Currency,
    string DeparturePoint,
    string DurationExcursion,
    string? CoverPhotoUrl,
    string Status,
    PaymentType PaymentType,
    List<string> PhotoUrls
);
