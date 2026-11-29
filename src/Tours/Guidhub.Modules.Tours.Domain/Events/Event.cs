using Guidhub.Shared.Primitives;

namespace Guidhub.Modules.Tours.Domain.Events;

public sealed class Event : Entity
{
    public Guid GuideId { get; set; }
    public Guid CountryId { get; set; }
    public Guid RegionId { get; set; }
    public Guid CityId { get; set; }
    public Guid LocationId { get; set; }

    public string Title { get; set; } = default!;
    public string Description { get; set; } = default!;
    public decimal Price { get; set; }
    public string Currency { get; set; } = "RUB";
    public string DeparturePoint { get; set; } = default!;
    public string DurationExcursion { get; set; }
    public string? CoverPhotoUrl { get; set; }

    public EventStatus Status { get; set; } = EventStatus.Draft;
    public DateTime? DeletedAt { get; set; }

    public ICollection<EventPhoto> Photos { get; set; } = new List<EventPhoto>();
    public PaymentType PaymentType { get; set; } = PaymentType.Full;
    public decimal? PrepaymentAmount { get; set; }
}

public enum PaymentType
{
    Full,          // Полная оплата онлайн
    Prepayment,    // Частичная предоплата
    PaidLocally    // Оплата на месте
}
