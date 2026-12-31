using AutoRent.Services.Configuration;
using AutoRent.Services.Database;
using AutoRent.Worker;
using Microsoft.EntityFrameworkCore;

EnvLoader.Load();

var builder = Host.CreateApplicationBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? Environment.GetEnvironmentVariable("CONNECTION_STRING");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Connection string is not configured. Copy .env.example to .env.");
}

builder.Services.AddDbContext<AutoRentDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddSingleton<SmtpEmailSender>();
builder.Services.AddHostedService<NotificationWorker>();

var host = builder.Build();
host.Run();
