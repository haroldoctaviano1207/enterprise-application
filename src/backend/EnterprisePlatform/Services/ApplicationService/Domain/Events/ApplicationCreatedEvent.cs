using EP.BuildingBlocks.Domain;

namespace EP.ApplicationService.Domain.Events
{
    public sealed record ApplicationCreatedEvent : DomainEvent
    {
        public override string EventType => "ApplicationCreated";
        public required Guid ApplicationId { get; init; }
        public required string ApplicantName { get; init; }
        public required string ApplicationType { get; init; }
        public required DateTime CreatedAt { get; init; }
    }
}
