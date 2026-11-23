namespace Guidhub.Modules.Bookings.Application.Bookings.Commands.CreateBooking;

public sealed record ChildDto(string FullName, DateOnly? DateOfBirth, Guid? SourceUserChildId);
