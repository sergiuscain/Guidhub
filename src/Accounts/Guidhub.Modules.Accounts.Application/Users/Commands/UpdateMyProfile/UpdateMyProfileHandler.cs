using Guidhub.Modules.Accounts.Application.Common;
using Guidhub.Modules.Accounts.Domain.Users;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Accounts.Application.Users.Commands.UpdateMyProfile;

public sealed class UpdateMyProfileHandler : IRequestHandler<UpdateMyProfileCommand, Unit>
{
    private readonly IAccountsDbContext _db;

    public UpdateMyProfileHandler(IAccountsDbContext db)
    {
        _db = db;
    }

    public async Task<Unit> Handle(UpdateMyProfileCommand request, CancellationToken ct)
    {
        User? user = await _db.Users.FirstOrDefaultAsync(u => u.Id == request.UserId, ct);

        if (user == null)
            throw new UnauthorizedAccessException("User not found.");

        // Обновляем данные. Нам понадобится добавить метод в сущность User.
        user.UpdateProfile(
            request.FirstName,
            request.LastName,
            request.MiddleName,
            request.Phone,
            request.Email,
            request.DateOfBirth,
            request.BloodType,
            request.IsProfilePublic
        );

        await _db.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
