using EP.BuildingBlocks.Domain.IntegrationEvents;
using EP.NotificationService.Application.Commands.SendNotification;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.NotificationService.Application.Commands.IntegrationEventHandlers
{
    public sealed class ApplicationRejectedHandler
        : INotificationHandler<ApplicationRejectedNotification>
    {
        private readonly ISender _sender;

        public ApplicationRejectedHandler(ISender sender)
        {
            _sender = sender;
        }

        public async Task Handle(ApplicationRejectedNotification notification, CancellationToken ct)
        {
            var command = new SendNotificationCommand
            {
                Recipient = notification.Event.ApplicantName,
                Subject = "Application Rejected",
                Body = $"Your application was rejected by {notification.Event.RejectedBy}. Reason: {notification.Event.Reason}",
                Channel = "Email",
                CorrelationId = notification.Event.ApplicationId
            };

            await _sender.Send(command, ct);
        }
    }

    public sealed record ApplicationRejectedNotification(ApplicationRejectedIntegrationEvent Event)
        : INotification;
}
