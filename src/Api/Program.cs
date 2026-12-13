using Api.Endpoints;
using Api.Middleware;
using Api.Services;
using Application.Repositories;
using Application.Services.Abstractions;
using Application.Services.Application;
using DataBase.ConnectDataBase.Migrations;
using DataBase.PostgreSqlRepositories;

var builder = WebApplication.CreateBuilder(args);

string connectionString = builder.Configuration.GetConnectionString("BankDatabase")
    ?? throw new InvalidOperationException("BankDatabase connection string is not configured.");

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddSingleton<IPasswordHasher, PasswordHasher>();
builder.Services.AddSingleton<IBankAccountRepository>(
    provider => new PostgreBankAccountRepository(
        connectionString,
        provider.GetRequiredService<IPasswordHasher>()));
builder.Services.AddSingleton<ILoginRepository>(
    provider => new PostgreLoginRepository(
        connectionString,
        provider.GetRequiredService<IPasswordHasher>()));
builder.Services.AddScoped<IBankApiService, BankApiService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

new InitialMigrations(connectionString).Initialize();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapAccountEndpoints();
app.Run();
