using Guidhub.Modules.Admin.Application.Common;
using Guidhub.Modules.Admin.Infrastructure.Persistence;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Guidhub.Modules.Admin.Api;

public static class AdminModule
{
    public static IServiceCollection AddAdminModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AdminDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Admin")));

        services.AddScoped<IAdminDbContext>(sp => sp.GetRequiredService<AdminDbContext>());

        return services;
    }

    public static async Task InitializeAdminModuleAsync(this IServiceProvider services)
    {
        using IServiceScope scope = services.CreateScope();
        AdminDbContext db = scope.ServiceProvider.GetRequiredService<AdminDbContext>();
        await db.Database.EnsureDeletedAsync(); // TODO: remove before deploy
        await db.Database.EnsureCreatedAsync();
    }

    public static IEndpointRouteBuilder MapAdminModule(this IEndpointRouteBuilder app)
    {
        app.MapAdminEndpoints();
        return app;
    }
}
