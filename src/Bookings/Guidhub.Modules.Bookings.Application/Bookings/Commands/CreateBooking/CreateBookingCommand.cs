using MediatR;

namespace Guidhub.Modules.Bookings.Application.Bookings.Commands.CreateBooking;

public sealed record CreateBookingCommand(
    Guid ClientUserId,
    Guid SlotId,
    Guid EventId,
    Guid GuideId,
    int AdultsCount,
    int ChildrenCount,
    string Phone,
    string? Comment,
    List<ChildDto> Children,
    decimal TotalPrice
) : IRequest<Guid>;

public sealed record ChildDto(string FullName, DateOnly? DateOfBirth, Guid? SourceUserChildId);
