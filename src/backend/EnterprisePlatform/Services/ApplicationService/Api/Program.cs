using Carter;
using EP.ApplicationService.Api.Middleware;
using EP.ApplicationService.Application;
using EP.ApplicationService.Infrastructure;
using EP.BuildingBlocks.Domain.IntegrationEvents;
using EP.BuildingBlocks.Infrastructure.Messaging;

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

builder.Services.AddCarter();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.MapCarter();
app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "ApplicationService", timestamp = DateTime.UtcNow }));
app.MapGet("/test/rabbit", (IMessagePublisher publisher) =>
{
    try
    {
        publisher.PublishAsync(new ApplicationApprovedIntegrationEvent
        {
            ApplicationId = Guid.NewGuid(),
            ApplicantName = "Test",
            ApprovedBy = "test-user"
        });
        return Results.Ok("Published");
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});
app.Run();