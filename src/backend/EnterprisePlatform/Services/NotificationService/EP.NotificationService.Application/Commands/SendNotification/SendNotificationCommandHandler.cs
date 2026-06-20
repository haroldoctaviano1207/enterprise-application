using EP.BuildingBlocks.Domain.Entities;
using EP.BuildingBlocks.Domain.Interfaces;
using MediatR;

namespace EP.NotificationService.Application.Commands.SendNotification
{
    public sealed class SendNotificationCommandHandler
        : IRequestHandler<SendNotificationCommand, SendNotificationResult>
    {
        private readonly INotificationRepository _repository;
        private readonly INotificationSender _sender;

        public SendNotificationCommandHandler(
            INotificationRepository repository,
            INotificationSender sender)
        {
            _repository = repository;
            _sender = sender;
        }

        public async Task<SendNotificationResult> Handle(
            SendNotificationCommand request,
            CancellationToken cancellationToken)
        {
            var notification = Notification.Create(
                request.Recipient,
                request.Subject,
                request.Body,
                request.Channel,
                request.CorrelationId);

            await _repository.AddAsync(notification, cancellationToken);

            var sent = await _sender.SendAsync(notification, cancellationToken);

            if (sent)
                notification.MarkSent();
            else
                notification.MarkFailed();

            await _repository.UpdateAsync(notification, cancellationToken);

            return new SendNotificationResult
            {
                NotificationId = notification.Id,
                Status = notification.Status.ToString()
            };
        }
    }
}
