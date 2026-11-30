using Guidhub.Modules.Bookings.Application.Common;
using Guidhub.Modules.Bookings.Domain.Bookings;
using Guidhub.Modules.Slots.Application.Queries.CheckSlotAvailability;
using Guidhub.Modules.Slots.Application.Queries.GetSlotStartTime;
using Guidhub.Modules.Tours.Application.Events.Queries.GetEventGuideId;
using Guidhub.Modules.Tours.Application.Events.Queries.GetEventPaymentInfo;
using Guidhub.Modules.Tours.Application.Events.Queries.GetEventPrice;
using Guidhub.Modules.Tours.Application.Events.Queries.GetEventTitle;
using Guidhub.Modules.Tours.Domain.Events;
using Guidhub.Shared.Events;
using MediatR;

namespace Guidhub.Modules.Bookings.Application.Bookings.Commands.CreateBooking;

public sealed class CreateBookingHandler : IRequestHandler<CreateBookingCommand, Guid>
{
    private readonly IBookingsDbContext _db;
    private readonly IMediator _mediator;
    private readonly IPublisher _publisher;

    public CreateBookingHandler(IBookingsDbContext db, IMediator mediator, IPublisher publisher)
    {
        _db = db;
        _mediator = mediator;
        _publisher = publisher;
    }

    public async Task<Guid> Handle(CreateBookingCommand request, CancellationToken ct)
    {
        // 1. Валидация количеств
        if (request.AdultsCount <= 0)
            throw new ArgumentException("At least one adult is required.");

        if (request.ChildrenCount < 0 || request.ChildrenCount > 100)
            throw new ArgumentException("ChildrenCount must be between 0 and 100.");

        if (request.ChildrenCount != request.Children.Count)
            throw new ArgumentException("ChildrenCount must match the number of children provided.");

        // 2. Телефон
        string phone = request.Phone?.Trim() ?? string.Empty;
        if (phone.Length == 0)
            throw new ArgumentException("Phone is required.");

        if (phone.Length > 32)
            throw new ArgumentException("Phone must not exceed 32 characters.");

        // 3. Комментарий
        string? comment = request.Comment?.Trim();
        if (comment is { Length: > 1000 })
            throw new ArgumentException("Comment must not exceed 1000 characters.");

        // 4. Дети
        foreach (ChildDto child in request.Children)
        {
            string fullName = child.FullName?.Trim() ?? string.Empty;
            if (fullName.Length == 0)
                throw new ArgumentException("Each child must have a FullName.");

            if (fullName.Length > 256)
                throw new ArgumentException("Child FullName must not exceed 256 characters.");
        }

        // 5. Слот: доступность + сверка EventId
        int totalSeatsRequested = request.AdultsCount + request.ChildrenCount;
        SlotAvailabilityResult availability = await _mediator.Send(
            new CheckSlotAvailabilityQuery(request.SlotId, totalSeatsRequested), ct);

        if (availability.EventId != request.EventId)
            throw new ArgumentException("Slot does not belong to the specified event.");

        if (!availability.IsAvailable)
            throw new InvalidOperationException("Not enough seats available or slot is inactive/past.");

        // 6. Данные тура и слота
        decimal eventPrice = await _mediator.Send(new GetEventPriceQuery(request.EventId), ct);
        EventPaymentInfoDto paymentInfo = await _mediator.Send(new GetEventPaymentInfoQuery(request.EventId), ct);
        string eventTitle = await _mediator.Send(new GetEventTitleQuery(request.EventId), ct);
        DateTime slotStartTime = await _mediator.Send(new GetSlotStartTimeQuery(request.SlotId), ct);

        // 7. GuideId вычисляем из тура
        Guid guideId = await _mediator.Send(new GetEventGuideIdQuery(request.EventId), ct);

        // 8. Расчёт цены
        decimal totalPrice = eventPrice * (request.AdultsCount + request.ChildrenCount);

        decimal amountToPay = 0;
        if (paymentInfo.Type == PaymentType.Full)
        {
            amountToPay = totalPrice;
        }
        else if (paymentInfo.Type == PaymentType.Prepayment)
        {
            amountToPay = (paymentInfo.PrepaymentAmount ?? 0) * (request.AdultsCount + request.ChildrenCount);
            if (amountToPay > totalPrice) amountToPay = totalPrice;
        }

        // 9. Создание
        Booking booking = new Booking
        {
            Id = Guid.NewGuid(),
            SlotId = request.SlotId,
            EventId = request.EventId,
            GuideId = guideId,
            ClientUserId = request.ClientUserId,
            EventTitle = eventTitle,
            SlotStartTime = slotStartTime,
            AdultsCount = request.AdultsCount,
            ChildrenCount = request.ChildrenCount,
            Phone = phone,
            Comment = string.IsNullOrEmpty(comment) ? null : comment,
            TotalPrice = totalPrice,
            AmountToPay = amountToPay,
            Status = BookingStatus.Requested,
            IsCancelled = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        foreach (ChildDto child in request.Children)
        {
            booking.Children.Add(new BookingChild
            {
                Id = Guid.NewGuid(),
                BookingId = booking.Id,
                FullName = child.FullName.Trim(),
                DateOfBirth = child.DateOfBirth,
                SourceUserChildId = child.SourceUserChildId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
        }

        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync(ct);

        await _publisher.Publish(new BookingCreatedEvent(
        booking.Id,
        booking.SlotId,
        booking.EventId,
        booking.GuideId,
        booking.ClientUserId,
        booking.AdultsCount,
        booking.ChildrenCount
        ), ct);

        return booking.Id;
    }
}
