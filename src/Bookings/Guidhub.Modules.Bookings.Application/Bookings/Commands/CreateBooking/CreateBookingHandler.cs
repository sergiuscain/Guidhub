using Guidhub.Modules.Bookings.Application.Common;
using Guidhub.Modules.Bookings.Domain.Bookings;
using Guidhub.Modules.Slots.Application.Queries.CheckSlotAvailability;
using Guidhub.Modules.Slots.Application.Queries.GetSlotStartTime;
using Guidhub.Modules.Tours.Application.Events.Queries.GetEventPaymentInfo;
using Guidhub.Modules.Tours.Application.Events.Queries.GetEventPrice;
using Guidhub.Modules.Tours.Application.Events.Queries.GetEventTitle;
using Guidhub.Modules.Tours.Domain.Events;
using MediatR;

namespace Guidhub.Modules.Bookings.Application.Bookings.Commands.CreateBooking;

public sealed class CreateBookingHandler : IRequestHandler<CreateBookingCommand, Guid>
{
    private readonly IBookingsDbContext _db;
    private readonly IMediator _mediator;

    public CreateBookingHandler(IBookingsDbContext db, IMediator mediator)
    {
        _db = db;
        _mediator = mediator;
    }

    public async Task<Guid> Handle(CreateBookingCommand request, CancellationToken ct)
    {
        if (request.AdultsCount <= 0)
            throw new InvalidOperationException("At least one adult is required.");

        int totalSeatsRequested = request.AdultsCount + request.ChildrenCount;
        bool isAvailable = await _mediator.Send(new CheckSlotAvailabilityQuery(request.SlotId, totalSeatsRequested), ct);

        if (!isAvailable)
            throw new InvalidOperationException("Not enough seats available or slot is inactive/past.");

        // Получаем цену и инфу об оплате
        decimal eventPrice = await _mediator.Send(new GetEventPriceQuery(request.EventId), ct);
        EventPaymentInfoDto paymentInfo = await _mediator.Send(new GetEventPaymentInfoQuery(request.EventId), ct);
        string eventTitle = await _mediator.Send(new GetEventTitleQuery(request.EventId), ct);
        DateTime slotStartTime = await _mediator.Send(new GetSlotStartTimeQuery(request.SlotId), ct);

        decimal totalPrice = eventPrice * (request.AdultsCount + request.ChildrenCount);

        // Вычисляем сумму к оплате сейчас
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
        // Если PaidLocally, то amountToPay остается 0

        Booking booking = new Booking
        {
            Id = Guid.NewGuid(),
            SlotId = request.SlotId,
            EventId = request.EventId,
            GuideId = request.GuideId,
            ClientUserId = request.ClientUserId,
            EventTitle = eventTitle,
            SlotStartTime = slotStartTime,
            AdultsCount = request.AdultsCount,
            ChildrenCount = request.ChildrenCount,
            Phone = request.Phone,
            Comment = request.Comment,
            TotalPrice = totalPrice,
            AmountToPay = amountToPay, // <-- Сохраняем вычисленную сумму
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
                FullName = child.FullName,
                DateOfBirth = child.DateOfBirth,
                SourceUserChildId = child.SourceUserChildId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
        }

        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync(ct);
        // TODO: Отправка уведомлений о новой брони (например, на почту гида и клиента)
        return booking.Id;
    }
}
