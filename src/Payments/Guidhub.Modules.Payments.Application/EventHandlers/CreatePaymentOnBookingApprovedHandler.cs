using Guidhub.Modules.Payments.Application.Common;
using Guidhub.Modules.Payments.Domain.Payments;
using Guidhub.Shared.Events;
using MediatR;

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
        Console.WriteLine($"[EVENT] BookingApproved received in Payments. BookingId={notification.BookingId}");

        Payment payment = new Payment
        {
            Id = Guid.NewGuid(),
            BookingId = notification.BookingId,
            Amount = notification.AmountToPay,
            Currency = "RUB",
            // Если сумма к оплате 0, значит оплата на месте
            Status = notification.AmountToPay == 0 ? PaymentStatus.PaidLocally : PaymentStatus.PendingPayment,
            IsCancelled = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Если у мероприятия нет предоплаты, ставим PaidLocally. 
        // Пока мы не знаем, есть ли предоплата, ставим PendingPayment. 
        // В следующем шаге (10.2) мы это доработаем.

        _db.Payments.Add(payment);
        await _db.SaveChangesAsync(ct);

        Console.WriteLine($"[EVENT] Payment created for BookingId={notification.BookingId}");
    }
}
