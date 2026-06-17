using Carter;
using EP.ApplicationService.Application.Commands.ApproveApplication;
using EP.ApplicationService.Application.Commands.CreateApplication;
using EP.ApplicationService.Application.Commands.RejectApplication;
using EP.ApplicationService.Application.Commands.StartReviewApplication;
using EP.ApplicationService.Application.Commands.SubmitApplication;
using EP.ApplicationService.Application.Queries.GetApplication;
using EP.ApplicationService.Application.Queries.GetApplicationEvents;
using EP.ApplicationService.Application.Queries.GetApplications;
using EP.ApplicationService.Application.Queries.GetAvailableTransitions;
using MediatR;

namespace EP.ApplicationService.Api.Endpoints;

public class ApplicationEndpoints : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/applications")
            .WithTags("Applications");

        group.MapPost("/", async (CreateApplicationCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return Results.Created($"/api/applications/{result.Id}", result);
        });

        group.MapPost("/{id:guid}/submit", async (Guid id, SubmitApplicationRequest request, ISender sender) =>
        {
            var command = new SubmitApplicationCommand
            {
                ApplicationId = id,
                SubmittedBy = request.SubmittedBy
            };
            var result = await sender.Send(command);
            return Results.Ok(result);
        });

        group.MapPost("/{id:guid}/start-review", async (Guid id, StartReviewRequest request, ISender sender) =>
        {
            var command = new StartReviewApplicationCommand
            {
                ApplicationId = id,
                ReviewerId = request.ReviewerId
            };
            var result = await sender.Send(command);
            return Results.Ok(result);
        });

        group.MapPost("/{id:guid}/approve", async (Guid id, ApproveApplicationRequest request, ISender sender) =>
        {
            var command = new ApproveApplicationCommand
            {
                ApplicationId = id,
                ApprovedBy = request.ApprovedBy
            };
            var result = await sender.Send(command);
            return Results.Ok(result);
        });

        group.MapPost("/{id:guid}/reject", async (Guid id, RejectApplicationRequest request, ISender sender) =>
        {
            var command = new RejectApplicationCommand
            {
                ApplicationId = id,
                RejectedBy = request.RejectedBy,
                Reason = request.Reason
            };
            var result = await sender.Send(command);
            return Results.Ok(result);
        });

        group.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var query = new GetApplicationQuery { ApplicationId = id };
            var result = await sender.Send(query);
            return result is not null ? Results.Ok(result) : Results.NotFound();
        });

        group.MapGet("/{id:guid}/events", async (Guid id, ISender sender) =>
        {
            var query = new GetApplicationEventsQuery { ApplicationId = id };
            var result = await sender.Send(query);
            return Results.Ok(result);
        });

        group.MapGet("/", async ([AsParameters] GetApplicationsRequest request, ISender sender) =>
        {
            var query = new GetApplicationsQuery
            {
                StatusFilter = request.Status,
                Page = request.Page ?? 1,
                PageSize = request.PageSize ?? 20
            };
            var result = await sender.Send(query);
            return Results.Ok(result);
        });

        group.MapGet("/{id:guid}/transitions", async (Guid id, ISender sender) =>
        {
            var query = new GetAvailableTransitionsQuery { ApplicationId = id };
            var result = await sender.Send(query);
            return Results.Ok(result);
        });
    }
}

// Request DTOs (API contracts — distinct from commands)
public sealed record SubmitApplicationRequest(string SubmittedBy);
public sealed record StartReviewRequest(string ReviewerId);
public sealed record ApproveApplicationRequest(string ApprovedBy);
public sealed record RejectApplicationRequest(string RejectedBy, string Reason);

public sealed record GetApplicationsRequest(string? Status, int? Page, int? PageSize);