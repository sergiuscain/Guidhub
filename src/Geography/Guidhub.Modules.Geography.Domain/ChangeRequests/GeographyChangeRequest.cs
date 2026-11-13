using Guidhub.Shared.Primitives;

namespace Guidhub.Modules.Geography.Domain.ChangeRequests;

public enum GeographyChangeRequestStatus { Pending, Approved, Rejected }

public sealed class GeographyChangeRequest : Entity
{
    public Guid RequestedByUserId { get; set; }
    public string RequestedText { get; set; } = default!;
    public string? Comment { get; set; }
    public GeographyChangeRequestStatus Status { get; set; } = GeographyChangeRequestStatus.Pending;
    public string? ModeratorComment { get; set; }
    public Guid? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAt { get; set; }
}
