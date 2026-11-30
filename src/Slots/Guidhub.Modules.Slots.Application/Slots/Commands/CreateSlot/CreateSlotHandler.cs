using Guidhub.Modules.Accounts.Application.Guides.Queries.CheckUserIsGuide;
using Guidhub.Modules.Slots.Application.Common;
using Guidhub.Modules.Slots.Domain.Slots;
using Guidhub.Modules.Tours.Application.Events.Queries.ValidateEventOwnership;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Slots.Application.Slots.Commands.CreateSlot;

public sealed class CreateSlotHandler : IRequestHandler<CreateSlotCommand, Guid>
{
    private readonly ISlotsDbContext _db;
    private readonly IMediator _mediator;

    public CreateSlotHandler(ISlotsDbContext db, IMediator mediator)
    {
        _db = db;
        _mediator = mediator;
    }

    public async Task<Guid> Handle(CreateSlotCommand request, CancellationToken ct)
    {
        // 1. Пользователь — активный гид?
        await _mediator.Send(new CheckUserIsGuideQuery(request.GuideId), ct);

        // 2. Мероприятие существует, не удалено и принадлежит этому гиду
        await _mediator.Send(new ValidateEventOwnershipQuery(request.EventId, request.GuideId), ct);

        // 3. Валидация полей
        if (request.StartsAt < DateTime.UtcNow)
            throw new ArgumentException("Cannot create slot in the past.");

        DateTime maxStartsAt = DateTime.UtcNow.AddYears(2);
        if (request.StartsAt > maxStartsAt)
            throw new ArgumentException("Slot start time must not be more than 2 years in the future.");

        if (request.Capacity <= 0 || request.Capacity > 1000)
            throw new ArgumentException("Capacity must be between 1 and 1000.");

        // 4. Дубликат: слот на это мероприятие с этим временем уже есть (активный)
        bool duplicate = await _db.Slots
            .AnyAsync(s => s.EventId == request.EventId
                        && s.StartsAt == request.StartsAt
                        && s.Status == SlotStatus.Active, ct);

        if (duplicate)
            throw new InvalidOperationException("A slot for this event at this time already exists.");

        // 5. Создание
        Slot slot = new Slot
        {
            Id = Guid.NewGuid(),
            GuideId = request.GuideId,
            EventId = request.EventId,
            StartsAt = request.StartsAt,
            Capacity = request.Capacity,
            BookedCount = 0,
            Status = SlotStatus.Active,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.Slots.Add(slot);
        await _db.SaveChangesAsync(ct);

        return slot.Id;
    }
}
