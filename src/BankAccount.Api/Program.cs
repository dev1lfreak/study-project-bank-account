using BankAccount.Api.Authentication;
using BankAccount.Api.Endpoints;
using BankAccount.Api.Middleware;
using BankAccount.Api.Services;
using BankAccount.Application.Services.Abstractions;
using BankAccount.Application.Services.Application;
using BankAccount.Infrastructure;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAccountAuthentication();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddSingleton<IPasswordHasher, PasswordHasher>();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<AccountService>();
builder.Services.AddScoped<ILoginService, LoginService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<IBankApiService, BankApiService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
    });
    options.OperationFilter<BearerOperationFilter>();
});

var app = builder.Build();

await app.Services.MigrateDatabaseAsync();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapAccountEndpoints();
app.Run();
