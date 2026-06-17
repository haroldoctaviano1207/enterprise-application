using Carter;
using EP.BuildingBlocks.Domain.IntegrationEvents;
using EP.BuildingBlocks.Infrastructure.Messaging;
using EP.NotificationService.Application;
using EP.NotificationService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("NotificationDb")
    ?? throw new InvalidOperationException("NotificationDb connection string is required.");

builder.Services.AddNotificationApplicationServices();
builder.Services.AddNotificationInfrastructure(connectionString, rabbit =>
{
    rabbit.HostName = builder.Configuration["RabbitMq:HostName"] ?? "localhost";
    rabbit.UserName = builder.Configuration["RabbitMq:UserName"] ?? "guest";
    rabbit.Password = builder.Configuration["RabbitMq:Password"] ?? "guest";
});

builder.Services.AddCarter();

var app = builder.Build();

app.MapCarter();
app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "NotificationService", timestamp = DateTime.UtcNow }));

app.Run();