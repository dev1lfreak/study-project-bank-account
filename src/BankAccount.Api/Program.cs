using BankAccount.Api.Endpoints;
using BankAccount.Api.Middleware;
using BankAccount.Api.Services;
using BankAccount.Application.Repositories;
using BankAccount.Application.Services.Abstractions;
using BankAccount.Application.Services.Application;
using BankAccount.Infrastructure.Persistence;
using BankAccount.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

string connectionString = builder.Configuration.GetConnectionString("BankDatabase")
    ?? throw new InvalidOperationException("BankDatabase connection string is not configured.");

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddSingleton<IPasswordHasher, PasswordHasher>();
builder.Services.AddDbContext<BankDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddScoped<IBankAccountRepository, BankAccountRepository>();
builder.Services.AddScoped<ILoginRepository, LoginRepository>();
builder.Services.AddScoped<IBankApiService, BankApiService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

await using (AsyncServiceScope scope = app.Services.CreateAsyncScope())
{
    BankDbContext context = scope.ServiceProvider.GetRequiredService<BankDbContext>();
    await context.Database.MigrateAsync();
}

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapAccountEndpoints();
app.Run();
