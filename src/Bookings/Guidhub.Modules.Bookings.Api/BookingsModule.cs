using Guidhub.Modules.Bookings.Application.Bookings.Commands.CreateBooking;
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
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateBookingCommand).Assembly));

        return services;
    }

    public static async Task InitializeBookingsModuleAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<BookingsDbContext>();
        await db.Database.EnsureDeletedAsync(); // TODO: remove before deploy
        await db.Database.EnsureCreatedAsync();
    }

    public static IEndpointRouteBuilder MapBookingsModule(this IEndpointRouteBuilder app)
    {
        app.MapBookingsEndpoints();
        return app;
    }
}
