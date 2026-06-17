namespace EP.BuildingBlocks.Domain.Entities
{
    public sealed class Notification
    {
        public Guid Id { get; private set; }
        public string Recipient { get; private set; } = string.Empty;
        public string Subject { get; private set; } = string.Empty;
        public string Body { get; private set; } = string.Empty;
        public string Channel { get; private set; } = string.Empty;  // Email, SMS, Push
        public NotificationStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? SentAt { get; private set; }
        public Guid? CorrelationId { get; private set; }

        private Notification() { }

        public static Notification Create(
            string recipient,
            string subject,
            string body,
            string channel,
            Guid? correlationId = null)
        {
            return new Notification
            {
                Id = Guid.NewGuid(),
                Recipient = recipient,
                Subject = subject,
                Body = body,
                Channel = channel,
                Status = NotificationStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                CorrelationId = correlationId
            };
        }

        public void MarkSent()
        {
            Status = NotificationStatus.Sent;
            SentAt = DateTime.UtcNow;
        }

        public void MarkFailed()
        {
            Status = NotificationStatus.Failed;
        }
    }

    public enum NotificationStatus
    {
        Pending = 0,
        Sent = 1,
        Failed = 2
    }
}
