using Guidhub.Modules.Accounts.Application.Authentication;
using Guidhub.Modules.Accounts.Infrastructure.Authentication;
using Guidhub.Modules.Accounts.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Guidhub.Modules.Accounts.Api;

public static class AccountsModule
{
    public static IServiceCollection AddAccountsModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AccountsDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Accounts")));

        services.Configure<TelegramAuthOptions>(configuration.GetSection(TelegramAuthOptions.SectionName));
        services.AddScoped<ITelegramAuthService, TelegramAuthService>();

        services.AddHealthChecks()
            .AddDbContextCheck<AccountsDbContext>("accounts-db");

        return services;
    }

    public static async Task InitializeAccountsModuleAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AccountsDbContext>();
        await db.Database.EnsureDeletedAsync(); // TODO: remove before deploy
        await db.Database.EnsureCreatedAsync(); // TODO: replace with Migrate() before deploy
    }
}
