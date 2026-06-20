using Carter;
using EP.BuildingBlocks.Infrastructure.Auth;
using EP.NotificationService.Infrastructure;
using EP.NotificationService.Application;
using EP.NotificationService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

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

builder.Services.AddKeycloakAuth(settings =>
{
    settings.Authority = builder.Configuration["Keycloak:Authority"] ?? "http://localhost:8080/realms/enterprise-platform";
    settings.Audience = builder.Configuration["Keycloak:Audience"] ?? "platform-api";
    settings.RequireHttpsMetadata = false;
});

builder.Services.AddCarter();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();
app.MapCarter();
app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "NotificationService", timestamp = DateTime.UtcNow }));


using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<NotificationDbContext>();
    context.Database.Migrate();
}

app.Run();