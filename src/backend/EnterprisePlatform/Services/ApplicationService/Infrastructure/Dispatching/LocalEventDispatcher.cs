using EP.ApplicationService.Domain.Events;
using EP.ApplicationService.Infrastructure.Projections;
using EP.BuildingBlocks.Domain;
using EP.BuildingBlocks.Domain.IntegrationEvents;
using EP.BuildingBlocks.Infrastructure.Messaging;

namespace EP.BuildingBlocks.Infrastructure.Dispatching
{
    public sealed class LocalEventDispatcher : IEventDispatcher
    {
        private readonly ApplicationProjectionBuilder _projectionBuilder;
        private readonly IMessagePublisher _messagePublisher;

        public LocalEventDispatcher(
            ApplicationProjectionBuilder projectionBuilder,
            IMessagePublisher messagePublisher)
        {
            _projectionBuilder = projectionBuilder;
            _messagePublisher = messagePublisher;
        }

        public async Task DispatchAsync(IReadOnlyList<IDomainEvent> events, CancellationToken ct = default)
        {
            foreach (var @event in events)
            {
                // Project locally
                await _projectionBuilder.ProjectAsync(@event, ct);

                // Publish integration events to RabbitMQ
                var integrationEvent = MapToIntegrationEvent(@event);
                if (integrationEvent is not null)
                {
                    await _messagePublisher.PublishAsync(integrationEvent, ct);
                }
            }
        }

        private static IIntegrationEvent? MapToIntegrationEvent(IDomainEvent @event)
        {
            return @event switch
            {
                ApplicationSubmittedEvent e => new ApplicationSubmittedIntegrationEvent
                {
                    ApplicationId = e.ApplicationId,
                    ApplicantName = "N/A", // In production, you'd enrich from aggregate state
                    ApplicationType = "N/A",
                    SubmittedBy = e.SubmittedBy
                },
                ApplicationApprovedEvent e => new ApplicationApprovedIntegrationEvent
                {
                    ApplicationId = e.ApplicationId,
                    ApplicantName = "N/A",
                    ApprovedBy = e.ApprovedBy
                },
                ApplicationRejectedEvent e => new ApplicationRejectedIntegrationEvent
                {
                    ApplicationId = e.ApplicationId,
                    ApplicantName = "N/A",
                    RejectedBy = e.RejectedBy,
                    Reason = e.Reason
                },
                _ => null
            };
        }
    }
}
