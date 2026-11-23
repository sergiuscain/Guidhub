using Guidhub.Modules.Accounts.Application.Common;
using Guidhub.Modules.Accounts.Domain.Users;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Accounts.Application.Users.Commands.BlockUser;

public sealed class UnblockUserHandler : IRequestHandler<UnblockUserCommand, Unit>
{
    private readonly IAccountsDbContext _db;

    public UnblockUserHandler(IAccountsDbContext db)
    {
        _db = db;
    }

    public async Task<Unit> Handle(UnblockUserCommand request, CancellationToken ct)
    {
        User? user = await _db.Users.FirstOrDefaultAsync(u => u.Id == request.TargetUserId, ct);
        if (user == null)
            throw new InvalidOperationException("User not found.");

        user.Unblock();
        await _db.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
