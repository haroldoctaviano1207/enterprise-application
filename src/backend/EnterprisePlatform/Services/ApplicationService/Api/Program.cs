using Carter;
using EP.ApplicationService.Api.Middleware;
using EP.ApplicationService.Application;
using EP.ApplicationService.Infrastructure;
using EP.BuildingBlocks.Infrastructure.Auth;
using Microsoft.EntityFrameworkCore;
using EP.BuildingBlocks.Infrastructure.EventStore;
using EP.ApplicationService.Infrastructure.Projections;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("EventStore")
    ?? throw new InvalidOperationException("EventStore connection string is required.");

builder.Services.AddApplicationServices();
builder.Services.AddApplicationServiceInfrastructure(connectionString, rabbit =>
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

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
app.MapCarter();
app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "ApplicationService", timestamp = DateTime.UtcNow }));

using (var scope = app.Services.CreateScope())
{
    var eventStoreContext = scope.ServiceProvider.GetRequiredService<EventStoreDbContext>();
    eventStoreContext.Database.Migrate();

    var projectionContext = scope.ServiceProvider.GetRequiredService<ProjectionDbContext>();
    projectionContext.Database.Migrate();
}

app.Run();