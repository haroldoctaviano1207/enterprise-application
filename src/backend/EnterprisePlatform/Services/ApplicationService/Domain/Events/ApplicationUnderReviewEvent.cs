using EP.BuildingBlocks.Domain;

namespace EP.ApplicationService.Domain.Events
{
    public sealed record ApplicationUnderReviewEvent : DomainEvent
    {
        public override string EventType => "ApplicationUnderReview";
        public required Guid ApplicationId { get; init; }
        public required string ReviewerId { get; init; }
        public required DateTime StartedAt { get; init; }
    }
}
