using Guidhub.Modules.Accounts.Application.Common;
using Guidhub.Modules.Accounts.Domain.Users;
using MediatR;

namespace Guidhub.Modules.Accounts.Application.Users.Children;

public sealed class AddChildHandler : IRequestHandler<AddChildCommand, Guid>
{
    private readonly IAccountsDbContext _db;
    public AddChildHandler(IAccountsDbContext db)
    {
        _db = db;
    }

    public async Task<Guid> Handle(AddChildCommand request, CancellationToken ct)
    {
        UserChild child = UserChild.Create(request.UserId, request.FullName, request.DateOfBirth);
        _db.UserChildren.Add(child);
        await _db.SaveChangesAsync(ct);
        return child.Id;
    }
}
