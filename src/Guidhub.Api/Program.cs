using System.Text;
using Guidhub.Modules.Accounts.Api;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddAccountsModule(builder.Configuration);

// --- Настройка JWT Аутентификации ---
var jwtSecret = builder.Configuration["Jwt:Secret"] ?? throw new InvalidOperationException("JWT Secret is missing");
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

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

var app = builder.Build();

await app.Services.InitializeAccountsModuleAsync();

app.MapHealthChecks("/health");
app.MapAccountsModule();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}
app.UseStaticFiles();

app.UseHttpsRedirection();

// ВАЖНО: Аутентификация должна идти строго ДО Авторизации
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
