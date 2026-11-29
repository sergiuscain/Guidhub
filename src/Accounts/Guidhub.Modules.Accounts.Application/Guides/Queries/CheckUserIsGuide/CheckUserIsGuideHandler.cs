using Guidhub.Modules.Accounts.Application.Common;
using Guidhub.Modules.Accounts.Domain.Guides;
using Guidhub.Shared.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Accounts.Application.Guides.Queries.CheckUserIsGuide;

public sealed class CheckUserIsGuideHandler : IRequestHandler<CheckUserIsGuideQuery, Unit>
{
    private readonly IAccountsDbContext _db;

    public CheckUserIsGuideHandler(IAccountsDbContext db)
    {
        _db = db;
    }

    public async Task<Unit> Handle(CheckUserIsGuideQuery request, CancellationToken ct)
    {
        bool isActiveGuide = await _db.Guides
            .AnyAsync(g => g.UserId == request.UserId && g.Status == GuideStatus.Active, ct);

        if (!isActiveGuide)
            throw new ForbiddenException("Only active guides can perform this action.");

        return Unit.Value;
    }
}
