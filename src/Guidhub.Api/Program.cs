using Guidhub.Modules.Accounts.Api;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddAccountsModule(builder.Configuration);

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

app.UseAuthorization();

app.MapControllers();

app.Run();
