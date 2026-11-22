using Guidhub.Api.Seed;
using Guidhub.Modules.Accounts.Api;
using Guidhub.Modules.Accounts.Application;
using Guidhub.Modules.Accounts.Application.Users.Queries.GetMyProfile;
using Guidhub.Modules.Admin.Api;
using Guidhub.Modules.Admin.Application;
using Guidhub.Modules.Bookings.Api;
using Guidhub.Modules.Bookings.Application;
using Guidhub.Modules.Bookings.Application.Bookings.Commands.ApproveBooking;
using Guidhub.Modules.Geography.Api;
using Guidhub.Modules.Geography.Application;
using Guidhub.Modules.Geography.Application.Queries.Countries;
using Guidhub.Modules.Notifications.Api;
using Guidhub.Modules.Notifications.Application;
using Guidhub.Modules.Payments.Api;
using Guidhub.Modules.Payments.Application;
using Guidhub.Modules.Payments.Application.EventHandlers;
using Guidhub.Modules.Payments.Application.Payments.Commands.MarkPaymentAsPaid;
using Guidhub.Modules.Slots.Api;
using Guidhub.Modules.Slots.Application;
using Guidhub.Modules.Slots.Application.Slots.Commands.CreateSlot;
using Guidhub.Modules.Tours.Api;
using Guidhub.Modules.Tours.Application;
using Guidhub.Modules.Tours.Application.Events.Commands.CreateEvent;
using Guidhub.Shared.Events;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;
using System.Text.Json.Serialization;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.Configure<Microsoft.AspNetCore.Mvc.JsonOptions>(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddAccountsModule(builder.Configuration);
builder.Services.AddGeographyModule(builder.Configuration);
builder.Services.AddToursModule(builder.Configuration);
builder.Services.AddSlotsModule(builder.Configuration);
builder.Services.AddBookingsModule(builder.Configuration);
builder.Services.AddPaymentsModule(builder.Configuration);
builder.Services.AddNotificationsModule(builder.Configuration);
builder.Services.AddAdminModule(builder.Configuration);

builder.Services.AddMediatR(cfg =>
{
    // Регистрируем сборки Application для каждого модуля.
    // MediatR сам найдет там все команды, запросы и обработчики событий.
    cfg.RegisterServicesFromAssembly(typeof(AccountsApplicationMarker).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(GeographyApplicationMarker).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(ToursApplicationMarker).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(SlotsApplicationMarker).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(BookingsApplicationMarker).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(PaymentsApplicationMarker).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(NotificationsApplicationMarker).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(AdminApplicationMarker).Assembly);
});

// --- Настройка JWT Аутентификации ---
string jwtSecret = builder.Configuration["Jwt:Secret"] ?? throw new InvalidOperationException("JWT Secret is missing");
string? jwtIssuer = builder.Configuration["Jwt:Issuer"];
string? jwtAudience = builder.Configuration["Jwt:Audience"];

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
        };

        // Говорим ASP.NET Core искать токен в куке guidhub_auth
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                if (context.Request.Cookies.ContainsKey("guidhub_auth"))
                {
                    context.Token = context.Request.Cookies["guidhub_auth"];
                }
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();
// ------------------------------------

WebApplication app = builder.Build();

await app.Services.InitializeAccountsModuleAsync();
await app.Services.InitializeGeographyModuleAsync();
await app.Services.InitializeToursModuleAsync();
await app.Services.InitializeSlotsModuleAsync();
await app.Services.InitializeBookingsModuleAsync();
await app.Services.InitializePaymentsModuleAsync();
await app.Services.InitializeNotificationsModuleAsync();
await app.Services.InitializeAdminModuleAsync();

app.MapHealthChecks("/health");
app.MapAccountsModule(app.Environment);
app.MapGeographyModule();
app.MapToursModule();
app.MapSlotsModule();
app.MapBookingsModule();
app.MapPaymentsModule();
app.MapNotificationsModule();
app.MapAdminModule();


if (app.Environment.IsDevelopment())
{
    await DevSeeder.SeedAsync(app.Services);
    app.MapOpenApi();
    app.MapScalarApiReference();
}
app.UseStaticFiles();

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");

// ВАЖНО: Аутентификация должна идти строго ДО Авторизации
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
