using Guidhub.Modules.Slots.Application.Common;
using Guidhub.Modules.Slots.Domain.Slots;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Slots.Application.Slots.Commands.CreateSlot;

public sealed class CreateSlotHandler : IRequestHandler<CreateSlotCommand, Guid>
{
    private readonly ISlotsDbContext _db;
    // В идеале тут нужен IToursDbContext, чтобы проверить, что EventId принадлежит гиду.
    // Но так как базы разные, мы не можем просто сделать JOIN.
    // Временно проверяем только дату. В будущем сделаем через MediatR-запрос в Tours.
    /*(На будущее: чтобы идеально проверить права, нам нужно будет сделать в Tours.Application запрос IRequest<bool> 
     * DoesEventBelongToGuide(eventId, guideId), и вызывать его отсюда. 
     * Пока для скорости MVP опустим — гид через API не сможет передать чужой EventId, 
     * если мы будем брать EventId из его же запросов на фронте, но защита не 100%. 
     * Добавим проверку через MediatR в Этапе 9, когда будем связывать Bookings.)
     */
    public CreateSlotHandler(ISlotsDbContext db) => _db = db;

    public async Task<Guid> Handle(CreateSlotCommand request, CancellationToken ct)
    {
        if (request.StartsAt < DateTime.UtcNow)
            throw new InvalidOperationException("Cannot create slot in the past.");

        if (request.Capacity <= 0)
            throw new InvalidOperationException("Capacity must be greater than zero.");

        var slot = new Slot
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

        // TODO: Проверить, что EventId принадлежит гиду. (см. комментарий выше)
        return slot.Id;
    }
}
