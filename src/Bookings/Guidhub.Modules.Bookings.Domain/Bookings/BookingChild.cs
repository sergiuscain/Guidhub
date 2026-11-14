using Guidhub.Shared.Primitives;

namespace Guidhub.Modules.Bookings.Domain.Bookings;

public sealed class BookingChild : Entity
{
    public Guid BookingId { get; set; }
    public string FullName { get; set; } = default!;
    public DateOnly? DateOfBirth { get; set; }
    public Guid? SourceUserChildId { get; set; }
}
