using EP.BuildingBlocks.Domain.IntegrationEvents;
using EP.NotificationService.Application.Commands.SendNotification;
using MediatR;

namespace EP.NotificationService.Application.Commands.IntegrationEventHandlers
{
    public sealed class ApplicationApprovedHandler
        : INotificationHandler<ApplicationApprovedNotification>
    {
        private readonly ISender _sender;

        public ApplicationApprovedHandler(ISender sender)
        {
            _sender = sender;
        }

        public async Task Handle(ApplicationApprovedNotification notification, CancellationToken ct)
        {
            var command = new SendNotificationCommand
            {
                Recipient = notification.Event.ApplicantName,
                Subject = "Application Approved",
                Body = $"Your application has been approved by {notification.Event.ApprovedBy}.",
                Channel = "Email",
                CorrelationId = notification.Event.ApplicationId
            };

            await _sender.Send(command, ct);
        }
    }

    // MediatR notification wrapper for integration events
    public sealed record ApplicationApprovedNotification(ApplicationApprovedIntegrationEvent Event)
        : INotification;
}
