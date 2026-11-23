using Guidhub.Modules.Accounts.Application.Common;
using Guidhub.Modules.Accounts.Domain.Guides;
using Guidhub.Modules.Accounts.Domain.Users;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Accounts.Application.Guides.Queries.GetMyGuideProfile;

public sealed class GetMyGuideProfileQueryHandler
    : IRequestHandler<GetMyGuideProfileQuery, MyGuideProfileDto>
{
    private const string NotFoundMessage = "Guide profile not found.";

    private readonly IAccountsDbContext _db;

    public GetMyGuideProfileQueryHandler(IAccountsDbContext db)
    {
        _db = db;
    }

    public async Task<MyGuideProfileDto> Handle(
        GetMyGuideProfileQuery request,
        CancellationToken cancellationToken)
    {
        // Пользователь нужен, чтобы взять User.Id (он же Id в DTO) и убедиться, что пользователь существует.
        // Статус пользователя здесь не проверяем — это делает политика "NotBlocked" на эндпоинте.
        User? user = await _db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

        if (user is null)
            throw new KeyNotFoundException(NotFoundMessage);

        // Guide.UserId используется только для выборки Bio/PaymentDetails.
        // Suspended здесь допустим — свои данные гид видит всегда (п.2A).
        Guide? guide = await _db.Guides
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.UserId == request.UserId, cancellationToken);

        if (guide is null)
            throw new KeyNotFoundException(NotFoundMessage);

        return new MyGuideProfileDto(
            Id: user.Id,
            Bio: guide.Bio,
            PaymentDetails: guide.PaymentDetails,
            SubscriptionTier: guide.SubscriptionTier.ToString(),
            Status: guide.Status.ToString());
    }
}
