using MediatR;

public sealed record CancelBookingCommand(Guid BookingId, Guid UserId) : IRequest<Unit>;
