using Guidhub.Modules.Accounts.Application.Common;
using Guidhub.Modules.Accounts.Domain.Users;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Accounts.Application.Users.Commands.DeleteMyProfile;

public sealed class DeleteMyProfileHandler : IRequestHandler<DeleteMyProfileCommand, Unit>
{
    private readonly IAccountsDbContext _db;

    public DeleteMyProfileHandler(IAccountsDbContext db)
    {
        _db = db;
    }

    public async Task<Unit> Handle(DeleteMyProfileCommand request, CancellationToken ct)
    {
        User? user = await _db.Users.FirstOrDefaultAsync(u => u.Id == request.UserId, ct);

        if (user == null)
            throw new UnauthorizedAccessException("User not found.");

        user.SoftDelete(DeletionInitiator.Self);
        await _db.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
