using Guidhub.Modules.Slots.Application.Common;
using Guidhub.Modules.Slots.Application.Slots.Commands.CreateSlot;
using Guidhub.Modules.Slots.Infrastructure.Persistence;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Guidhub.Modules.Slots.Api;

public static class SlotsModule
{
    public static IServiceCollection AddSlotsModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<SlotsDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Slots")));

        services.AddScoped<ISlotsDbContext>(sp => sp.GetRequiredService<SlotsDbContext>());

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(SlotsModule).Assembly));
        // TODO: Заменить на сборку Application, когда добавим команды
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateSlotCommand).Assembly));

        return services;
    }

    public static async Task InitializeSlotsModuleAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<SlotsDbContext>();
        await db.Database.EnsureDeletedAsync(); // TODO: remove before deploy
        await db.Database.EnsureCreatedAsync();
    }

    public static IEndpointRouteBuilder MapSlotsModule(this IEndpointRouteBuilder app)
    {
        app.MapSlotsEndpoints();
        return app;
    }
}
