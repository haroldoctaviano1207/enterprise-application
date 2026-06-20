using EP.BuildingBlocks.Domain.Entities;
using EP.NotificationService.Application.Commands.SendNotification;
using Microsoft.Extensions.Logging;

namespace EP.NotificationService.Infrastructure.Services
{
    public sealed class ConsoleNotificationSender : INotificationSender
    {
        private readonly ILogger<ConsoleNotificationSender> _logger;

        public ConsoleNotificationSender(ILogger<ConsoleNotificationSender> logger)
        {
            _logger = logger;
        }

        public Task<bool> SendAsync(Notification notification, CancellationToken ct = default)
        {
            _logger.LogInformation(
                "📧 NOTIFICATION SENT\n" +
                "   To: {Recipient}\n" +
                "   Channel: {Channel}\n" +
                "   Subject: {Subject}\n" +
                "   Body: {Body}",
                notification.Recipient,
                notification.Channel,
                notification.Subject,
                notification.Body);

            return Task.FromResult(true);
        }
    }
}
