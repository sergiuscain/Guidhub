using Guidhub.Shared.Primitives;

namespace Guidhub.Modules.Bookings.Domain.Bookings;

public sealed class Booking : Entity
{
    public Guid SlotId { get; set; }
    public Guid EventId { get; set; }
    public Guid GuideId { get; set; }
    public Guid ClientUserId { get; set; }

    // Снапшот на момент брони
    public string EventTitle { get; set; } = default!;
    public DateTime SlotStartTime { get; set; }

    public int AdultsCount { get; set; }
    public int ChildrenCount { get; set; }
    public string Phone { get; set; } = default!;
    public string? Comment { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal AmountToPay { get; set; }

    public BookingStatus Status { get; set; } = BookingStatus.Requested;
    public string? RejectReason { get; set; }
    public DateTime? RejectedAt { get; set; }
    public Guid? RejectedByUserId { get; set; }

    public bool IsCancelled { get; set; }
    public DateTime? CancelledAt { get; set; }
    public CancelledBy? CancelledBy { get; set; }

    public DateTime? AttendedAt { get; set; }

    public ICollection<BookingChild> Children { get; set; } = new List<BookingChild>();
}
