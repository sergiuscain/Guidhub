namespace Guidhub.Modules.Geography.Application.Queries.GetChangeRequests;

public sealed record ChangeRequestDto(
    Guid Id,
    Guid RequestedByUserId,
    string RequestedText,
    string? Comment,
    string Status,
    string? ModeratorComment,
    DateTime? ReviewedAt,
    DateTime CreatedAt
);
