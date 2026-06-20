using MediatR;

namespace EP.NotificationService.Application.Commands.SendNotification
{
    public sealed record SendNotificationCommand : IRequest<SendNotificationResult>
    {
        public required string Recipient { get; init; }
        public required string Subject { get; init; }
        public required string Body { get; init; }
        public string Channel { get; init; } = "Email";
        public Guid? CorrelationId { get; init; }
    }

    public sealed record SendNotificationResult
    {
        public required Guid NotificationId { get; init; }
        public required string Status { get; init; }
    }
}
