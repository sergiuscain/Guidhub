using Guidhub.Modules.Payments.Application.Common;
using Guidhub.Modules.Payments.Domain.Payments;
using Guidhub.Shared.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Payments.Application.EventHandlers;

public sealed class CreatePaymentOnBookingApprovedHandler : INotificationHandler<BookingApprovedEvent>
{
    private readonly IPaymentsDbContext _db;

    public CreatePaymentOnBookingApprovedHandler(IPaymentsDbContext db)
    {
        _db = db;
    }

    public async Task Handle(BookingApprovedEvent notification, CancellationToken ct)
    {
        // Идемпотентность: Payment на эту бронь уже есть
        bool exists = await _db.Payments
            .AnyAsync(p => p.BookingId == notification.BookingId, ct);

        if (exists)
            return;

        Payment payment = new Payment
        {
            Id = Guid.NewGuid(),
            BookingId = notification.BookingId,
            Amount = notification.AmountToPay,
            Currency = "RUB",
            // AmountToPay == 0 → оплата на месте (PaidLocally); иначе ждём онлайн-оплату
            Status = notification.AmountToPay <= 0
                ? PaymentStatus.PaidLocally
                : PaymentStatus.PendingPayment,
            IsCancelled = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.Payments.Add(payment);
        await _db.SaveChangesAsync(ct);
    }
}
