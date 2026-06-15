using EP.BuildingBlocks.Domain;
using EP.BuildingBlocks.Infrastructure;
using EP.ApplicationService.Domain.Agregates;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("EventStore")
    ?? throw new InvalidOperationException("EventStore connection string is required.");

builder.Services.AddApplicationServiceInfrastructure(connectionString);

var app = builder.Build();

app.MapPost("/test/create", async (IEventStoreRepository<Application> repo) =>
{
    var application = Application.Create("John Smith", "LoanApplication");
    await repo.SaveAsync(application);

    return Results.Ok(new { id = application.Id, status = application.Status.ToString() });
});

app.MapPost("/test/{id}/submit", async (Guid id, IEventStoreRepository<Application> repo) =>
{
    var application = await repo.LoadAsync(id);
    application.Submit("test-user");
    await repo.SaveAsync(application);

    return Results.Ok(new { id = application.Id, status = application.Status.ToString() });
});

app.MapGet("/test/{id}", async (Guid id, IEventStoreRepository<Application> repo) =>
{
    var application = await repo.LoadAsync(id);

    return Results.Ok(new
    {
        id = application.Id,
        applicantName = application.ApplicantName,
        status = application.Status.ToString(),
        version = application.Version
    });
});

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.Run();