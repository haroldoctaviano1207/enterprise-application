using Carter;
using EP.BuildingBlocks.Domain.Interfaces;
using EP.NotificationService.Application.Commands.SendNotification;
using MediatR;

namespace EP.NotificationService.Api.Endpoints
{
    public class NotificationEndpoints : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/notifications")
                .WithTags("Notifications");

            group.MapPost("/", async (SendNotificationCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created($"/api/notifications/{result.NotificationId}", result);
            });

            group.MapGet("/by-correlation/{correlationId:guid}", async (Guid correlationId, INotificationRepository repo) =>
            {
                var notifications = await repo.GetByCorrelationIdAsync(correlationId);
                return Results.Ok(notifications);
            });
        }
    }
}
