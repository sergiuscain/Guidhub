using Guidhub.Modules.Accounts.Application.Common;
using Guidhub.Modules.Accounts.Domain.Guides;
using Guidhub.Modules.Accounts.Domain.Users;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Accounts.Application.Guides.Commands.BecomeGuide;

public sealed class BecomeGuideHandler : IRequestHandler<BecomeGuideCommand, Unit>
{
    private readonly IAccountsDbContext _db;

    public BecomeGuideHandler(IAccountsDbContext db)
    {
        _db = db;
    }

    public async Task<Unit> Handle(BecomeGuideCommand request, CancellationToken ct)
    {
        // 1. Проверяем, существует ли пользователь
        User? user = await _db.Users.FirstOrDefaultAsync(u => u.Id == request.UserId, ct);
        if (user == null)
            throw new UnauthorizedAccessException("User not found.");

        // 2. Проверяем, не является ли он уже гидом (по профилю в таблице Guides)
        Guide? existingGuide = await _db.Guides.FirstOrDefaultAsync(g => g.UserId == request.UserId, ct);
        if (existingGuide != null)
            throw new InvalidOperationException("User is already a guide.");

        // 3. Создаем профиль гида
        Guide guide = Guide.Create(request.UserId, request.PaymentDetails);

        // Присваиваем Bio (в твоем классе Guide его надо сделать сеттером или добавить метод)
        // Предполагаем, что в Guide есть свойство Bio и оно доступно для установки внутри модуля
        typeof(Guide).GetProperty("Bio")?.SetValue(guide, request.Bio);

        _db.Guides.Add(guide);

        // 4. Выдаем роль Guide (RoleId = 2)
        // Проверяем, нет ли уже такой роли (хотя выше проверили, что профиля нет)
        bool hasGuideRole = await _db.UserRoles.AnyAsync(ur => ur.UserId == request.UserId && ur.RoleId == 2, ct);
        if (!hasGuideRole)
        {
            _db.UserRoles.Add(new UserRole { UserId = request.UserId, RoleId = 2, AssignedAt = DateTime.UtcNow });
        }

        await _db.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
