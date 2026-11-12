using Guidhub.Modules.Accounts.Application.Authentication;
using Guidhub.Modules.Accounts.Application.Authentication.Command.AuthenticateWithTelegram;
using Guidhub.Modules.Accounts.Application.Common;
using Guidhub.Modules.Accounts.Infrastructure.Authentication;
using Guidhub.Modules.Accounts.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Guidhub.Modules.Accounts.Api;

public static class AccountsModule
{
    public static IServiceCollection AddAccountsModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AccountsDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Accounts")));
        services.AddScoped<IAccountsDbContext>(sp => sp.GetRequiredService<AccountsDbContext>());

        services.Configure<TelegramAuthOptions>(configuration.GetSection(TelegramAuthOptions.SectionName));
        services.AddScoped<ITelegramAuthService, TelegramAuthService>();

        services.AddHealthChecks()
            .AddDbContextCheck<AccountsDbContext>("accounts-db");

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(AuthenticateWithTelegramCommand).Assembly));
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.AddScoped<ITokenService, TokenService>();

        return services;
    }

    public static async Task InitializeAccountsModuleAsync(this IServiceProvider services)
    {
        using IServiceScope scope = services.CreateScope();
        AccountsDbContext db = scope.ServiceProvider.GetRequiredService<AccountsDbContext>();
        await db.Database.EnsureDeletedAsync(); // TODO: remove before deploy
        await db.Database.EnsureCreatedAsync(); // TODO: replace with Migrate() before deploy
    }

    public static IEndpointRouteBuilder MapAccountsModule(this IEndpointRouteBuilder app, IWebHostEnvironment env)
    {
        app.MapAccountsAuthEndpoints(env);
        app.MapUserEndpoints();
        app.MapGuideEndpoints();
        app.MapPublicEndpoints();
        return app;
    }
}
