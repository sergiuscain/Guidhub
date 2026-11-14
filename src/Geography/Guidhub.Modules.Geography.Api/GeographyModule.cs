using Guidhub.Modules.Geography.Application.Common;
using Guidhub.Modules.Geography.Application.Queries.Countries;
using Guidhub.Modules.Geography.Infrastructure.Persistence;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Guidhub.Modules.Geography.Api;

public static class GeographyModule
{
    public static IServiceCollection AddGeographyModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<GeographyDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Geography")));

        services.AddScoped<IGeographyDbContext>(sp => sp.GetRequiredService<GeographyDbContext>());
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(GetCountriesQuery).Assembly));

        return services;
    }

    public static async Task InitializeGeographyModuleAsync(this IServiceProvider services)
    {
        using IServiceScope scope = services.CreateScope();
        GeographyDbContext db = scope.ServiceProvider.GetRequiredService<GeographyDbContext>();
        await db.Database.EnsureDeletedAsync(); // TODO: remove before deploy
        await db.Database.EnsureCreatedAsync();
    }

    public static IEndpointRouteBuilder MapGeographyModule(this IEndpointRouteBuilder app)
    {
        app.MapGeographyEndpoints();
        return app;
    }
}
