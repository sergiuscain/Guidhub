using Guidhub.Modules.Accounts.Application.Common;
using Guidhub.Modules.Accounts.Domain.Users;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Accounts.Application.Users.Children;

public sealed class RemoveChildHandler : IRequestHandler<RemoveChildCommand, Unit>
{
    private readonly IAccountsDbContext _db;
    public RemoveChildHandler(IAccountsDbContext db)
    {
        _db = db;
    }

    public async Task<Unit> Handle(RemoveChildCommand request, CancellationToken ct)
    {
        UserChild? child = await _db.UserChildren
            .FirstOrDefaultAsync(c => c.Id == request.ChildId && c.UserId == request.UserId, ct);

        if (child == null) throw new InvalidOperationException("Child not found.");

        _db.UserChildren.Remove(child);
        await _db.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
