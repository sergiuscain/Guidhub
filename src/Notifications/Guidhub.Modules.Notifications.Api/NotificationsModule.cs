using Guidhub.Modules.Notifications.Application.Common;
using Guidhub.Modules.Notifications.Infrastructure.Persistence;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Guidhub.Modules.Notifications.Api;

public static class NotificationsModule
{
    public static IServiceCollection AddNotificationsModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<NotificationsDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Notifications")));

        services.AddScoped<INotificationsDbContext>(sp => sp.GetRequiredService<NotificationsDbContext>());

        return services;
    }

    public static async Task InitializeNotificationsModuleAsync(this IServiceProvider services)
    {
        using IServiceScope scope = services.CreateScope();
        NotificationsDbContext db = scope.ServiceProvider.GetRequiredService<NotificationsDbContext>();
        await db.Database.EnsureDeletedAsync(); // TODO: remove before deploy
        await db.Database.EnsureCreatedAsync();
    }

    public static IEndpointRouteBuilder MapNotificationsModule(this IEndpointRouteBuilder app)
    {
        // TODO: Эндпоинтов для просмотра пока не делаем, но задел есть.
        return app;
    }
}
