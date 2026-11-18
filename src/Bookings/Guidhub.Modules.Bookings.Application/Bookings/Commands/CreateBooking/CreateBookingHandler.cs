using Guidhub.Modules.Bookings.Application.Common;
using Guidhub.Modules.Bookings.Domain.Bookings;
using Guidhub.Modules.Slots.Application.Queries.CheckSlotAvailability;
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

        var totalSeatsRequested = request.AdultsCount + request.ChildrenCount;
        var isAvailable = await _mediator.Send(new CheckSlotAvailabilityQuery(request.SlotId, totalSeatsRequested), ct);

        if (!isAvailable)
            throw new InvalidOperationException("Not enough seats available or slot is inactive/past.");

        var booking = new Booking
        {
            Id = Guid.NewGuid(),
            SlotId = request.SlotId,
            EventId = request.EventId,
            GuideId = request.GuideId,
            ClientUserId = request.ClientUserId,
            AdultsCount = request.AdultsCount,
            ChildrenCount = request.ChildrenCount,
            Phone = request.Phone,
            Comment = request.Comment,
            TotalPrice = request.TotalPrice,
            Status = BookingStatus.Requested,
            IsCancelled = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        foreach (var child in request.Children)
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

        // TODO: Отправить событие BookingRequested (в 9.5)

        return booking.Id;
    }
}
