using Guidhub.Modules.Accounts.Application.Common;
using Guidhub.Modules.Accounts.Domain.Users;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Accounts.Application.Users.Commands.TogglePrivacy;

public sealed class TogglePrivacyHandler : IRequestHandler<TogglePrivacyCommand, Unit>
{
    private readonly IAccountsDbContext _db;

    public TogglePrivacyHandler(IAccountsDbContext db)
    {
        _db = db;
    }

    public async Task<Unit> Handle(TogglePrivacyCommand request, CancellationToken ct)
    {
        User? user = await _db.Users.FirstOrDefaultAsync(u => u.Id == request.UserId, ct);

        if (user == null)
            throw new UnauthorizedAccessException("User not found.");

        // Для этого нам понадобится добавить метод в сущность User
        user.SetPrivacy(request.IsPublic);

        await _db.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
