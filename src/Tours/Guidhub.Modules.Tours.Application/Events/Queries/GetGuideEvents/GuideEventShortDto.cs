namespace Guidhub.Modules.Tours.Application.Events.Queries.GetGuideEvents;

public sealed record GuideEventShortDto(
    Guid Id,
    string Title,
    string? CoverPhotoUrl,
    decimal Price,
    string Status
);
