using Guidhub.Modules.Accounts.Application.Common;
using Guidhub.Modules.Accounts.Domain.Users;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Accounts.Application.Users.Commands.BlockUser;

public sealed class BlockUserHandler : IRequestHandler<BlockUserCommand, Unit>
{
    private readonly IAccountsDbContext _db;

    public BlockUserHandler(IAccountsDbContext db)
    {
        _db = db;
    }

    public async Task<Unit> Handle(BlockUserCommand request, CancellationToken ct)
    {
        User? user = await _db.Users.FirstOrDefaultAsync(u => u.Id == request.TargetUserId, ct);
        if (user == null)
            throw new InvalidOperationException("User not found.");

        user.Block(request.Reason, request.AdminId);
        await _db.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
