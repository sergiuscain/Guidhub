using Guidhub.Modules.Bookings.Application.Common;
using Guidhub.Modules.Bookings.Infrastructure.Persistence;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Guidhub.Modules.Bookings.Api;

public static class BookingsModule
{
    public static IServiceCollection AddBookingsModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<BookingsDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Bookings")));

        services.AddScoped<IBookingsDbContext>(sp => sp.GetRequiredService<BookingsDbContext>());

        return services;
    }

    public static async Task InitializeBookingsModuleAsync(this IServiceProvider services)
    {
        using IServiceScope scope = services.CreateScope();
        BookingsDbContext db = scope.ServiceProvider.GetRequiredService<BookingsDbContext>();
        await db.Database.EnsureDeletedAsync(); // TODO: remove before deploy
        await db.Database.EnsureCreatedAsync();
    }

    public static IEndpointRouteBuilder MapBookingsModule(this IEndpointRouteBuilder app)
    {
        app.MapBookingsEndpoints();
        return app;
    }
}
