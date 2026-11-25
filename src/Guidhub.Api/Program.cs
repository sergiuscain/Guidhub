using Guidhub.Api.Jobs;
using Guidhub.Api.Seed;
using Guidhub.Modules.Accounts.Api;
using Guidhub.Modules.Accounts.Application;
using Guidhub.Modules.Accounts.Application.Users.Queries.GetUserStatus;
using Guidhub.Modules.Admin.Api;
using Guidhub.Modules.Admin.Application;
using Guidhub.Modules.Bookings.Api;
using Guidhub.Modules.Bookings.Application;
using Guidhub.Modules.Geography.Api;
using Guidhub.Modules.Geography.Application;
using Guidhub.Modules.Notifications.Api;
using Guidhub.Modules.Notifications.Application;
using Guidhub.Modules.Payments.Api;
using Guidhub.Modules.Payments.Application;
using Guidhub.Modules.Slots.Api;
using Guidhub.Modules.Slots.Application;
using Guidhub.Modules.Tours.Api;
using Guidhub.Modules.Tours.Application;
using Guidhub.Shared.Exceptions;
using Hangfire;
using Hangfire.PostgreSql;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Security.Claims;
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
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddAccountsModule(builder.Configuration);
builder.Services.AddGeographyModule(builder.Configuration);
builder.Services.AddToursModule(builder.Configuration);
builder.Services.AddSlotsModule(builder.Configuration);
builder.Services.AddBookingsModule(builder.Configuration);
builder.Services.AddPaymentsModule(builder.Configuration);
builder.Services.AddNotificationsModule(builder.Configuration);
builder.Services.AddAdminModule(builder.Configuration);

builder.Services.AddScoped<DeleteExpiredUsersJob>();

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

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                if (context.Request.Cookies.ContainsKey("guidhub_auth"))
                {
                    context.Token = context.Request.Cookies["guidhub_auth"];
                }
                return Task.CompletedTask;
            },

            OnTokenValidated = async context =>
            {
                string? userIdStr = context.Principal?.FindFirst("sub")?.Value
                             ?? context.Principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out Guid userId))
                {
                    context.Fail("Invalid token payload.");
                    return;
                }

                IMediator mediator = context.HttpContext.RequestServices.GetRequiredService<IMediator>();

                try
                {
                    UserStatusDto statusDto = await mediator.Send(new GetUserStatusQuery(userId));

                    // Если пользователь заблокирован, мы НЕ рушим запрос, а просто 
                    // добавляем клейм, по которому [Authorize] поймет, что доступ запрещен.
                    if (statusDto.Status == "Blocked")
                    {
                        ClaimsIdentity? identity = (System.Security.Claims.ClaimsIdentity)context.Principal.Identity;
                        identity.AddClaim(new System.Security.Claims.Claim("IsBlocked", "true"));
                        identity.AddClaim(new System.Security.Claims.Claim("BlockReason", statusDto.BlockReason ?? ""));
                    }
                }
                catch (Exception)
                {
                    context.Fail("Failed to validate user status.");
                }
            },

            OnForbidden = async context =>
            {
                // Проверяем, есть ли у пользователя клейм блокировки
                bool isBlocked = context.HttpContext.User.HasClaim(c => c.Type == "IsBlocked" && c.Value == "true");

                if (isBlocked)
                {
                    string reason = context.HttpContext.User.FindFirst("BlockReason")?.Value ?? "Нарушение правил сервиса";

                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    context.Response.ContentType = "application/json";

                    await context.Response.WriteAsJsonAsync(new
                    {
                        error = "blocked",
                        message = "Ваш аккаунт заблокирован.",
                        reason = reason
                    });
                }
            }
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("NotBlocked", policy =>
    {
        policy.RequireAuthenticatedUser();
        // Требуем, чтобы клейма IsBlocked НЕ БЫЛО (или оно было false)
        policy.RequireAssertion(context =>
            !context.User.HasClaim(c => c.Type == "IsBlocked" && c.Value == "true"));
    });
});

builder.Services.AddHangfire(config => config
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UsePostgreSqlStorage(c => c.UseNpgsqlConnection(builder.Configuration.GetConnectionString("Admin"))));
// Используем БД Admin для хранения задач Hangfire

// Добавляем сам сервер Hangfire
builder.Services.AddHangfireServer();
// ------------------------------------

WebApplication app = builder.Build();
app.UseExceptionHandler();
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

// Включаем Dashboard (панель управления) Hangfire. 
// TODO: В будущем закроем его авторизацией!
app.UseHangfireDashboard();
// Регистрируем задачу: запускать каждый день в 3 часа ночи
RecurringJob.AddOrUpdate<DeleteExpiredUsersJob>(
    "delete-expired-users",
    job => job.ExecuteAsync(),
    Cron.Daily(3));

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
