using Guidhub.Modules.Accounts.Api;
using Guidhub.Modules.Bookings.Api;
using Guidhub.Modules.Geography.Api;
using Guidhub.Modules.Slots.Api;
using Guidhub.Modules.Tours.Api;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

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

app.MapHealthChecks("/health");
app.MapAccountsModule(app.Environment);
app.MapGeographyModule();
app.MapToursModule();
app.MapSlotsModule();
app.MapBookingsModule();

if (app.Environment.IsDevelopment())
{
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
