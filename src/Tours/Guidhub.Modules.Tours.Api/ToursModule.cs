using Guidhub.Modules.Tours.Application.Common;
using Guidhub.Modules.Tours.Application.Events.Commands.CreateEvent;
using Guidhub.Modules.Tours.Infrastructure.Persistence;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Guidhub.Modules.Tours.Api;

public static class ToursModule
{
    public static IServiceCollection AddToursModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ToursDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Tours")));

        services.AddScoped<IToursDbContext>(sp => sp.GetRequiredService<ToursDbContext>());
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateEventCommand).Assembly));

        return services;
    }

    public static async Task InitializeToursModuleAsync(this IServiceProvider services)
    {
        using IServiceScope scope = services.CreateScope();
        ToursDbContext db = scope.ServiceProvider.GetRequiredService<ToursDbContext>();
        await db.Database.EnsureDeletedAsync(); // TODO: remove before deploy
        await db.Database.EnsureCreatedAsync();
    }

    public static IEndpointRouteBuilder MapToursModule(this IEndpointRouteBuilder app)
    {
        app.MapToursEndpoints();
        return app;
    }
}
