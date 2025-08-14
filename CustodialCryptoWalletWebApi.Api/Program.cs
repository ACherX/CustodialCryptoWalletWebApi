using CustodialCryptoWalletWebApi.Application.Services;
using CustodialCryptoWalletWebApi.Application.Contracts;
using CustodialCryptoWalletWebApi.Application.Contracts.Repositories;
using CustodialCryptoWalletWebApi.Infrastructure;
using CustodialCryptoWalletWebApi.Infrastructure.Persistence;
using CustodialCryptoWalletWebApi.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using CustodialCryptoWalletWebApi.Api;

var builder = WebApplication.CreateBuilder(args);

// Logging is configured by default; ensure console output
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ExceptionHandler>();

// EF Core PostgreSQL
var connectionString = builder.Configuration["POSTGRES_CONNECTION"] ??
                        builder.Configuration.GetConnectionString("Postgres");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString, npgsql => npgsql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)));

// DI: repositories, unit of work, services
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<WalletTransactionRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IWalletTransactionRepository, WalletTransactionRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IUserService, UserService>();

var app = builder.Build();

// Apply migrations at startup (best effort)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI();

app.UseExceptionHandler();

app.MapControllers();

app.Run();
